using AgroSpace.API.Data;
using AgroSpace.API.Exceptions;
using AgroSpace.API.Models;
using AgroSpace.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgroSpace.API.Repositories.Implementations
{
    
    public class ProdutorRepository : IProdutorRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ProdutorRepository> _logger;

        public ProdutorRepository(AppDbContext db, ILogger<ProdutorRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IEnumerable<Produtor>> ObterTodosAsync()
        {
            return await _db.Produtores
                .Where(p => p.Ativo)
                .OrderBy(p => p.Id)
                .ToListAsync();
        }

        public async Task<Produtor?> ObterPorIdAsync(int id)
        {
            return await _db.Produtores
                .FirstOrDefaultAsync(p => p.Id == id && p.Ativo);
        }

        public async Task<Produtor?> ObterPorEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidacaoException("Email nao pode ser vazio");

            return await _db.Produtores
                .FirstOrDefaultAsync(p => p.Email.ToLower() == email.ToLower());
        }

        public async Task<bool> EmailExisteAsync(string email)
        {
            return await _db.Produtores
                .AnyAsync(p => p.Email.ToLower() == email.ToLower());
        }

        public async Task<int> InserirAsync(Produtor produtor)
        {
            try
            {
                if (await EmailExisteAsync(produtor.Email))
                {
                    throw new ConflitoException($"Email '{produtor.Email}' ja esta cadastrado");
                }

                produtor.DataCadastro = DateTime.UtcNow;
                produtor.Ativo = true;
                _db.Produtores.Add(produtor);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Produtor cadastrado com ID {Id}", produtor.Id);
                return produtor.Id;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Erro ao inserir produtor no banco");
                throw new ConflitoException($"Nao foi possivel cadastrar o email '{produtor.Email}'");
            }
        }

        public async Task<bool> AtualizarAsync(Produtor produtor)
        {
            var existente = await _db.Produtores.FindAsync(produtor.Id);
            if (existente == null) return false;

            existente.Nome = produtor.Nome;
            existente.Email = produtor.Email;
            existente.UltimoLogin = produtor.UltimoLogin;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var produtor = await _db.Produtores.FindAsync(id);
            if (produtor == null) return false;

            produtor.Ativo = false;
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
