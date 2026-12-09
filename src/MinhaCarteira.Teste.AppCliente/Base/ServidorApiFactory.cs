using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using MinhaCarteira.AppServer;

namespace MinhaCarteira.Teste.AppCliente.Base;

/// <summary>
/// Sobe a API (AppServer) para os testes E2E apontando para um banco PostgreSQL isolado.
/// O container é gerenciado por <see cref="ContainerPostgresCompartilhado"/>; aqui apenas
/// recebemos a connection string do banco dedicado à coleção de testes.
/// </summary>
public class ServidorApiFactory(string connectionString) : WebApplicationFactory<Startup>
{
    private readonly string _connectionString = connectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(cfg =>
        {
            cfg.SetBasePath(AppContext.BaseDirectory);
            cfg.AddJsonFile("appsettingsTest.json", false);

            cfg.AddInMemoryCollection(new Dictionary<string, string>
            {
                ["ConnectionStrings:Default"] = _connectionString
            });
        });
    }
}
