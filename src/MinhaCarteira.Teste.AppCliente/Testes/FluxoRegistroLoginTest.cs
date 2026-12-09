using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using MinhaCarteira.Teste.AppCliente.Base;
using MinhaCarteira.Teste.AppCliente.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Testes;

[Collection("E2E.FluxoRegistroLogin")]
public class FluxoRegistroLoginTest(TestFixtureAppCliente fixture)
{
    [Fact]
    public async Task DeveRegistrarUsuarioECriarOrganizacaoEAutenticarPeloAppCliente()
    {
        var web = fixture.CriarCliente();

        var conta = await web.RegistrarOrganizacaoEAutenticarAsync();

        // Após o registro o usuário é autenticado automaticamente e acessa uma tela protegida.
        var paginaProtegida = await web.GetAsync("/Pessoa/Index");

        Assert.Equal(HttpStatusCode.OK, paginaProtegida.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(conta.Username));
    }

    [Fact]
    public async Task DeveAutenticarNovamenteComAsCredenciaisRegistradas()
    {
        var web = fixture.CriarCliente();

        var conta = await web.RegistrarOrganizacaoEAutenticarAsync();

        // Sai da sessão atual...
        var saida = await web.GetAsync("/Login/Sair");
        Assert.True(saida.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found);

        // ... e tenta acessar uma tela protegida: deve redirecionar para o login.
        var semSessao = await web.GetAsync("/Pessoa/Index");
        Assert.True(semSessao.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found);

        // Faz login novamente pelas credenciais registradas.
        var login = await web.PostFormAsync(
            "/Login/Index",
            "/Login/Index",
            new Dictionary<string, string>
            {
                ["Username"] = conta.Username,
                ["Password"] = conta.Senha
            });

        Assert.True(login.StatusCode is HttpStatusCode.Redirect or HttpStatusCode.Found);

        var aposLogin = await web.GetAsync("/Pessoa/Index");
        Assert.Equal(HttpStatusCode.OK, aposLogin.StatusCode);
    }
}
