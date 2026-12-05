using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using MinhaCarteira.AppCliente.Models.Interface;
using MinhaCarteira.AppCliente.ViewModel.Base;

namespace MinhaCarteira.AppCliente.ViewModel;

public class AporteSonhoViewModel : BaseViewModel, IEntidade<Guid>
{
    public Guid Id { get; set; }

    public Guid SonhoId { get; set; }

    [DisplayName("Valor")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Informe um valor de aporte maior que zero.")]
    public decimal Valor { get; set; }

    [DisplayName("Data")]
    [DataType(DataType.Date)]
    public DateTime Data { get; set; } = DateTime.Today;

    [DisplayName("Observação")]
    [StringLength(500)]
    public string Observacao { get; set; }

    [DisplayName("Cadastro")]
    public DateTime DataCriacao { get; set; }

    [DisplayName("Alteração")]
    public DateTime? DataAlteracao { get; set; }

    public Guid ProprietarioId { get; set; }

    public bool Deletado { get; set; }
}
