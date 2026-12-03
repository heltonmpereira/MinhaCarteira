using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using MinhaCarteira.AppServer.Helper;
using MinhaCarteira.Definicao.Modelo;
using MinhaCarteira.Modelo.Data;
using Newtonsoft.Json;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace MinhaCarteira.AppServer;

public class Startup(IConfiguration configuration)
{
    private const string nomePoliticaCors = "_policySpecifOrigin";
    public IConfiguration Configuration { get; } = configuration;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services
            .AddControllers(opt =>
            {
                //opt.AllowEmptyInputInBodyModelBinding = true;
                opt.Filters.Add<AuditoriaActionFilter>();
            })
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });

        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Title = "MinhaCarteira - API",
                    Version = "v1"
                });

            c.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT Authorization header. Ex: 'Bearer {token}'. Header opcional X-Client-Request-Id para idempotência de POST/PUT/DELETE."
            });

            c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("bearer", document)] = []
            });
        });

        var origins = Configuration.GetSection("CorsOrigins").Value.Split(',').Select(s => s.Trim()).ToArray();
        if (origins != null && origins.Length > 0)
        {
            services.AddCors(x => x.AddPolicy(
            name: nomePoliticaCors,
            policy =>
            {
                policy
                    .WithOrigins(origins)
                    .SetIsOriginAllowedToAllowWildcardSubdomains()
                    //.AllowAnyMethod()
                    .AllowAnyHeader()
                    ;
            }));
        }

        services.Configure<JwtOptions>(Configuration.GetSection(JwtOptions.Secao));
        services.AdicionarAutenticacao(Configuration);
        services.AdicionarDados(
            Configuration.GetConnectionString("Default"));

        services.AddAntiforgery(options =>
        {
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        using (var scope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope())
        {
            scope.ServiceProvider
                .GetService<MinhaCarteiraContext>()?
                .Database
                .Migrate();
        }

        // Definindo a cultura padrão: pt-BR
        var supportedCultures = new[] { new CultureInfo("pt-BR") };
        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture(culture: "pt-BR", uiCulture: "pt-BR"),
            SupportedCultures = supportedCultures,
            SupportedUICultures = supportedCultures
        });

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async ctxt =>
                {
                    var feature = ctxt.Features.Get<IExceptionHandlerFeature>();
                    if (feature?.Error != null)
                        Log.Error(
                            feature.Error,
                            "Erro não tratado em {Metodo} {Path}",
                            ctxt.Request.Method, ctxt.Request.Path);

                    ctxt.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    ctxt.Response.ContentType = "application/json";

                    var resposta = new RespostaServico<object>(
                        dados: null,
                        mensagem: "Ocorreu um erro inesperado. Contate o suporte técnico.")
                    {
                        BemSucedido = false,
                        MensagemErro = "Ocorreu um erro inesperado. Contate o suporte técnico.",
                        StatusCode = System.Net.HttpStatusCode.InternalServerError
                    };

                    await ctxt.Response.WriteAsync(JsonConvert.SerializeObject(resposta));
                });
            });
        }

        Debug.WriteLine(Configuration["SwaggerEndpoint"]);
        var swaggerUsuario = Configuration["Swagger:Usuario"];
        var swaggerSenha = Configuration["Swagger:Senha"];
        var swaggerProtegido = !string.IsNullOrWhiteSpace(swaggerUsuario);

        if (swaggerProtegido)
        {
            if (!env.IsProduction() || swaggerProtegido)
            {
                app.Use(async (context, next) =>
                {
                    if (!context.Request.Path.StartsWithSegments("/swagger"))
                    {
                        await next();
                        return;
                    }

                    var cabecalho = context.Request.Headers.Authorization.ToString();

                    if (cabecalho.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            var decodificado = Encoding.UTF8.GetString(
                                Convert.FromBase64String(cabecalho["Basic ".Length..]));
                            var partes = decodificado.Split(':', 2);

                            if (partes.Length == 2 &&
                                CryptographicOperations.FixedTimeEquals(
                                    Encoding.UTF8.GetBytes(partes[0]), Encoding.UTF8.GetBytes(swaggerUsuario)) &&
                                CryptographicOperations.FixedTimeEquals(
                                    Encoding.UTF8.GetBytes(partes[1]), Encoding.UTF8.GetBytes(swaggerSenha ?? string.Empty)))
                            {
                                await next();
                                return;
                            }
                        }
                        catch (FormatException)
                        {
                            // header Base64 inválido/ausente → cai no 401 abaixo
                        }
                    }

                    context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger\", charset=\"UTF-8\"";
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                });
            }
        }

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint(
                $"{Configuration["UrlBase"]}{Configuration["SwaggerEndpoint"]}",
                "MinhaCarteira - API v1");
            c.InjectStylesheet($"{Configuration["UrlBase"]}/css/SwaggerDark.css");
            c.DocExpansion(DocExpansion.None);
        });

        app.UseFileServer(new FileServerOptions()
        {
            EnableDefaultFiles = true
        });

        app.UseHttpsRedirection();

        app.UseRouting();
        app.UseCors(nomePoliticaCors);
        app.UseAuthentication();
        app.UseAuthorization();

        //Registered before static files to always set header
        app.UseHsts(options => options.MaxAge(days: 365).IncludeSubdomains().Preload());
        app.UseXContentTypeOptions();
        app.UseReferrerPolicy(opts => opts.NoReferrer());
        app.UseNoCacheHttpHeaders();
        app.UseXfo(xfo => xfo.SameOrigin());
        app.UseXXssProtection(options => options.EnabledWithBlockMode());
        app.UseRedirectValidation(opts =>
        {
            opts.AllowSameHostRedirectsToHttps();
            opts.AllowSameHostRedirectsToHttps(10443); //Allow redirects to custom HTTPS port
            //opts.AllowedDestinations("http://www.nwebsec.com/", "https://www.google.com/accounts/");
        });

        var securitytxt = $"Contact: contato@dhanidias.com.br\r\nExpires: Mon, 01 Aug 2050 00:00 +0300";
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers().RequireCors(nomePoliticaCors);

            endpoints.MapGet("/.well-known/security.txt", () => securitytxt);
            endpoints.MapGet("/security.txt", () => securitytxt);
            //endpoints.MapGet("/", () => "API rodando no Render!");
        });
    }
}