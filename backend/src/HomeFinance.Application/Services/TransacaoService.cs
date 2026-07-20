using HomeFinance.Application.DTOs;
using HomeFinance.Application.Interfaces;
using HomeFinance.domain;

namespace HomeFinance.Application.Services
{
    public class TransacaoService
    {
        private readonly ITransacaoRepository _transacaoRepository;
        private readonly IPessoaRepository _pessoaRepository;

        public TransacaoService(ITransacaoRepository transacaoRepository, IPessoaRepository pessoaRepository)
        {
            _transacaoRepository = transacaoRepository;
            _pessoaRepository = pessoaRepository;
        }

        public async Task<(bool Sucesso, string? Erro, TransacaoResponseDto? Transacao)> CriarAsync(CriarTransacaoDto dto)
        {
            var pessoa = await _pessoaRepository.ObterPorIdAsync(dto.PessoaId);

            if (pessoa == null)
                return (false, "Pessoa não encontrada.", null);

            // menor de 18 anos só pode registrar despesas
            bool ehMenorDeIdade = pessoa.Idade < 18;
            if (ehMenorDeIdade && dto.Tipo == TipoTransacao.Receita)
                return (false, "Pessoas menores de idade só podem registrar despesas.", null);

            var transacao = new Transacao
            {
                Descricao = dto.Descricao,
                Valor = dto.Valor,
                Tipo = dto.Tipo,
                PessoaId = dto.PessoaId
            };

            var transacaoCriada = await _transacaoRepository.AdicionarAsync(transacao);

            var responseDto = new TransacaoResponseDto
            {
                Id = transacaoCriada.Id,
                Descricao = transacaoCriada.Descricao,
                Valor = transacaoCriada.Valor,
                Tipo = transacaoCriada.Tipo,
                PessoaId = transacaoCriada.PessoaId
            };

            return (true, null, responseDto);
        }

        public async Task<List<TransacaoResponseDto>> ListarTodasAsync()
        {
            var transacoes = await _transacaoRepository.ListarTodasAsync();

            return transacoes.Select(t => new TransacaoResponseDto
            {
                Id = t.Id,
                Descricao = t.Descricao,
                Valor = t.Valor,
                Tipo = t.Tipo,
                PessoaId = t.PessoaId
            }).ToList();
        }

        public async Task<List<TotaisPessoaDto>> ObterTotaisAsync()
        {
            var pessoas = await _pessoaRepository.ListarTodasAsync();
            var transacoes = await _transacaoRepository.ListarTodasAsync();

            var resultado = new List<TotaisPessoaDto>();

            foreach (var pessoa in pessoas)
            {
                var transacoesDaPessoa = transacoes.Where(t => t.PessoaId == pessoa.Id);

                decimal totalReceitas = transacoesDaPessoa
                    .Where(t => t.Tipo == TipoTransacao.Receita)
                    .Sum(t => t.Valor);

                decimal totalDespesas = transacoesDaPessoa
                    .Where(t => t.Tipo == TipoTransacao.Despesa)
                    .Sum(t => t.Valor);

                resultado.Add(new TotaisPessoaDto
                {
                    PessoaId = pessoa.Id,
                    Nome = pessoa.Nome,
                    TotalReceitas = totalReceitas,
                    TotalDespesas = totalDespesas,
                    Saldo = totalReceitas - totalDespesas
                });
            }

            var totalGeral = new TotaisPessoaDto
            {
                PessoaId = null,
                Nome = null,
                TotalReceitas = resultado.Sum(r => r.TotalReceitas),
                TotalDespesas = resultado.Sum(r => r.TotalDespesas),
                Saldo = resultado.Sum(r => r.Saldo)
            };
            resultado.Add(totalGeral);

            return resultado;
        }
    }
}