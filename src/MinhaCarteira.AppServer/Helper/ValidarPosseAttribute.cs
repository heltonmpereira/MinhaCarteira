using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MinhaCarteira.AppServer.Model;

namespace MinhaCarteira.AppServer.Helper;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class ValidarPosseAttribute(
    string caminhoPropriedade = "ProprietarioId",
    string nomeMetodo = "ObterPorId",
    bool adicionarIncludes = false,
    Type tipo = default)
    : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext ctx, ActionExecutionDelegate next)
    {
        if (ctx.Controller is not IValidacaoPosseController validacao
            || !ObterIds(ctx, out var ids))
        {
            ctx.Result = new FalhaValidacaoUsuarioResult();
            return;
        }

        foreach (var id in ids)
        {
            var resultado = await validacao.RegistroPertenceAoUsuarioLogadoAsync(id, caminhoPropriedade, adicionarIncludes, nomeMetodo, tipo);
            if (resultado is not OkObjectResult)
            {
                ctx.Result = resultado;
                return;
            }
        }

        await next();   // só chega na action se tudo pertence ao usuário
    }

    // Resolve o(s) id(s) a partir dos argumentos da action, nesta ordem:
    // 1) coleções (Guid[] / entidades[]) -> valida todos os itens;
    // 2) objeto/entidade com propriedade "Id" -> usa essa propriedade;
    // 3) caso contrário, o primeiro argumento que seja Guid ou string "guid".
    private static bool ObterIds(ActionExecutingContext ctx, out List<object> ids)
    {
        ids = [];
        var guidsEscalares = new List<Guid>();

        foreach (var argumento in ctx.ActionArguments.Values)
        {
            if (argumento is null)
                continue;

            // 1) Coleções: percorre e valida todos os itens.
            if (argumento is IEnumerable colecao && argumento is not string)
            {
                foreach (var item in colecao)
                    if (ObterIdDoItem(item) is { } idItem) ids.Add(idItem);
                continue;
            }

            // 3) Guid / string "guid" puros: guarda para o fallback (usa só o primeiro).
            if (argumento is Guid || argumento is string)
            {
                if (ObterGuid(argumento) is { } guid) guidsEscalares.Add(guid);
                continue;
            }

            // 2) Entidade/objeto com propriedade "Id".
            if (ObterIdDoItem(argumento) is { } id)
                ids.Add(id);
        }

        if (ids.Count == 0 && guidsEscalares.Count > 0)
            ids.Add(guidsEscalares[0]);

        return ids.Count > 0;
    }

    // Extrai o id de um item: Guid, string "guid" ou propriedade "Id" (case-insensitive).
    private static object ObterIdDoItem(object item)
    {
        if (item is null) return null;
        if (ObterGuid(item) is { } guid) return guid;

        return item.GetType()
            .GetProperty("Id", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
            ?.GetValue(item);
    }

    // Converte um valor Guid ou uma string "guid" no Guid correspondente.
    private static Guid? ObterGuid(object item) => item switch
    {
        Guid guid => guid,
        string texto when Guid.TryParse(texto, out var guid) => guid,
        _ => null
    };
}