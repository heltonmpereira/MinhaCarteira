using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace MinhaCarteira.Teste.AppCliente.Helper;

public sealed record ContaAutenticada(string Username, string Senha, string NomeOrganizacao);

/// <summary>
/// Encapsula o fluxo de registro de usuário + organização (que autentica o usuário como Admin)
/// executado pelos endpoints do próprio AppCliente.
/// </summary>
public static class FluxoAutenticacaoCliente
{
    public const string SenhaPadrao = "Senha@123";

    /// <summary>
    /// Executa o registro completo pelo AppCliente (usuário -> organização) e devolve a conta criada.
    /// Ao final do fluxo o cliente já está autenticado (cookies de sessão e Bearer preenchidos).
    /// </summary>
    public static async Task<ContaAutenticada> RegistrarOrganizacaoEAutenticarAsync(this ClienteWeb web)
    {
        var sufixo = Guid.NewGuid().ToString("N")[..8];
        var username = $"e2e_{sufixo}";
        var nomeOrganizacao = $"Org E2E {sufixo}";

        var respostaUsuario = await web.PostFormAsync(
            "/Login/Registrar",
            "/Login/Registrar",
            new Dictionary<string, string>
            {
                ["Nome"] = "Usuario",
                ["Sobrenome"] = "E2E",
                ["Email"] = $"{username}@teste.local",
                ["Username"] = username,
                ["Password"] = SenhaPadrao,
                ["ConfirmarPassword"] = SenhaPadrao
            });

        if (respostaUsuario.StatusCode != HttpStatusCode.Redirect)
        {
            throw new InvalidOperationException(
                $"Falha ao registrar os dados do usuário pelo AppCliente (status {respostaUsuario.StatusCode}).");
        }

        var respostaOrganizacao = await web.PostFormAsync(
            "/Login/RegistrarOrganizacao",
            "/Login/RegistrarOrganizacao",
            new Dictionary<string, string>
            {
                ["Nome"] = nomeOrganizacao
            });

        if (respostaOrganizacao.StatusCode != HttpStatusCode.Redirect)
        {
            throw new InvalidOperationException(
                $"Falha ao registrar a organização pelo AppCliente (status {respostaOrganizacao.StatusCode}).");
        }

        return new ContaAutenticada(username, SenhaPadrao, nomeOrganizacao);
    }
}
