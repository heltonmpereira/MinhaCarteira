using System;
using Microsoft.AspNetCore.Mvc.Testing;
using MinhaCarteira.Teste.AppCliente.Helper;
using Xunit;

namespace MinhaCarteira.Teste.AppCliente.Base;

/// <summary>
/// Fixture compartilhada da suíte E2E pelo AppCliente. Mantém viva uma instância da API
/// (com banco isolado em container) e uma instância da aplicação cliente ligada a ela.
/// </summary>
public class TestFixtureAppCliente : IDisposable
{
    public ServidorApiFactory ServidorApi { get; }
    public AppClienteFactory AppCliente { get; }

    public TestFixtureAppCliente()
    {
        ServidorApi = new ServidorApiFactory();

        // Constrói/sobe o host da API (dispara as migrations no banco do container).
        ServidorApi.CreateClient().Dispose();

        AppCliente = new AppClienteFactory(ServidorApi);
    }

    /// <summary>
    /// Cria um cliente HTTP isolado (com seu próprio cookie jar) já apontando para o AppCliente.
    /// </summary>
    public ClienteWeb CriarCliente()
    {
        var http = AppCliente.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        // O AppCliente assume um navegador real (analisa o User-Agent em PadraoController).
        http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
            "(KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

        return new ClienteWeb(http);
    }

    public void Dispose()
    {
        AppCliente?.Dispose();
        ServidorApi?.Dispose();
        GC.SuppressFinalize(this);
    }
}

[CollectionDefinition("TestesE2EAppCliente")]
public class TestCollectionAppCliente : ICollectionFixture<TestFixtureAppCliente>
{
}
