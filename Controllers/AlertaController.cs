using System.Threading.Tasks;
using AgroSpace.API.Exceptions;
using AgroSpace.API.Models;
using AgroSpace.API.Repositories.Interfaces;
using AgroSpace.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroSpace.API.Controllers
{
    
    [ApiController]
    [Route("api/alertas")]
    [Authorize]
    public class AlertaController : ControllerBase
    {
        private readonly IAlertaRepository _alertaRepo;
        private readonly IFazendaRepository _fazendaRepo;
        private readonly GeradorAlertasService _geradorAlertas;
        private readonly ILogger<AlertaController> _logger;

        public AlertaController(IAlertaRepository alertaRepo,
                                IFazendaRepository fazendaRepo,
                                GeradorAlertasService geradorAlertas,
                                ILogger<AlertaController> logger)
        {
            _alertaRepo = alertaRepo;
            _fazendaRepo = fazendaRepo;
            _geradorAlertas = geradorAlertas;
            _logger = logger;
        }

        [HttpGet("fazenda/{fazendaId:int}")]
        public async Task<IActionResult> ListarPorFazenda(int fazendaId)
        {
            var alertas = await _alertaRepo.ObterPorFazendaAsync(fazendaId);
            return Ok(alertas);
        }

        [HttpGet("fazenda/{fazendaId:int}/nao-lidos")]
        public async Task<IActionResult> ListarNaoLidos(int fazendaId)
        {
            var alertas = await _alertaRepo.ObterNaoLidosAsync(fazendaId);
            return Ok(alertas);
        }

        [HttpPost("{alertaId:int}/marcar-lido")]
        public async Task<IActionResult> MarcarComoLido(int alertaId)
        {
            bool sucesso = await _alertaRepo.MarcarComoLidoAsync(alertaId);
            if (!sucesso)
                throw new RecursoNaoEncontradoException("Alerta", alertaId);
            return NoContent();
        }

     
        [HttpPost("simular")]
        public async Task<IActionResult> SimularLeitura([FromBody] LeituraClimatica leitura)
        {
            if (leitura.FazendaId <= 0)
                throw new ValidacaoException("FazendaId obrigatorio");

            var fazenda = await _fazendaRepo.ObterPorIdAsync(leitura.FazendaId);
            if (fazenda == null)
                throw new RecursoNaoEncontradoException("Fazenda", leitura.FazendaId);

            var alerta = await _geradorAlertas.AnalisarELarcarAlertaAsync(leitura);

            if (alerta == null)
                return Ok(new { mensagem = "Sem risco detectado", risco = "BAIXO" });

            return Ok(alerta);
        }
    }
}
