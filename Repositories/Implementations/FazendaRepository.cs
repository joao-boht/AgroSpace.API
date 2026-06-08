using AgroSpace.API.Data;
using AgroSpace.API.Exceptions;
using AgroSpace.API.Models;
using AgroSpace.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgroSpace.API.Repositories.Implementations
{
    public class FazendaRepository : IFazendaRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<FazendaRepository> _logger;

        public FazendaRepository(AppDbContext db, ILogger<FazendaRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IEnumerable<Fazenda>> ObterTodosAsync()
        {
            return await _db.Fazendas
                .Where(f => f.Ativa)
                .OrderBy(f => f.Id)
                .ToListAsync();
        }

        public async Task<Fazenda?> ObterPorIdAsync(int id)
        {
            return await _db.Fazendas
                .FirstOrDefaultAsync(f => f.Id == id && f.Ativa);
        }

        public async Task<IEnumerable<Fazenda>> ObterPorProdutorAsync(int produtorId)
        {
            return await _db.Fazendas
                .Where(f => f.ProdutorId == produtorId && f.Ativa)
                .OrderByDescending(f => f.DataCadastro)
                .ToListAsync();
        }

        public async Task<int> InserirAsync(Fazenda fazenda)
        {
            // Validacao de regra de negocio antes de inserir
            if (!fazenda.CoordenadaValidaParaBrasil())
            {
                throw new ValidacaoException(
                    $"Coordenadas ({fazenda.Latitude}, {fazenda.Longitude}) fora do territorio brasileiro");
            }

            fazenda.DataCadastro = DateTime.UtcNow;
            fazenda.Ativa = true;
            _db.Fazendas.Add(fazenda);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Fazenda '{Nome}' cadastrada com ID {Id}", fazenda.Nome, fazenda.Id);
            return fazenda.Id;
        }

        public async Task<bool> AtualizarAsync(Fazenda fazenda)
        {
            var existente = await _db.Fazendas.FindAsync(fazenda.Id);
            if (existente == null) return false;

            existente.Nome = fazenda.Nome;
            existente.Latitude = fazenda.Latitude;
            existente.Longitude = fazenda.Longitude;
            existente.AreaHectares = fazenda.AreaHectares;
            existente.CulturaId = fazenda.CulturaId;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var fazenda = await _db.Fazendas.FindAsync(id);
            if (fazenda == null) return false;

            fazenda.Ativa = false;
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
