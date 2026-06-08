using System.Threading.Tasks;
using AgroSpace.API.Models;

namespace AgroSpace.API.Services
{
   
    public interface IServicoNotificacao
    {
        Task EnviarAlertaAsync(int produtorId, AlertaClimatico alerta);
    }
}
