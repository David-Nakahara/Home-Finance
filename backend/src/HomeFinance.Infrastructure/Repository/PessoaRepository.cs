using HomeFinance.Application.Interfaces;
using HomeFinance.domain;
using Microsoft.EntityFrameworkCore;

namespace HomeFinance.Infrastructure.Repositories
{
    public class PessoaRepository : IPessoaRepository
    {
        private readonly HomeFinanceDbContext _context;

        public PessoaRepository(HomeFinanceDbContext context)
        {
            _context = context;
        }

        public async Task<Pessoa> AdicionarAsync(Pessoa pessoa)
        {
            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();
            return pessoa;
        }

        public async Task<List<Pessoa>> ListarTodasAsync()
        {
            return await _context.Pessoas.ToListAsync();
        }

        public async Task<Pessoa?> ObterPorIdAsync(int id)
        {
            return await _context.Pessoas.FindAsync(id);
        }

        public async Task RemoverAsync(Pessoa pessoa)
        {
            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync();
        }
    }
}