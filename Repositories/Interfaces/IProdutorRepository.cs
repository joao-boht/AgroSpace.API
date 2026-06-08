using System.Threading.Tasks;
using AgroSpace.API.Models;

namespace AgroSpace.API.Repositories.Interfaces
{
    public interface IProdutorRepository : IRepository<Produtor>
    {
        Task<Produtor?> ObterPorEmailAsync(string email);
        Task<bool> EmailExisteAsync(string email);
    }
}
