using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgroSpace.API.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> ObterTodosAsync();
        Task<T?> ObterPorIdAsync(int id);
        Task<int> InserirAsync(T entidade);
        Task<bool> AtualizarAsync(T entidade);
        Task<bool> RemoverAsync(int id);
    }
}
