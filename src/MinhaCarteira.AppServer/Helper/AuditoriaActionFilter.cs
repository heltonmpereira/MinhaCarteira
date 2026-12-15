using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using MinhaCarteira.Definicao.Interface.Servico;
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

        if (acao.Equals("GET", StringComparison.InvariantCultureIgnoreCase) || 
            entidade.Equals("HOME", StringComparison.InvariantCultureIgnoreCase) || 
            rotina.Trim().ToLower().EndsWith("navegar"))
            return;

        // Skip auditing the Auditoria controller itself
        var controllerName = context.Controller.GetType().Name.Replace("Controller", "");
        if (controllerName.Equals("Auditoria", StringComparison.OrdinalIgnoreCase))
        {
            await next();
            return;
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

        // Get entity ID if available
        var entidadeId = context.RouteData.Values["id"]?.ToString();

        // Get request data
        string dadosNovos = null;
        if (context.ActionArguments.Count > 0)
        {
            // Don't log password in plain text!
            var argsToLog = context.ActionArguments.Values.FirstOrDefault();
            if (argsToLog != null)
            {
                var config = new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                };

                var argsType = argsToLog.GetType();
                var passwordProp = argsType.GetProperty("Password") ?? argsType.GetProperty("SenhaAtual") ?? argsType.GetProperty("NovaSenha");
                if (passwordProp != null)
                {
                    // Create a copy and redact password
                    var copy = JsonConvert.DeserializeObject<dynamic>(JsonConvert.SerializeObject(argsToLog, config), config);
                    if (copy != null)
                    {
                        if (copy.Password != null) copy.Password = "***REDACTED***";
                        if (copy.SenhaAtual != null) copy.SenhaAtual = "***REDACTED***";
                        if (copy.NovaSenha != null) copy.NovaSenha = "***REDACTED***";
                        dadosNovos = JsonConvert.SerializeObject(copy, config);
                    }
                }
                else
                {
                    dadosNovos = JsonConvert.SerializeObject(argsToLog, config);
                }
            }
        }

        // If we have organizacaoId, log it now
        if (organizacaoId.HasValue)
        {
            await registroAuditoriaServico.RegistrarAuditoriaAsync(
                acao,
                entidade,
                entidadeId,
                null,
                dadosNovos,
                ipUsuario,
                userAgent,
                rotina,
                usuarioId,
                organizacaoId.Value);
        }
    }
}
