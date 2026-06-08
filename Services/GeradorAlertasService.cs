using System;
using System.Threading.Tasks;
using AgroSpace.API.Models;
using AgroSpace.API.Models.Culturas;
using AgroSpace.API.Repositories.Interfaces;

namespace AgroSpace.API.Services
{
    
    public class GeradorAlertasService
    {
        private readonly IAlertaRepository _alertaRepo;
        private readonly IFazendaRepository _fazendaRepo;
        private readonly ILogger<GeradorAlertasService> _logger;

        public GeradorAlertasService(IAlertaRepository alertaRepo,
                                     IFazendaRepository fazendaRepo,
                                     ILogger<GeradorAlertasService> logger)
        {
            _alertaRepo = alertaRepo;
            _fazendaRepo = fazendaRepo;
            _logger = logger;
        }

        
        public async Task<AlertaClimatico?> AnalisarELarcarAlertaAsync(LeituraClimatica leitura)
        {
            var fazenda = await _fazendaRepo.ObterPorIdAsync(leitura.FazendaId);
            if (fazenda == null)
            {
                _logger.LogWarning("Fazenda {Id} nao encontrada para analise", leitura.FazendaId);
                return null;
            }

            
            Cultura cultura = CulturaFactory.Criar(fazenda.CulturaId);
            string nivelRisco = cultura.CalcularRiscoClimatico(
                leitura.TemperaturaC,
                leitura.PrecipitacaoMm
            );

            
            if (nivelRisco == "BAIXO")
                return null;

            // Determina tipo do alerta baseado nas condicoes (estrutura de controle if)
            TipoAlerta tipo = DeterminarTipoAlerta(leitura);
            SeveridadeAlerta severidade = Enum.Parse<SeveridadeAlerta>(nivelRisco);

            string mensagem = MontarMensagem(cultura.Nome, tipo, leitura);
            string recomendacao = MontarRecomendacao(cultura.Nome, tipo, severidade);

            var alerta = new AlertaClimatico(fazenda.Id, tipo, severidade, mensagem, recomendacao);
            await _alertaRepo.InserirAsync(alerta);

            _logger.LogInformation("Alerta {Severidade} gerado para fazenda {Id} - {Tipo}",
                severidade, fazenda.Id, tipo);

            return alerta;
        }

        
        private TipoAlerta DeterminarTipoAlerta(LeituraClimatica leitura)
        {
            if (leitura.TemperaturaC < 5)
                return TipoAlerta.GEADA;

            if (leitura.TemperaturaC > 35)
                return TipoAlerta.CALOR_EXTREMO;

            if (leitura.PrecipitacaoMm < 1)
                return TipoAlerta.SECA;

            if (leitura.PrecipitacaoMm > 50)
                return TipoAlerta.EXCESSO_CHUVA;

            
            return TipoAlerta.SECA;
        }

        private string MontarMensagem(string cultura, TipoAlerta tipo, LeituraClimatica leitura)
        {
            
            return tipo switch
            {
                TipoAlerta.GEADA =>
                    $"Risco de GEADA detectado para {cultura}. Temperatura: {leitura.TemperaturaC:F1}°C",
                TipoAlerta.CALOR_EXTREMO =>
                    $"CALOR EXTREMO detectado para {cultura}. Temperatura: {leitura.TemperaturaC:F1}°C",
                TipoAlerta.SECA =>
                    $"Risco de SECA para {cultura}. Precipitacao: {leitura.PrecipitacaoMm:F1}mm",
                TipoAlerta.EXCESSO_CHUVA =>
                    $"EXCESSO DE CHUVA para {cultura}. Precipitacao: {leitura.PrecipitacaoMm:F1}mm",
                _ => $"Alerta climatico para {cultura}"
            };
        }

        private string MontarRecomendacao(string cultura, TipoAlerta tipo, SeveridadeAlerta sev)
        {
            
            string prefixo = sev == SeveridadeAlerta.CRITICO ? "URGENTE: " : "";

            return tipo switch
            {
                TipoAlerta.GEADA =>
                    $"{prefixo}Considere irrigacao por aspersao na madrugada e cobrir mudas jovens.",
                TipoAlerta.CALOR_EXTREMO =>
                    $"{prefixo}Aumente irrigacao no inicio da manha e final da tarde.",
                TipoAlerta.SECA =>
                    $"{prefixo}Ative sistema de irrigacao. Acompanhe previsao dos proximos dias.",
                TipoAlerta.EXCESSO_CHUVA =>
                    $"{prefixo}Verifique drenagem e risco de fungos. Adie aplicacoes foliares.",
                _ => "Acompanhe a evolucao da lavoura nos proximos dias."
            };
        }
    }
}
