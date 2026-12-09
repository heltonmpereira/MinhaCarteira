using System;
using System.IO;

namespace MinhaCarteira.Teste.AppCliente.Base;

/// <summary>
/// Localiza o diretório fonte de um projeto a partir do diretório de execução dos testes.
/// Usado para definir o ContentRoot da aplicação cliente, de modo que as Views Razor e os
/// arquivos de configuração (appsettings) sejam resolvidos corretamente no host de teste.
/// </summary>
public static class DiretorioProjeto
{
    public static string Localizar(string nomeProjeto)
    {
        var diretorio = new DirectoryInfo(AppContext.BaseDirectory);

        while (diretorio != null)
        {
            var candidato = Path.Combine(diretorio.FullName, nomeProjeto);

            if (Directory.Exists(candidato) &&
                File.Exists(Path.Combine(candidato, $"{nomeProjeto}.csproj")))
            {
                return candidato;
            }

            diretorio = diretorio.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Não foi possível localizar o diretório do projeto '{nomeProjeto}' a partir de '{AppContext.BaseDirectory}'.");
    }
}
