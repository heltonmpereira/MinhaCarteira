using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MinhaCarteira.Teste.AppCliente.Helper;

/// <summary>
/// Item retornado pela action genérica <c>ObterTodos</c> dos controllers do AppCliente
/// (usada pelas telas de autocomplete). Expõe o rótulo e o identificador do registro.
/// </summary>
public sealed record ItemLista(string Label, Guid Val);

/// <summary>
/// Encapsula um <see cref="HttpClient"/> ligado ao AppCliente, oferecendo operações de alto
/// nível para o fluxo E2E: requisições GET, POST de formulário com token antiforgery e
/// consulta de registros via <c>ObterTodos</c>.
/// </summary>
public sealed partial class ClienteWeb(HttpClient cliente)
{
    public HttpClient HttpClient { get; } = cliente;

    public Task<HttpResponseMessage> GetAsync(string url) => HttpClient.GetAsync(url);

    public async Task<string> ObterHtmlAsync(string url)
    {
        var resposta = await HttpClient.GetAsync(url);
        resposta.EnsureSuccessStatusCode();
        return await resposta.Content.ReadAsStringAsync();
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"", RegexOptions.IgnoreCase)]
    private static partial Regex RegexTokenAntiforgery();

    [GeneratedRegex(
        "(?:Alterar|Deletar|Clonar)/([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})",
        RegexOptions.IgnoreCase)]
    private static partial Regex RegexIdNaLinha();

    /// <summary>
    /// Faz GET de uma página que contenha um formulário e extrai o token antiforgery (`__RequestVerificationToken`).
    /// </summary>
    public async Task<string> ObterTokenAntiforgeryAsync(string urlFormulario)
    {
        var html = await ObterHtmlAsync(urlFormulario);
        var match = RegexTokenAntiforgery().Match(html);

        if (!match.Success)
            throw new InvalidOperationException($"Token antiforgery não encontrado em '{urlFormulario}'.");

        return match.Groups[1].Value;
    }

    /// <summary>
    /// Obtém o token antiforgery em <paramref name="urlObterToken"/> e envia os campos via POST
    /// para <paramref name="urlPost"/> como formulário urlencoded.
    /// </summary>
    public async Task<HttpResponseMessage> PostFormAsync(
        string urlObterToken,
        string urlPost,
        IDictionary<string, string> campos)
    {
        var token = await ObterTokenAntiforgeryAsync(urlObterToken);

        var formulario = new Dictionary<string, string>(campos)
        {
            ["__RequestVerificationToken"] = token
        };

        return await HttpClient.PostAsync(urlPost, new FormUrlEncodedContent(formulario));
    }

    /// <summary>
    /// Consulta os registros de um controller através da action <c>ObterTodos</c>.
    /// </summary>
    public async Task<IReadOnlyList<ItemLista>> ObterTodosAsync(string controller, string prefixo = "")
    {
        var url = $"/{controller}/ObterTodos?prefix={Uri.EscapeDataString(prefixo ?? string.Empty)}";

        var resposta = await HttpClient.GetAsync(url);
        resposta.EnsureSuccessStatusCode();

        var json = await resposta.Content.ReadAsStringAsync();

        using var documento = JsonDocument.Parse(json);

        if (documento.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException(
                $"Resposta inesperada de '{url}' (esperado array JSON): {json}");

        var itens = new List<ItemLista>();

        foreach (var elemento in documento.RootElement.EnumerateArray())
        {
            var label = elemento.TryGetProperty("label", out var propLabel) && propLabel.ValueKind == JsonValueKind.String
                ? propLabel.GetString()
                : null;

            var val = Guid.Empty;
            if (elemento.TryGetProperty("val", out var propVal) && propVal.ValueKind == JsonValueKind.String)
                Guid.TryParse(propVal.GetString(), out val);

            // Ignora o item de "nenhum registro localizado" (Guid vazio).
            if (val == Guid.Empty)
                continue;

            itens.Add(new ItemLista(label, val));
        }

        return itens;
    }

    /// <summary>
    /// Retorna o primeiro registro cujo rótulo contenha o texto informado (ignora maiúsculas/minúsculas).
    /// </summary>
    public async Task<ItemLista> ObterPorNomeAsync(string controller, string nome)
    {
        var itens = await ObterTodosAsync(controller, nome);

        return itens.FirstOrDefault(i =>
            i.Label != null && i.Label.Contains(nome, StringComparison.OrdinalIgnoreCase));
    }
}
