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
/// Garante que informações não vazem entre organizações (isolamento por OrganizacaoId):
/// um usuário/administrador de uma organização não acessa dados de outra.
/// </summary>
[Collection("TestesDeIntegracao")]
public class IsolamentoDadosOrganizacaoTest(TestFixture fixture)
{
    private readonly HttpClient _client = fixture.Client;

    [Fact]
    public async Task UsuarioNaoDeveAcessarUsuarioDeOutraOrganizacao()
    {
        var usuarioA = await _client.RegistrarUsuarioUnicoAsync("iso_org_a");
        var usuarioB = await _client.RegistrarUsuarioUnicoAsync("iso_org_b");

        Assert.NotEqual(usuarioA.OrganizacaoId, usuarioB.OrganizacaoId);

        var tokenA = await _client.ObterTokenLogin(usuarioA.Username, usuarioA.Senha);
        var tokenB = await _client.ObterTokenLogin(usuarioB.Username, usuarioB.Senha);

        // A acessa o próprio usuário (controle positivo)
        var (statusProprio, corpoProprio) = await _client
            .EnviarGetComStatusAsync<RespostaServico<Usuario>>($"/api/Login/{usuarioA.UsuarioId}", tokenA);
        Assert.Equal(HttpStatusCode.OK, statusProprio);
        Assert.Equal(usuarioA.UsuarioId, corpoProprio.Dados.Id);

        // A NÃO acessa usuário de outra organização
        var (statusCruzado, corpoCruzado) = await _client
            .EnviarGetComStatusAsync<RespostaServico<Usuario>>($"/api/Login/{usuarioB.UsuarioId}", tokenA);
        Assert.NotEqual(HttpStatusCode.OK, statusCruzado);
        Assert.Null(corpoCruzado?.Dados);

        // B NÃO acessa usuário da organização de A
        var (statusCruzado2, _) = await _client
            .EnviarGetComStatusAsync<RespostaServico<Usuario>>($"/api/Login/{usuarioA.UsuarioId}", tokenB);
        Assert.NotEqual(HttpStatusCode.OK, statusCruzado2);
    }

    [Fact]
    public async Task ListagemDeUsuariosDeveSerRestritaAOrganizacaoDoAdministrador()
    {
        const string rotaUsuarios = "/api/Usuario";

        var tokenSuperAdmin = await _client.ObterTokenLogin("admin", "admin");
        Assert.False(string.IsNullOrWhiteSpace(tokenSuperAdmin));

        var usuarioOrg = await _client.RegistrarUsuarioUnicoAsync("iso_org_list");

        // Concede o papel Admin ao usuário da organização de teste (preservando os demais usuários do papel)
        var papelAdmin = await _client.ObterPapelAsync("Admin", tokenSuperAdmin);
        await _client.AtribuirPapelPreservandoUsuariosAsync(papelAdmin.Id, usuarioOrg.UsuarioId, tokenSuperAdmin);

        // Novo login para obter um token que já contenha o papel de administrador
        var tokenOrgAdmin = await _client.ObterTokenLogin(usuarioOrg.Username, usuarioOrg.Senha);
        Assert.False(string.IsNullOrWhiteSpace(tokenOrgAdmin));

        // Listagem do administrador da organização: apenas usuários da própria organização
        var (statusLista, lista) = await _client
            .EnviarGetComStatusAsync<RespostaPaginadaServico<Usuario>>(rotaUsuarios, tokenOrgAdmin);
        Assert.Equal(HttpStatusCode.OK, statusLista);

        var usuariosVisiveis = lista.Dados ?? new List<Usuario>();
        Assert.NotEmpty(usuariosVisiveis);
        Assert.Contains(usuariosVisiveis, u => u.Id == usuarioOrg.UsuarioId);
        Assert.All(usuariosVisiveis, u => Assert.Equal(usuarioOrg.OrganizacaoId, u.OrganizacaoId));

        // O administrador da organização não acessa usuário de outra organização
        var usuarioOutraOrg = await _client.RegistrarUsuarioUnicoAsync("iso_org_outra");
        var (statusCruzado, _) = await _client
            .EnviarGetComStatusAsync<RespostaServico<Usuario>>($"{rotaUsuarios}/{usuarioOutraOrg.UsuarioId}", tokenOrgAdmin);
        Assert.NotEqual(HttpStatusCode.OK, statusCruzado);
    }

    [Fact]
    public async Task UsuarioSemPapelAdministrativoNaoDeveListarUsuarios()
    {
        var usuarioSemPapel = await _client.RegistrarUsuarioUnicoAsync("iso_org_sem_papel");
        var token = await _client.ObterTokenLogin(usuarioSemPapel.Username, usuarioSemPapel.Senha);

        var (status, _) = await _client
            .EnviarGetComStatusAsync<RespostaPaginadaServico<Usuario>>("/api/Usuario", token);

        Assert.Equal(HttpStatusCode.Forbidden, status);
    }
}
