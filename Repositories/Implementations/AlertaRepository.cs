using AgroSpace.API.Data;
using AgroSpace.API.Models;
using AgroSpace.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgroSpace.API.Repositories.Implementations
{
    
    public class AlertaRepository : IAlertaRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<AlertaRepository> _logger;

        public AlertaRepository(AppDbContext db, ILogger<AlertaRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IEnumerable<AlertaClimatico>> ObterTodosAsync()
        {
            return await _db.Alertas
                .OrderByDescending(a => a.DataHoraUtc)
                .ToListAsync();
        }

        public async Task<AlertaClimatico?> ObterPorIdAsync(int id)
        {
            return await _db.Alertas.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<AlertaClimatico>> ObterPorFazendaAsync(int fazendaId)
        {
            return await _db.Alertas
                .Where(a => a.FazendaId == fazendaId)
                .OrderByDescending(a => a.DataHoraUtc)
                .ToListAsync();
        }

        public async Task<IEnumerable<AlertaClimatico>> ObterNaoLidosAsync(int fazendaId)
        {
            return await _db.Alertas
                .Where(a => a.FazendaId == fazendaId && !a.Lido)
                .OrderByDescending(a => a.DataHoraUtc)
                .ToListAsync();
        }

        public async Task<int> InserirAsync(AlertaClimatico alerta)
        {
            if (alerta.DataHoraUtc == default)
                alerta.DataHoraUtc = DateTime.UtcNow;

            _db.Alertas.Add(alerta);
            await _db.SaveChangesAsync();

            _logger.LogInformation("Alerta {Tipo} criado para fazenda {Id}",
                alerta.Tipo, alerta.FazendaId);
            return alerta.Id;
        }

        public async Task<bool> AtualizarAsync(AlertaClimatico alerta)
        {
            var existente = await _db.Alertas.FindAsync(alerta.Id);
            if (existente == null) return false;

            existente.Lido = alerta.Lido;
            existente.DataLeituraUtc = alerta.DataLeituraUtc;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarcarComoLidoAsync(int alertaId)
        {
            var alerta = await _db.Alertas.FindAsync(alertaId);
            if (alerta == null || alerta.Lido) return false;

            alerta.MarcarComoLido();
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var alerta = await _db.Alertas.FindAsync(id);
            if (alerta == null) return false;

            _db.Alertas.Remove(alerta);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
