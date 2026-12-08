using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using MinhaCarteira.AppCliente.Attribute;

namespace MinhaCarteira.AppCliente.ViewModel.Login;

public class AceitarConviteViewModel
{
    [Required(ErrorMessage = "O preenchimento do campo {0} é obrigatório.")]
    public string Token { get; set; }

    [DisplayName("E-mail")]
    public string Email { get; set; }

    [DisplayName("Organização")]
    public string NomeOrganizacao { get; set; }

    public bool Valido { get; set; } = true;

    public string Mensagem { get; set; }

    [Required(ErrorMessage = "O preenchimento do campo {0} é obrigatório.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O preenchimento do campo {0} é obrigatório.")]
    public string Sobrenome { get; set; }

    [DisplayName("Usuário")]
    [Required(ErrorMessage = "O preenchimento do campo {0} é obrigatório.")]
    public string Username { get; set; }

    [DisplayName("Senha")]
    [Required(ErrorMessage = "O preenchimento do campo {0} é obrigatório.")]
    [MinLength(8, ErrorMessage = "A senha deve ter no mínimo {1} caracteres.")]
    [MaxLength(12, ErrorMessage = "A senha deve ter no máximo {1} caracteres.")]
    [HasAtLeastOneLowerCaseLetter]
    [HasAtLeastOneUpperCaseLetter]
    [HasAtLeastOneNumber]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [DisplayName("Confirmar senha")]
    [Required(ErrorMessage = "O preenchimento do campo {0} é obrigatório.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Os campos {0} e {1} devem ser iguais")]
    public string ConfirmarPassword { get; set; }
}
