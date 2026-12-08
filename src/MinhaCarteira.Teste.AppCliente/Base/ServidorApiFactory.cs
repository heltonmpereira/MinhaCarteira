using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using MinhaCarteira.AppServer;
using Testcontainers.PostgreSql;

namespace MinhaCarteira.Teste.AppCliente.Base;

/// <summary>
/// Sobe a API (AppServer) para os testes E2E, usando um PostgreSQL isolado em container
/// (Testcontainers). A aplicação cliente será ligada a este servidor em memória.
/// </summary>
public class ServidorApiFactory : WebApplicationFactory<Startup>
{
    private readonly PostgreSqlContainer _bancoTeste = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("minhacarteira_teste_appcliente")
        .WithUsername("teste")
        .WithPassword("teste")
        .Build();

    public ServidorApiFactory()
    {
        _bancoTeste.StartAsync().GetAwaiter().GetResult();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString = _bancoTeste.GetConnectionString();

        builder.ConfigureAppConfiguration(cfg =>
        {
            cfg.SetBasePath(AppContext.BaseDirectory);
            cfg.AddJsonFile("appsettingsTest.json", false);

            cfg.AddInMemoryCollection(new Dictionary<string, string>
            {
                ["ConnectionStrings:Default"] = connectionString
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
            _bancoTeste.DisposeAsync().AsTask().GetAwaiter().GetResult();
    }
}
