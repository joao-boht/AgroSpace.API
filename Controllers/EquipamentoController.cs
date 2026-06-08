using System;
using System.Collections.Generic;
using AgroSpace.API.Models.Base;
using AgroSpace.API.Models.Equipamentos;
using Microsoft.AspNetCore.Mvc;

namespace AgroSpace.API.Controllers
{
  
    [ApiController]
    [Route("api/equipamentos")]
    public class EquipamentoController : ControllerBase
    {
       
        private static readonly List<EquipamentoEspacial> _equipamentos = new()
        {
            new Satelite("CBERS-4A", "INPE/CAST", new DateTime(2019, 12, 20),
                628, "LEO", "Camera MUX, Camera WPM"),
            new Satelite("Amazonia-1", "INPE", new DateTime(2021, 2, 28),
                752, "LEO", "Camera WFI"),
            new EstacaoTerrestre("Cuiaba", "INPE", new DateTime(1973, 1, 1),
                -15.555, -56.07, 12.0),
            new EstacaoTerrestre("Cachoeira Paulista", "INPE", new DateTime(1975, 6, 15),
                -22.687, -45.005, 10.0)
        };

        [HttpGet]
        public IActionResult ListarTodos()
        {
            
            var resultado = new List<object>();
            foreach (var eq in _equipamentos)
            {
                resultado.Add(new
                {
                    tipo = eq.GetType().Name,
                    eq.Nome,
                    eq.Fabricante,
                    eq.DataLancamento,
                    idadeAnos = eq.CalcularIdadeEmAnos(),
                    statusOperacional = eq.ObterStatusOperacional(),
                    telemetria = eq.GerarTelemetria()
                });
            }
            return Ok(resultado);
        }
    }
}
