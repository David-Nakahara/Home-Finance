using Microsoft.AspNetCore.Mvc;
using HomeFinance.Application.Services;
using HomeFinance.Application.DTOs;

namespace HomeFinance.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly TransacaoService _transacaoService;

        public TransacoesController(TransacaoService transacaoService)
        {
            _transacaoService = transacaoService;
        }

        [HttpPost]
        public async Task<IActionResult> Criar(CriarTransacaoDto dto)
        {
            var (sucesso, erro, transacao) = await _transacaoService.CriarAsync(dto);

            if (!sucesso)
                return BadRequest(new { mensagem = erro });

            return CreatedAtAction(nameof(ObterPorId), new { id = transacao!.Id }, transacao);
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var transacoes = await _transacaoService.ListarTodasAsync();
            return Ok(transacoes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var transacoes = await _transacaoService.ListarTodasAsync();
            var transacao = transacoes.FirstOrDefault(t => t.Id == id);

            if (transacao == null)
                return NotFound(new { mensagem = "Transação não encontrada." });

            return Ok(transacao);
        }
    }
}