using System.Collections.Generic;
using System.Threading.Tasks;
using AgroSpace.API.Models;

namespace AgroSpace.API.Repositories.Interfaces
{
    public interface IAlertaRepository : IRepository<AlertaClimatico>
    {
        Task<IEnumerable<AlertaClimatico>> ObterPorFazendaAsync(int fazendaId);
        Task<IEnumerable<AlertaClimatico>> ObterNaoLidosAsync(int fazendaId);
        Task<bool> MarcarComoLidoAsync(int alertaId);
    }
}
