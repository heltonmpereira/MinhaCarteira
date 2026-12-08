using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Modelo;
using MinhaCarteira.Teste.AppServer.Base;
using MinhaCarteira.Teste.AppServer.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppServer.Testes;

/// <summary>
/// Garante que um usuário autenticado não consiga ler, listar, alterar ou remover
/// registros pertencentes a outro usuário (isolamento por OrganizacaoId).
/// Usa CentroClassificacao, entidade simples escopada à organização.
/// </summary>
[Collection("TestesDeIntegracao")]
public class IsolamentoDadosUsuarioTest(TestFixture fixture)
{
    private const string Rota = "/api/CentroClassificacao";
    private readonly HttpClient _client = fixture.Client;

    [Fact]
    public async Task UsuarioNaoDeveAcessarCentroClassificacaoDeOutroUsuario()
    {
        var usuarioA = await _client.RegistrarUsuarioUnicoAsync("iso_user_a");
        var usuarioB = await _client.RegistrarUsuarioUnicoAsync("iso_user_b");

        var tokenA = await _client.ObterTokenLogin(usuarioA.Username, usuarioA.Senha);
        var tokenB = await _client.ObterTokenLogin(usuarioB.Username, usuarioB.Senha);

        Assert.False(string.IsNullOrWhiteSpace(tokenA));
        Assert.False(string.IsNullOrWhiteSpace(tokenB));

        // A cadastra o próprio centro de classificação
        var centroA = new CentroClassificacao { Nome = "Centro privado de A", EhDespesa = true };
        var (statusCriacao, corpoCriacao) = await _client
            .EnviarPostComStatusAsync<RespostaServico<CentroClassificacao>>(Rota, centroA, tokenA);

        Assert.Equal(HttpStatusCode.OK, statusCriacao);
        Assert.NotNull(corpoCriacao.Dados);

        var idCentroA = corpoCriacao.Dados.Id;
        Assert.Equal<Guid?>(usuarioA.UsuarioId, corpoCriacao.Dados.CriadoPorUsuarioId); // a autoria é do usuário A

        // B não pode LER o registro de A
        var (statusLeitura, corpoLeitura) = await _client
            .EnviarGetComStatusAsync<RespostaServico<CentroClassificacao>>($"{Rota}/{idCentroA}", tokenB);
        Assert.NotEqual(HttpStatusCode.OK, statusLeitura);
        Assert.Null(corpoLeitura?.Dados);

        // B não vê o registro de A na LISTAGEM
        var listaB = await _client.EnviarGetAsync<CentroClassificacao>(Rota, tokenB);
        var idsVisiveisParaB = (listaB.Dados ?? new List<CentroClassificacao>()).Select(x => x.Id);
        Assert.DoesNotContain(idCentroA, idsVisiveisParaB);

        // B não pode ALTERAR o registro de A
        var centroInvasor = new CentroClassificacao { Id = idCentroA, Nome = "Alterado por B", EhDespesa = true };
        var (statusAlteracao, _) = await _client
            .EnviarPutComStatusAsync<RespostaServico<CentroClassificacao>>(Rota, centroInvasor, tokenB);
        Assert.NotEqual(HttpStatusCode.OK, statusAlteracao);

        // B não pode REMOVER o registro de A
        var (statusRemocao, _) = await _client
            .EnviarDeleteComStatusAsync<RespostaServico<int?>>($"{Rota}/{idCentroA}", tokenB);
        Assert.NotEqual(HttpStatusCode.OK, statusRemocao);

        // A continua com acesso e o dado permanece intacto
        var (statusLeituraA, corpoLeituraA) = await _client
            .EnviarGetComStatusAsync<RespostaServico<CentroClassificacao>>($"{Rota}/{idCentroA}", tokenA);
        Assert.Equal(HttpStatusCode.OK, statusLeituraA);
        Assert.Equal("Centro privado de A", corpoLeituraA.Dados.Nome);
    }

    [Fact]
    public async Task EndpointProtegidoSemTokenDeveSerBloqueado()
    {
        var (status, _) = await _client
            .EnviarGetComStatusAsync<RespostaPaginadaServico<CentroClassificacao>>(Rota, token: null);

        Assert.Equal(HttpStatusCode.Unauthorized, status);
    }
}
