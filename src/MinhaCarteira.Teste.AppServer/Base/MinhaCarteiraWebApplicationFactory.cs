using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using MinhaCarteira.AppServer;
using Testcontainers.PostgreSql;

namespace MinhaCarteira.Teste.AppServer.Base;

/// <summary>
/// Sobe um PostgreSQL isolado em container (Testcontainers) para cada execução de testes.
/// Isso elimina a dependência de um banco local e garante paridade com o PostgreSQL de produção.
/// Requer Docker disponível no ambiente (local ou runner do CI).
/// </summary>
public class MinhaCarteiraWebApplicationFactory : WebApplicationFactory<Startup>
{
    private readonly PostgreSqlContainer _bancoTeste = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("minhacarteira_teste")
        .WithUsername("teste")
        .WithPassword("teste")
        .Build();

    public MinhaCarteiraWebApplicationFactory()
    {
        // Garante que o container esteja pronto antes de qualquer host ser construído.
        _bancoTeste.StartAsync().GetAwaiter().GetResult();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString = _bancoTeste.GetConnectionString();

        builder.ConfigureAppConfiguration(cfg =>
        {
            cfg.SetBasePath(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location));
            cfg.AddJsonFile("appsettingsTest.json", false);

            // Sobrescreve a connection string com o PostgreSQL do container (maior prioridade).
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
