using System.ComponentModel.DataAnnotations;
using HomeFinance.domain;

namespace HomeFinance.Application.DTOs
{
    public class CriarTransacaoDto
    {
        [Required(ErrorMessage = "A descrição é obrigatória.")]
        public string Descricao { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }

        public TipoTransacao Tipo { get; set; }

        public int PessoaId { get; set; }
    }
}