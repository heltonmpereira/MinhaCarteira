using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using MinhaCarteira.AppCliente.Models.Interface;
using MinhaCarteira.AppCliente.ViewModel.Base;

namespace MinhaCarteira.AppCliente.ViewModel;

public class ConviteOrganizacaoViewModel : BaseViewModel, IEntidade<Guid>
{
    public ConviteOrganizacaoViewModel()
    {
        DataExpiracao = DateTime.Now.AddDays(7);
    }

    public Guid Id { get; set; }

    [DisplayName("E-mail do convidado")]
    [Required(ErrorMessage = "O preenchimento do campo {0} é obrigatório.")]
    [EmailAddress(ErrorMessage = "Por gentileza, forneça um endereço de e-mail válido.")]
    public string Email { get; set; }

    public string Token { get; set; }

    [DisplayName("Expira em")]
    [Required(ErrorMessage = "O preenchimento do campo {0} é obrigatório.")]
    public DateTime DataExpiracao { get; set; }

    [DisplayName("Aceito")]
    public bool Aceito { get; set; }

    [DisplayName("Data do aceite")]
    public DateTime? DataAceite { get; set; }

    [DisplayName("Cadastro")]
    public DateTime DataCadastro { get; set; }

    [DisplayName("Alteração")]
    public DateTime DataAtualizacao { get; set; }

    public bool Deletado { get; set; }
}
