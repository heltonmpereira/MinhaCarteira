using System.Net;

namespace MinhaCarteira.Definicao.Interface.Servico.Resposta;

public interface IRespostaServico
{
    HttpStatusCode? StatusCode { get; set; }
    string Mensagem { get; set; }
    bool BemSucedido { get; set; }
    string MensagemErro { get; set; }
}

public interface IRespostaServico<T> : IRespostaServico
{
    T Dados { get; set; }
}