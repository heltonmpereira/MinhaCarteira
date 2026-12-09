using System;
using Npgsql;
using Testcontainers.PostgreSql;

namespace MinhaCarteira.Teste.AppCliente.Base;

/// <summary>
/// Container PostgreSQL único, compartilhado por toda a suíte E2E do AppCliente e reaproveitado
/// entre execuções (<c>WithReuse</c>). Cada coleção de testes cria o seu próprio banco isolado
/// dentro desse container, o que permite executar as coleções em paralelo sem o custo de subir
/// um container por coleção.
/// </summary>
public static class ContainerPostgresCompartilhado
{
    private const string Usuario = "teste";
    private const string Senha = "teste";

    private static readonly Lazy<PostgreSqlContainer> Container = new(() =>
    {
        var container = new PostgreSqlBuilder("postgres:16-alpine")
            .WithDatabase("postgres")
            .WithUsername(Usuario)
            .WithPassword(Senha)
            .WithReuse(true)
            .Build();

        container.StartAsync().GetAwaiter().GetResult();
        return container;
    });

    /// <summary>
    /// Cria um banco novo e isolado no container compartilhado e devolve a connection string para ele.
    /// </summary>
    public static string CriarBanco()
    {
        var nomeBanco = "teste_" + Guid.NewGuid().ToString("N");

        using (var conexao = new NpgsqlConnection(Container.Value.GetConnectionString()))
        {
            conexao.Open();
            using var comando = conexao.CreateCommand();
            comando.CommandText = $"CREATE DATABASE \"{nomeBanco}\"";
            comando.ExecuteNonQuery();
        }

        return new NpgsqlConnectionStringBuilder(Container.Value.GetConnectionString())
        {
            Database = nomeBanco
        }.ConnectionString;
    }

    /// <summary>
    /// Remove o banco criado por <see cref="CriarBanco"/> para não acumular dados entre coleções/execuções.
    /// </summary>
    public static void RemoverBanco(string connectionString)
    {
        try
        {
            var nomeBanco = new NpgsqlConnectionStringBuilder(connectionString).Database;

            using var conexao = new NpgsqlConnection(Container.Value.GetConnectionString());
            conexao.Open();

            // Encerra conexões remanescentes (pool do host já descartado) antes de remover o banco.
            using (var encerrar = conexao.CreateCommand())
            {
                encerrar.CommandText =
                    "SELECT pg_terminate_backend(pid) FROM pg_stat_activity " +
                    "WHERE datname = @banco AND pid <> pg_backend_pid()";
                encerrar.Parameters.AddWithValue("banco", nomeBanco);
                encerrar.ExecuteNonQuery();
            }

            using var comando = conexao.CreateCommand();
            comando.CommandText = $"DROP DATABASE IF EXISTS \"{nomeBanco}\"";
            comando.ExecuteNonQuery();
        }
        catch
        {
            // A limpeza do banco é best-effort e não deve falhar a suíte.
        }
    }
}
