using Microsoft.AspNetCore.Mvc;
using HomeFinance.Application.Services;
using HomeFinance.Application.DTOs;

namespace HomeFinance.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TotaisController : ControllerBase
    {
        private readonly TransacaoService _transacaoService;

        public TotaisController(TransacaoService transacaoService)
        {
            _transacaoService = transacaoService;
        }

        // Retorna os totais financeiros de cada pessoa.
        [HttpGet]
        public async Task<ActionResult<List<TotaisPessoaDto>>> Listar()
        {
            var totais = await _transacaoService.ObterTotaisAsync();
            return Ok(totais);
        }
    }
}