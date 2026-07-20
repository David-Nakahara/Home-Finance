using HomeFinance.Application.Interfaces;
using HomeFinance.domain;
using Microsoft.EntityFrameworkCore;

namespace HomeFinance.Infrastructure.Repositories
{
    public class TransacaoRepository : ITransacaoRepository
    {
        private readonly HomeFinanceDbContext _context;

        public TransacaoRepository(HomeFinanceDbContext context)
        {
            _context = context;
        }

        public async Task<Transacao> AdicionarAsync(Transacao transacao)
        {
            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();
            return transacao;
        }

        public async Task<List<Transacao>> ListarTodasAsync()
        {
            return await _context.Transacoes.ToListAsync();
        }


    }
}