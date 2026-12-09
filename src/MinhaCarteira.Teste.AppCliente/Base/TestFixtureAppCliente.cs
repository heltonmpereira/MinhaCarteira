using System;
using Microsoft.AspNetCore.Mvc.Testing;
using MinhaCarteira.Teste.AppCliente.Helper;

namespace MinhaCarteira.Teste.AppCliente.Base;

/// <summary>
/// Fixture de uma coleção E2E do AppCliente. Mantém viva uma instância da API apontando para um
/// banco PostgreSQL dedicado (criado no container compartilhado) e uma instância da aplicação
/// cliente ligada a ela. Uma fixture — e um banco — por coleção, o que permite ao xUnit executar
/// as coleções em paralelo.
/// </summary>
public class TestFixtureAppCliente : IDisposable
{
    private readonly string _connectionString;

    public ServidorApiFactory ServidorApi { get; }
    public AppClienteFactory AppCliente { get; }

    public TestFixtureAppCliente()
    {
        _connectionString = ContainerPostgresCompartilhado.CriarBanco();

        ServidorApi = new ServidorApiFactory(_connectionString);

        // Constrói/sobe o host da API (dispara as migrations no banco dedicado à coleção).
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
        ContainerPostgresCompartilhado.RemoverBanco(_connectionString);
        GC.SuppressFinalize(this);
    }
}
