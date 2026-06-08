using System.Collections.Generic;
using System.Threading.Tasks;
using AgroSpace.API.Models;

namespace AgroSpace.API.Repositories.Interfaces
{
    public interface IFazendaRepository : IRepository<Fazenda>
    {
        Task<IEnumerable<Fazenda>> ObterPorProdutorAsync(int produtorId);
    }
}
