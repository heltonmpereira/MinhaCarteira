using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MinhaCarteira.Teste.AppCliente.Helper;

/// <summary>
/// Item retornado pela action genérica <c>ObterTodos</c> dos controllers do AppCliente
/// (usada pelas telas de autocomplete). Expõe o rótulo, o identificador e o JSON completo
/// do registro (campo <c>meta</c>).
/// </summary>
public sealed record ItemLista(string Label, Guid Val, string Meta = null);

/// <summary>
/// Encapsula um <see cref="HttpClient"/> ligado ao AppCliente, oferecendo operações de alto
/// nível para o fluxo E2E: requisições GET, POST de formulário com token antiforgery,
/// POST JSON (com token no header XSRF-TOKEN), upload multipart e consulta de registros pelas
/// actions <c>ObterTodos</c> e pelas listagens HTML.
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

    [GeneratedRegex("token=([^\"&]+)", RegexOptions.IgnoreCase)]
    private static partial Regex RegexTokenConvite();

    // ------------------------------------------------------------------
    // Antiforgery / POST de formulário
    // ------------------------------------------------------------------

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

    // ------------------------------------------------------------------
    // Ciclo CRUD genérico
    // ------------------------------------------------------------------

    /// <summary>
    /// POST em <c>/{controller}/Incluir</c>. O token antiforgery é obtido de
    /// <paramref name="urlFormulario"/> (por padrão o próprio <c>Incluir</c>).
    /// </summary>
    public Task<HttpResponseMessage> IncluirAsync(
        string controller,
        IDictionary<string, string> campos,
        string urlFormulario = null)
        => PostFormAsync(
            urlFormulario ?? $"/{controller}/Incluir",
            $"/{controller}/Incluir",
            campos);

    /// <summary>
    /// POST em <c>/{controller}/Alterar</c> incluindo automaticamente o campo <c>Id</c>.
    /// </summary>
    public Task<HttpResponseMessage> AlterarAsync(
        string controller,
        Guid id,
        IDictionary<string, string> campos)
    {
        var formulario = new Dictionary<string, string>(campos) { ["Id"] = id.ToString() };
        return PostFormAsync($"/{controller}/Alterar/{id}", $"/{controller}/Alterar", formulario);
    }

    /// <summary>
    /// POST em <c>/{controller}/Deletar</c> incluindo automaticamente o campo <c>Id</c>.
    /// </summary>
    public Task<HttpResponseMessage> DeletarAsync(string controller, Guid id)
        => PostFormAsync(
            $"/{controller}/Deletar/{id}",
            $"/{controller}/Deletar",
            new Dictionary<string, string> { ["Id"] = id.ToString() });

    // ------------------------------------------------------------------
    // Extração de identificadores
    // ------------------------------------------------------------------

    /// <summary>
    /// Extrai os identificadores presentes em uma listagem HTML (links Alterar/Deletar/Clonar),
    /// deduplicados, na ordem de aparição.
    /// </summary>
    public async Task<IReadOnlyList<Guid>> ObterIdsNaListagemAsync(string urlListagem)
    {
        var html = await ObterHtmlAsync(urlListagem);

        var ids = new List<Guid>();
        foreach (Match match in RegexIdNaLinha().Matches(html))
            if (Guid.TryParse(match.Groups[1].Value, out var id) && !ids.Contains(id))
                ids.Add(id);

        return ids;
    }

    /// <summary>
    /// Extrai os identificadores de links de uma ação específica presentes em uma listagem HTML
    /// (ex.: <c>AlterarParcela/{id}</c>, <c>PagarParcela/{id}</c>), deduplicados, na ordem de aparição.
    /// </summary>
    public async Task<IReadOnlyList<Guid>> ObterIdsPorAcaoAsync(string urlListagem, string acao)
    {
        var html = await ObterHtmlAsync(urlListagem);

        var regex = new Regex(
            $"{Regex.Escape(acao)}/([0-9a-fA-F]{{8}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{12}})",
            RegexOptions.IgnoreCase);

        var ids = new List<Guid>();
        foreach (Match match in regex.Matches(html))
            if (Guid.TryParse(match.Groups[1].Value, out var id) && !ids.Contains(id))
                ids.Add(id);

        return ids;
    }

    /// <summary>
    /// Extrai os valores (GUIDs) de um parâmetro de query linkado em uma página
    /// (ex.: <c>...?transferenciaId=xxxx</c>), deduplicados, na ordem de aparição.
    /// </summary>
    public async Task<IReadOnlyList<Guid>> ObterIdsPorParametroAsync(string url, string nomeParametro)
    {
        var html = await ObterHtmlAsync(url);

        var regex = new Regex(
            $"{Regex.Escape(nomeParametro)}=([0-9a-fA-F]{{8}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{12}})",
            RegexOptions.IgnoreCase);

        var ids = new List<Guid>();
        foreach (Match match in regex.Matches(html))
            if (Guid.TryParse(match.Groups[1].Value, out var id) && !ids.Contains(id))
                ids.Add(id);

        return ids;
    }

    /// <summary>
    /// Extrai o valor (GUID) de um campo oculto de um formulário da página indicada
    /// (ex.: <c>&lt;input type="hidden" name="id" value="..."/&gt;</c>).
    /// </summary>
    public async Task<Guid> ObterIdCampoOcultoAsync(string url, string nomeCampo)
    {
        var html = await ObterHtmlAsync(url);

        var regex = new Regex(
            $"name=\"{Regex.Escape(nomeCampo)}\"[^>]*value=\"([0-9a-fA-F]{{8}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{12}})\"",
            RegexOptions.IgnoreCase);

        var match = regex.Match(html);

        if (!match.Success)
            throw new InvalidOperationException($"Campo oculto '{nomeCampo}' (GUID) não encontrado em '{url}'.");

        return Guid.Parse(match.Groups[1].Value);
    }

    /// <summary>
    /// Exige que a listagem contenha exatamente um registro e devolve o seu identificador.
    /// </summary>
    public async Task<Guid> ObterIdUnicoNaListagemAsync(string urlListagem)
    {
        var ids = await ObterIdsNaListagemAsync(urlListagem);

        if (ids.Count != 1)
            throw new InvalidOperationException(
                $"Esperava exatamente 1 registro em '{urlListagem}', encontrei {ids.Count}.");

        return ids[0];
    }

    /// <summary>
    /// Extrai o token de um link de convite presente no HTML (ex.: <c>...?token=xxxx</c>).
    /// </summary>
    public static string ExtrairTokenConvite(string html)
    {
        var match = RegexTokenConvite().Match(html);

        if (!match.Success)
            throw new InvalidOperationException("Token de convite não encontrado no HTML informado.");

        return match.Groups[1].Value;
    }

    // ------------------------------------------------------------------
    // POST JSON (header XSRF-TOKEN) e upload multipart
    // ------------------------------------------------------------------

    /// <summary>
    /// Envia um corpo JSON via POST, anexando o token antiforgery no header <c>XSRF-TOKEN</c>
    /// (obtido de <paramref name="urlObterToken"/>).
    /// </summary>
    public async Task<HttpResponseMessage> PostJsonAsync(string urlObterToken, string urlPost, object corpo)
    {
        var token = await ObterTokenAntiforgeryAsync(urlObterToken);

        var requisicao = new HttpRequestMessage(HttpMethod.Post, urlPost)
        {
            Content = new StringContent(JsonSerializer.Serialize(corpo), Encoding.UTF8, "application/json")
        };
        requisicao.Headers.Add("XSRF-TOKEN", token);

        return await HttpClient.SendAsync(requisicao);
    }

    /// <summary>
    /// Envia um arquivo via POST multipart/form-data, anexando o token antiforgery como campo
    /// do formulário e o conteúdo em <paramref name="nomeCampoArquivo"/>.
    /// </summary>
    public async Task<HttpResponseMessage> EnviarArquivoAsync(
        string urlObterToken,
        string urlPost,
        IDictionary<string, string> campos,
        string nomeCampoArquivo,
        string nomeArquivo,
        byte[] conteudo,
        string contentType = "text/plain")
    {
        var token = await ObterTokenAntiforgeryAsync(urlObterToken);

        using var multipart = new MultipartFormDataContent();

        foreach (var campo in campos ?? new Dictionary<string, string>())
            multipart.Add(new StringContent(campo.Value ?? string.Empty), campo.Key);

        multipart.Add(new StringContent(token), "__RequestVerificationToken");

        var arquivo = new ByteArrayContent(conteudo);
        arquivo.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        multipart.Add(arquivo, nomeCampoArquivo, nomeArquivo);

        return await HttpClient.PostAsync(urlPost, multipart);
    }

    // ------------------------------------------------------------------
    // ObterTodos
    // ------------------------------------------------------------------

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

            var meta = elemento.TryGetProperty("meta", out var propMeta) && propMeta.ValueKind != JsonValueKind.Null
                ? propMeta.ToString()
                : null;

            // Ignora o item de "nenhum registro localizado" (Guid vazio).
            if (val == Guid.Empty)
                continue;

            itens.Add(new ItemLista(label, val, meta));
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
