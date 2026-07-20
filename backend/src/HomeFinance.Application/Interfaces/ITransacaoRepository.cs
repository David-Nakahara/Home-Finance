using HomeFinance.domain;

namespace HomeFinance.Application.Interfaces
{
    
    public interface ITransacaoRepository
    {
        Task<Transacao> AdicionarAsync(Transacao transacao);
        Task<List<Transacao>> ListarTodasAsync();
    }
}