using System.ComponentModel.DataAnnotations;

namespace HomeFinance.Application.DTOs
{
    public class CriarPessoaDto
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; } = string.Empty;

        [Range(0, 150, ErrorMessage = "Idade inválida.")]
        public int Idade { get; set; }
    }
}