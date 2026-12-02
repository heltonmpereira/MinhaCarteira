using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MinhaCarteira.AppServer.Helper;
using MinhaCarteira.Definicao.Interface.Servico.Resposta;
using MinhaCarteira.Definicao.Modelo;
using Serilog;

public static class RespostaServicoExtensions
{
    private const string MensagemErroGenerico = "Ocorreu um erro interno ao processar a solicitação.";

    extension<T>(Task<IRespostaServico<T>> tarefa)
    {
        public async Task<IActionResult> ToResult()
        {
            try
            {
                var resultado = await tarefa.ConfigureAwait(false);

                IActionResult resposta = resultado is null || !resultado.BemSucedido
                    ? ServicoHelper.BadRequest(resultado, resultado?.StatusCode ?? HttpStatusCode.InternalServerError)
                    : ServicoHelper.Ok(resultado);

                resposta.DefinirCodigoStatus<T>();
                return resposta;
            }
            catch (Exception e)
            {
                Log.Error(e, "Erro ao processar resposta do serviço.");

                return ServicoHelper.StatusCode(
                    (int)HttpStatusCode.InternalServerError,
                    new RespostaServico<Exception>(null, MensagemErroGenerico)
                    {
                        BemSucedido = false,
                        MensagemErro = MensagemErroGenerico
                    });
            }
        }
    }

    extension<T>(Task<IRespostaPaginadaServico<T>> tarefa)
    {
        public async Task<IActionResult> ToPagedResult()
        {
            try
            {
                var resultado = await tarefa.ConfigureAwait(false);
                var item = resultado ?? new RespostaPaginadaServico<T>(dados: null);

                IActionResult resposta = item.BemSucedido
                    ? ServicoHelper.Ok(item)
                    : ServicoHelper.BadRequest(item);

                resposta.DefinirCodigoStatus<IList<T>>();
                return resposta;
            }
            catch (Exception e)
            {
                Log.Error(e, "Erro ao processar resposta paginada do serviço.");

                return ServicoHelper.StatusCode(
                    (int)HttpStatusCode.InternalServerError,
                    new RespostaPaginadaServico<Exception>(
                        dados: null,
                        numeroPagina: 0,
                        itensPorPagina: 1,
                        totalRegistros: 0,
                        mensagem: MensagemErroGenerico)
                    {
                        BemSucedido = false,
                        MensagemErro = MensagemErroGenerico
                    });
            }
        }
    }
}