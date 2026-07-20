using HomeFinance.Application.DTOs;
using HomeFinance.Application.Interfaces;
using HomeFinance.domain;

namespace HomeFinance.Application.Services
{
    public class PessoaService
    {
        private readonly IPessoaRepository _pessoaRepository;

        public PessoaService(IPessoaRepository pessoaRepository)
        {
            _pessoaRepository = pessoaRepository;
        }

        public async Task<PessoaResponseDto> CriarAsync(CriarPessoaDto dto)
        {
            var pessoa = new Pessoa
            {
                Nome = dto.Nome,
                Idade = dto.Idade
            };

            var pessoaCriada = await _pessoaRepository.AdicionarAsync(pessoa);

            return new PessoaResponseDto
            {
                Id = pessoaCriada.Id,
                Nome = pessoaCriada.Nome,
                Idade = pessoaCriada.Idade
            };
        }

        public async Task<List<PessoaResponseDto>> ListarTodasAsync()
        {
            var pessoas = await _pessoaRepository.ListarTodasAsync();

            return pessoas.Select(p => new PessoaResponseDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Idade = p.Idade
            }).ToList();
        }

        // busca de pessoa recem-criada por id
        public async Task<PessoaResponseDto?> ObterPorIdAsync(int id)
        {
            var pessoa = await _pessoaRepository.ObterPorIdAsync(id);

            if (pessoa == null)
                return null;

            return new PessoaResponseDto
            {
                Id = pessoa.Id,
                Nome = pessoa.Nome,
                Idade = pessoa.Idade
            };
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var pessoa = await _pessoaRepository.ObterPorIdAsync(id);

            if (pessoa == null)
                return false;

            await _pessoaRepository.RemoverAsync(pessoa);

            return true;
        }
    }
}