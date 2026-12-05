using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using MinhaCarteira.AppCliente.Models.Interface;
using MinhaCarteira.AppCliente.ViewModel.Base;

namespace MinhaCarteira.AppCliente.ViewModel;

public class SonhoViewModel : BaseViewModel, IEntidade<Guid>
{
    public Guid Id { get; set; }

    [DisplayName("Nome")]
    [Required(ErrorMessage = "Informe o nome da meta.")]
    [StringLength(200)]
    public string Nome { get; set; }

    [DisplayName("Descrição")]
    [StringLength(500)]
    public string Descricao { get; set; }

    [DisplayName("Valor alvo")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor alvo deve ser maior que zero.")]
    public decimal ValorAlvo { get; set; }

    [DisplayName("Valor aportado")]
    public decimal ValorAportado { get; set; }

    [DisplayName("Prazo")]
    [DataType(DataType.Date)]
    public DateTime? Prazo { get; set; }

    [DisplayName("Cadastro")]
    public DateTime DataCriacao { get; set; }

    [DisplayName("Alteração")]
    public DateTime? DataAlteracao { get; set; }

    public Guid ProprietarioId { get; set; }

    public bool Deletado { get; set; }

    [ScaffoldColumn(false)]
    public decimal PercentualConcluido =>
        ValorAlvo <= 0 ? 0 : Math.Round(Math.Min(100m, ValorAportado / ValorAlvo * 100m), 1);

    [ScaffoldColumn(false)]
    public decimal ValorRestante => Math.Max(0m, ValorAlvo - ValorAportado);

    [ScaffoldColumn(false)]
    public bool Concluido => ValorAlvo > 0 && ValorAportado >= ValorAlvo;
}
