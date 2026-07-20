using Microsoft.AspNetCore.Mvc;
using HomeFinance.Application.Services;
using HomeFinance.Application.DTOs;

namespace HomeFinance.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : ControllerBase
    {
        private readonly PessoaService _pessoaService;

        public PessoasController(PessoaService pessoaService)
        {
            _pessoaService = pessoaService;
        }

        [HttpPost]
        public async Task<ActionResult<PessoaResponseDto>> Criar(CriarPessoaDto dto)
        {
            var pessoa = await _pessoaService.CriarAsync(dto);
            return CreatedAtAction(nameof(ObterPorId), new { id = pessoa.Id }, pessoa);
        }

        [HttpGet]
        public async Task<ActionResult<List<PessoaResponseDto>>> Listar()
        {
            var pessoas = await _pessoaService.ListarTodasAsync();
            return Ok(pessoas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PessoaResponseDto>> ObterPorId(int id)
        {
            var pessoa = await _pessoaService.ObterPorIdAsync(id);

            if (pessoa == null)
                return NotFound(new { mensagem = "Pessoa não encontrada." });

            return Ok(pessoa);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Remover(int id)
        {
            var removeu = await _pessoaService.RemoverAsync(id);

            if (!removeu)
                return NotFound(new { mensagem = "Pessoa não encontrada." });

            return NoContent();
        }
    }
}