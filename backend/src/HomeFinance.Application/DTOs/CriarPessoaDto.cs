using System.ComponentModel.DataAnnotations;

namespace HomeFinance.Application.DTOs
{
    public class CriarPessoaDto
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "O nome deve conter apenas letras.")]
        public string Nome { get; set; } = string.Empty;

        [Range(0, 120, ErrorMessage = "Idade inválida.")]
        public int Idade { get; set; }
    }
}