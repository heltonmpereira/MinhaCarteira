using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MinhaCarteira.AppCliente.Models;
using MinhaCarteira.AppCliente.Models.Extrato;
using MinhaCarteira.AppCliente.Refit.Base;
using MinhaCarteira.AppCliente.ViewModel;
using Refit;

namespace MinhaCarteira.AppCliente.Refit;

public interface IImportarArquivoRefit : IBaseRefit<ImportarArquivoViewModel, Guid>
{
    [Post("/processar-arquivo")]
    Task<RespostaPaginadaServico<MovimentoBancarioViewModel>> ProcessarArquivo(FileUploadModel model);

    [Post("/importar-movimentos")]
    Task<RespostaServico<bool>> ImportarMovimentos(List<MovimentoBancarioViewModel> itens);
}
