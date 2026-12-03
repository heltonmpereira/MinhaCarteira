using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Dhani.Utilitarios.Filtro;
using Microsoft.Extensions.Configuration;
using MinhaCarteira.Definicao.Entidade;

namespace MinhaCarteira.Definicao.Helper;

public static class Utils
{
    public static ICriterio AdicionarFiltroProprietario(
        this ICriterio criterio,
        string idUsuarioLogado,
        string nomePropriedade = "ProprietarioId")
    {
        var filtroUsuarioLogado = new FiltroOpcao(
            nomePropriedade,
            TipoOperadorBusca.Igual,
            idUsuarioLogado,
            false);

        criterio ??= new FiltroBase();
        var grupo = new GrupoFiltro("Sistema", new[] { filtroUsuarioLogado });
        criterio.AdicionarGrupo(grupo);

        return criterio;
    }

    public static ICriterio AdicionarFiltroProprietarioOpcional(
        this ICriterio criterio,
        string idUsuarioLogado,
        string nomePropriedade = "ProprietarioId")
    {
        var filtroUsuarioLogado = new FiltroOpcao(
            nomePropriedade,
            TipoOperadorBusca.Igual,
            idUsuarioLogado,
            false,
            TipoOperadorLogico.Or);

        var filtroUsuarioNulo = new FiltroOpcao(
            nomePropriedade,
            TipoOperadorBusca.Igual,
            null,
            false,
            TipoOperadorLogico.Or);

        var grp = new GrupoFiltro("Proprietario")
        {
            RelacaoEntreFiltros = TipoOperadorLogico.Or
        };
        grp.AdicionarFiltro(filtroUsuarioNulo);
        grp.AdicionarFiltro(filtroUsuarioLogado);

        criterio ??= new FiltroBase();
        criterio.AdicionarGrupo(grp);

        return criterio;
    }

    public static ICriterio OrganizarIdFiltros(this ICriterio criterio)
    {
        var idxFiltro = 1;
        foreach (var grupoFiltroFiltro in criterio.GruposFiltro.SelectMany(grupoFiltro => grupoFiltro.Filtros.Where(w => w != null)))
            grupoFiltroFiltro.Id = idxFiltro++;

        return criterio;
    }

    private static string ObterDiretorioSeguro(string subPasta, IConfiguration config)
    {
        var raiz = Path.GetFullPath(config["Repositorio:CaminhoImagens"]);
        var destino = string.IsNullOrWhiteSpace(subPasta)
            ? raiz
            : Path.GetFullPath(Path.Combine(raiz, subPasta));

        var raizComSeparador = raiz.EndsWith(Path.DirectorySeparatorChar)
            ? raiz
            : raiz + Path.DirectorySeparatorChar;

        if (!destino.Equals(raiz, StringComparison.OrdinalIgnoreCase)
            && !destino.StartsWith(raizComSeparador, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Caminho de arquivo inválido.");

        Directory.CreateDirectory(destino);
        return destino;
    }
    private static byte[] ObterChaveAes(IConfiguration config)
    {
        var chave = config["Repositorio:Chave"];
        if (string.IsNullOrEmpty(chave))
            throw new InvalidOperationException("A chave Repositorio:Chave não está configurada.");

        var bytes = Encoding.UTF8.GetBytes(chave);
        if (bytes.Length is not (16 or 24 or 32))
            throw new InvalidOperationException("A chave Repositorio:Chave deve ter 16, 24 ou 32 bytes.");

        return bytes;
    }
    public static async Task<string> SalvarAsync(this Arquivo arquivo, IConfiguration _config)
    {
        var basePath = ObterDiretorioSeguro(arquivo.SubPasta, _config);
        Directory.CreateDirectory(basePath);

        var nomeArquivo = $"{arquivo.Id}{arquivo.Extensao}";
        var caminhoCompleto = Path.Combine(basePath, nomeArquivo);
        var bytes = Convert.FromBase64String(arquivo.Conteudo);

        using var aes = Aes.Create();
        aes.Key = ObterChaveAes(_config);
        aes.GenerateIV();

        using var arquivoStream = new FileStream(caminhoCompleto, FileMode.Create);
        await arquivoStream.WriteAsync(aes.IV);

        using var cryptoStream = new CryptoStream(arquivoStream, aes.CreateEncryptor(), CryptoStreamMode.Write);
        await cryptoStream.WriteAsync(bytes);
        await cryptoStream.FlushAsync();

        return nomeArquivo;
    }

    public static void Excluir(this Arquivo arquivo, IConfiguration _config)
    {
        var basePath = ObterDiretorioSeguro(arquivo.SubPasta, _config);

        var nomeArquivo = arquivo.Id + Path.GetExtension(arquivo.Nome);
        var caminhoCompleto = Path.Combine(basePath, nomeArquivo);

        if (File.Exists(caminhoCompleto))
            File.Delete(caminhoCompleto);
    }

    public static async Task<string> LerBase64CifradaAsync(this Arquivo arquivo, IConfiguration _config)
    {
        var basePath = ObterDiretorioSeguro(arquivo.SubPasta, _config);

        var nomeArquivo = $"{arquivo.Id}{arquivo.Extensao}";
        var caminhoCompleto = Path.Combine(basePath, nomeArquivo);

        if (!File.Exists(caminhoCompleto))
            return null;

        using var aes = Aes.Create();
        aes.Key = ObterChaveAes(_config);

        using var arquivoStream = new FileStream(caminhoCompleto, FileMode.Open);
        var iv = new byte[aes.BlockSize / 8]; // 16bytes
        await arquivoStream.ReadExactlyAsync(iv);
        aes.IV = iv;

        using var cryptoStream = new CryptoStream(arquivoStream, aes.CreateDecryptor(), CryptoStreamMode.Read);
        using var memoryStream = new MemoryStream();

        await cryptoStream.CopyToAsync(memoryStream);
        return Convert.ToBase64String(memoryStream.ToArray());
    }
}