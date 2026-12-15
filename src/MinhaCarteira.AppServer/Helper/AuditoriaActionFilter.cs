using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using MinhaCarteira.Definicao.Interface.Servico;
using MinhaCarteira.Definicao.Interface.Servico.Base;
using Newtonsoft.Json;

namespace MinhaCarteira.AppServer.Helper;

public class AuditoriaActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Get request info
        var acao = context.HttpContext.Request.Method;
        var entidade = context.Controller.GetType().Name.Replace("Controller", "");
        var rotina = $"{context.RouteData.Values["controller"]}/{context.RouteData.Values["action"]}";
        var ipUsuario = context.HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = context.HttpContext.Request.Headers["User-Agent"].ToString();
        var controllerName = context.Controller.GetType().Name.Replace("Controller", "");

        if (acao.Equals("GET", StringComparison.InvariantCultureIgnoreCase) ||
            entidade.Equals("HOME", StringComparison.InvariantCultureIgnoreCase) ||
            rotina.Trim().ToLower().EndsWith("navegar") ||
            controllerName.Trim().ToLower().Equals("Auditoria", StringComparison.OrdinalIgnoreCase))
        {
            await next();
            return;
        }

        var configJson = new JsonSerializerSettings()
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
        };

        // Get entity ID if available
        var entidadeId = ObterEntidadeId(context);
        string dadosAntigos = null;
        var request = context.HttpContext.Request;
        var alteraRegistro =
            HttpMethods.IsPut(request.Method) ||
            HttpMethods.IsPatch(request.Method);

        if (alteraRegistro &&
            entidadeId.HasValue)
        {
            var dados = await ObterDadosAntigosAsync(context, entidadeId.Value);
            dadosAntigos = JsonConvert.SerializeObject(dados, configJson);
        }

        var resultContext = await next();

        // Only log successful actions
        if (resultContext.Exception != null)
            return;

        var httpContext = context.HttpContext;
        var registroAuditoriaServico = httpContext.RequestServices.GetRequiredService<IRegistroAuditoriaServico>();

        // Get user info
        var usuarioIdClaim = httpContext.User.FindFirst("UsuarioId")?.Value;
        var organizacaoIdClaim = httpContext.User.FindFirst("OrganizacaoId")?.Value;

        var usuarioId = string.IsNullOrEmpty(usuarioIdClaim) ? (Guid?)null : Guid.Parse(usuarioIdClaim);
        Guid? organizacaoId = string.IsNullOrEmpty(organizacaoIdClaim) ? null : Guid.Parse(organizacaoIdClaim);

        // Get request data
        string dadosNovos = null;
        if (context.ActionArguments.Count > 0)
        {
            // Don't log password in plain text!
            var argsToLog = context.ActionArguments.Values.FirstOrDefault();
            if (argsToLog != null)
            {
                var argsType = argsToLog.GetType();
                var passwordProp = argsType.GetProperty("Password") ?? argsType.GetProperty("SenhaAtual") ?? argsType.GetProperty("NovaSenha");
                if (passwordProp != null)
                {
                    // Create a copy and redact password
                    var copy = JsonConvert.DeserializeObject<dynamic>(JsonConvert.SerializeObject(argsToLog, configJson), configJson);
                    if (copy != null)
                    {
                        if (copy.Password != null) copy.Password = "***REDACTED***";
                        if (copy.SenhaAtual != null) copy.SenhaAtual = "***REDACTED***";
                        if (copy.NovaSenha != null) copy.NovaSenha = "***REDACTED***";
                        dadosNovos = JsonConvert.SerializeObject(copy, configJson);
                    }
                }
                else
                {
                    dadosNovos = JsonConvert.SerializeObject(argsToLog, configJson);
                }
            }
        }

        // If we have organizacaoId, log it now
        if (organizacaoId.HasValue)
        {
            await registroAuditoriaServico.RegistrarAuditoriaAsync(
                acao,
                entidade,
                entidadeId?.ToString(),
                dadosAntigos,
                dadosNovos,
                ipUsuario,
                userAgent,
                rotina,
                usuarioId,
                organizacaoId.Value);
        }
    }

    private static Guid? ObterEntidadeId(ActionExecutingContext context)
    {
        if (Guid.TryParse(
            context.RouteData.Values["id"]?.ToString(),
            out var idDaRota))
            return idDaRota;

        foreach (var argumento in context.ActionArguments.Values)
        {
            var propriedadeId = argumento?.GetType().GetProperty("Id");

            if (Guid.TryParse(
                propriedadeId?.GetValue(argumento)?.ToString(),
                out var idDoArgumento))
                return idDoArgumento;
        }

        return null;
    }

    private static async Task<object> ObterDadosAntigosAsync(
        ActionExecutingContext context,
        Guid entidadeId)
    {
        var propriedadeServico = context.Controller.GetType().GetProperty(
            "Servico",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        var servico = propriedadeServico?.GetValue(context.Controller);
        if (servico is null)
            return null;

        var contratoLeitura = servico.GetType()
            .GetInterfaces()
            .FirstOrDefault(interfaceTipo =>
                interfaceTipo.IsGenericType &&
                interfaceTipo.GetGenericTypeDefinition() == typeof(IServicoLeitura<,>));

        if (contratoLeitura is null ||
            contratoLeitura.GenericTypeArguments[1] != typeof(Guid))
            return null;

        var metodo = contratoLeitura.GetMethod("ObterPorId");
        var tarefa = metodo?.Invoke(servico, [entidadeId, false]) as Task;

        if (tarefa is null)
            return null;

        await tarefa.ConfigureAwait(false);

        var resposta = tarefa.GetType().GetProperty("Result")?.GetValue(tarefa);
        if (resposta?.GetType().GetProperty("BemSucedido")?.GetValue(resposta) is not true)
            return null;

        return resposta.GetType().GetProperty("Dados")?.GetValue(resposta);
    }
}
