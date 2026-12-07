using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Modelo;
using MinhaCarteira.Definicao.Modelo.Usuario;
using Newtonsoft.Json;

namespace MinhaCarteira.Teste.AppServer.Helper;

/// <summary>
/// Representa um usuário/organização criado para um cenário de teste de isolamento.
/// </summary>
public sealed record UsuarioTeste(
    Guid OrganizacaoId,
    Guid UsuarioId,
    string Username,
    string Senha,
    string NomeOrganizacao);

public static class Utils
{
    /// <summary>
    /// Define (ou limpa) o cabeçalho Authorization do cliente. Um token vazio/nulo
    /// representa uma requisição anônima.
    /// </summary>
    private static void AplicarToken(this HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
            ? null
            : new AuthenticationHeaderValue("Bearer", token);
    }

    private static StringContent PrepararChamada(this HttpClient client, object parameter, string token = null)
    {
        client.AplicarToken(token);

        return new StringContent(
            JsonConvert.SerializeObject(parameter),
            Encoding.Default,
            "application/json");
    }
    public static async Task<T> ProcessarRetorno<T>(this HttpResponseMessage resposta)
    {
        var stringResponse = await resposta.Content.ReadAsStringAsync();

        // Respostas sem corpo (ex.: 401/403 gerados pelo pipeline de autorização) não têm JSON.
        if (string.IsNullOrWhiteSpace(stringResponse))
            return default;

        var retorno = System.Text.Json.JsonSerializer.Deserialize<T>(
            stringResponse,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

        return retorno;
    }

    public static async Task<RespostaPaginadaServico<T>> EnviarGetAsync<T>(this HttpClient client, string rota, string token = null)
    {
        if (!string.IsNullOrWhiteSpace(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resposta = await client.GetAsync(rota);
        return await resposta.ProcessarRetorno<RespostaPaginadaServico<T>>();
    }
    public static async Task<RespostaServico<T>> EnviarDeleteAsync<T>(this HttpClient client, string rota, string token = null)
    {
        if (!string.IsNullOrWhiteSpace(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resposta = await client.DeleteAsync(rota);
        return await resposta.ProcessarRetorno<RespostaServico<T>>();
    }
    public static async Task<RespostaServico<T>> EnviarPostAsync<T>(this HttpClient client, string rota, object parameter, string token = null)
    {
        var content = client.PrepararChamada(parameter, token);
        var resposta = await client.PostAsync(rota, content);
        return await resposta.ProcessarRetorno<RespostaServico<T>>();
    }
    public static async Task<RespostaServico<T>> EnviarPutAsync<T>(this HttpClient client, string rota, object parameter, string token = null)
    {
        var content = client.PrepararChamada(parameter, token);
        var resposta = await client.PutAsync(rota, content);
        return await resposta.ProcessarRetorno<RespostaServico<T>>();
    }

    public static async Task<string> ObterTokenLogin(this HttpClient client, string usuario, string senha)
    {
        var login = new UsuarioLogin() { Username = usuario, Password = senha };

        var rota = "/api/login";
        var retorno = await client.EnviarPostAsync<UsuarioToken>(rota, login);

        return retorno.Dados?.TokenAcesso;
    }

    #region Helpers de status HTTP (preservam o código de resposta)

    public static async Task<(HttpStatusCode StatusCode, T Corpo)> EnviarGetComStatusAsync<T>(
        this HttpClient client, string rota, string token = null)
    {
        client.AplicarToken(token);
        var resposta = await client.GetAsync(rota);
        return (resposta.StatusCode, await resposta.ProcessarRetorno<T>());
    }

    public static async Task<(HttpStatusCode StatusCode, T Corpo)> EnviarPostComStatusAsync<T>(
        this HttpClient client, string rota, object parameter, string token = null)
    {
        var content = client.PrepararChamada(parameter, token);
        var resposta = await client.PostAsync(rota, content);
        return (resposta.StatusCode, await resposta.ProcessarRetorno<T>());
    }

    public static async Task<(HttpStatusCode StatusCode, T Corpo)> EnviarPutComStatusAsync<T>(
        this HttpClient client, string rota, object parameter, string token = null)
    {
        var content = client.PrepararChamada(parameter, token);
        var resposta = await client.PutAsync(rota, content);
        return (resposta.StatusCode, await resposta.ProcessarRetorno<T>());
    }

    public static async Task<(HttpStatusCode StatusCode, T Corpo)> EnviarDeleteComStatusAsync<T>(
        this HttpClient client, string rota, string token = null)
    {
        client.AplicarToken(token);
        var resposta = await client.DeleteAsync(rota);
        return (resposta.StatusCode, await resposta.ProcessarRetorno<T>());
    }

    #endregion

    #region Helpers de cenário (tenants isolados)

    /// <summary>
    /// Registra uma nova organização com um usuário administrador exclusivo (username/email únicos)
    /// e devolve os identificadores necessários para os testes de isolamento.
    /// </summary>
    public static async Task<UsuarioTeste> RegistrarUsuarioUnicoAsync(this HttpClient client, string prefixo)
    {
        var sufixo = Guid.NewGuid().ToString("N")[..8];
        var username = $"{prefixo}_{sufixo}";
        const string senha = "Senha@123";

        var registro = new OrganizacaoRegistro
        {
            Nome = $"Organizacao {username}",
            Administrador = new UsuarioRegistro
            {
                Nome = "Teste",
                Sobrenome = "Isolamento",
                Email = $"{username}@teste.local",
                Username = username,
                Password = senha
            }
        };

        var retorno = await client.EnviarPostComStatusAsync<RespostaServico<Organizacao>>(
            "/api/login/registrar", registro);

        var organizacao = retorno.Corpo?.Dados;
        if (organizacao?.Administrador is null || !retorno.Corpo.BemSucedido)
            throw new InvalidOperationException(
                $"Falha ao registrar o usuário de teste '{username}': {retorno.Corpo?.Mensagem}");

        return new UsuarioTeste(
            organizacao.Id,
            organizacao.Administrador.Id,
            username,
            senha,
            organizacao.Nome);
    }

    /// <summary>
    /// Obtém um papel pelo nome (ex.: "Admin") via API. Requer um token com permissão de administrador.
    /// </summary>
    public static async Task<Papel> ObterPapelAsync(this HttpClient client, string nomePapel, string token)
    {
        var retorno = await client.EnviarGetComStatusAsync<RespostaPaginadaServico<Papel>>("/api/Papel", token);

        var papel = retorno.Corpo?.Dados?
            .FirstOrDefault(p => string.Equals(p.Nome, nomePapel, StringComparison.OrdinalIgnoreCase));

        if (papel is null)
            throw new InvalidOperationException($"Papel '{nomePapel}' não encontrado via API (status {retorno.StatusCode}).");

        return papel;
    }

    /// <summary>
    /// Atribui um papel a um usuário preservando os usuários que já possuem o papel.
    /// </summary>
    public static async Task AtribuirPapelPreservandoUsuariosAsync(
        this HttpClient client, Guid papelId, Guid usuarioId, string token)
    {
        var papeis = await client.EnviarGetComStatusAsync<RespostaPaginadaServico<Papel>>("/api/Papel", token);
        var papel = papeis.Corpo?.Dados?.FirstOrDefault(p => p.Id == papelId)
            ?? throw new InvalidOperationException($"Papel '{papelId}' não encontrado via API.");

        var usuariosExistentes = papel.Usuarios ?? [];
        var ids = usuariosExistentes
            .Select(u => u.UsuarioId)
            .Append(usuarioId)
            .Distinct()
            .ToArray();

        var queryIds = $"&idsUsuario=[{string.Join(",", ids.Select(id => $"{id}"))}]";
        //var rota = $"/api/Papel/atualizar-usuarios?id={papelId}&{queryIds}";
        var rota = $"/api/Papel/atualizar-usuarios?id={papelId}";

        var retorno = await client.EnviarPutComStatusAsync<RespostaServico<Papel>>(rota, ids, token);
        if (!retorno.Corpo.BemSucedido)
            throw new InvalidOperationException(
                $"Falha ao atribuir o papel '{papelId}' ao usuário '{usuarioId}': {retorno.Corpo.Mensagem}");
    }

    #endregion
}
