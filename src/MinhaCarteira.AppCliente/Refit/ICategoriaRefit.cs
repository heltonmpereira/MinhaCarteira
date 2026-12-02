using System;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;

namespace MinhaCarteira.AppCliente.Refit;

public interface ICategoriaRefit : IBaseRefit<CategoriaViewModel, Guid>
{
    //[Get("/")]
    //Task<RespostaPaginadaServico<CategoriaViewModel>> Navegar(string criterioJson, bool exibirRegistrosDeletados);

    //[Get("/{id}")]
    //Task<RespostaServico<CategoriaViewModel>> ObterPorId(Guid id);

    //[Put("/")]
    //Task<RespostaServico<CategoriaViewModel>> Alterar(CategoriaViewModel item);

    //[Post("/")]
    //Task<RespostaServico<CategoriaViewModel>> Incluir(CategoriaViewModel item);

    //[Delete("/{id}")]
    //Task<RespostaServico<int>> Deletar(Guid id);
}
