using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using MinhaCarteira.AppCliente;

namespace MinhaCarteira.Teste.AppCliente.Base;

/// <summary>
/// Sobe a aplicação cliente (MVC) e liga todos os clientes Refit ao TestServer em memória
/// da API (<see cref="ServidorApiFactory"/>), de modo que os testes exercitem o fluxo real
/// (controller -> Refit -> API) sem abrir portas de rede.
/// </summary>
public class AppClienteFactory(ServidorApiFactory servidorApi) : WebApplicationFactory<Startup>
{
    private readonly ServidorApiFactory _servidorApi = servidorApi;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Aponta o ContentRoot para a pasta fonte do AppCliente, garantindo que o host de teste
        // encontre as Views Razor compiladas em tempo de execução e o appsettings.json real.
        builder.UseContentRoot(DiretorioProjeto.Localizar("MinhaCarteira.AppCliente"));
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, cfg) =>
        {
            cfg.AddInMemoryCollection(new Dictionary<string, string>
            {
                // O endereço em si é ignorado (o handler do TestServer intercepta a chamada),
                // mas o esquema precisa ser https para não acionar o UseHttpsRedirection.
                ["BaseUrlApi"] = "https://localhost/api",
                ["DataProtection:KeysPath"] = Path.Combine(
                    Path.GetTempPath(),
                    "minhacarteira-dp-" + Guid.NewGuid().ToString("N"))
            });
        });

        builder.ConfigureServices(services =>
        {
            // Redireciona TODOS os clientes HTTP (Refit) para o TestServer da API.
            services.ConfigureAll<HttpClientFactoryOptions>(options =>
            {
                options.HttpMessageHandlerBuilderActions.Add(httpBuilder =>
                {
                    httpBuilder.PrimaryHandler = _servidorApi.Server.CreateHandler();
                });
            });
        });
    }
}
