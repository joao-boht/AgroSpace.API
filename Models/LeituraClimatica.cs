using System;

namespace AgroSpace.API.Models
{
    
    public class LeituraClimatica
    {
        public int Id { get; set; }
        public int FazendaId { get; set; }

       
        public DateTime DataHoraUtc { get; set; }

        
        public double TemperaturaC { get; set; }
        public double UmidadePercentual { get; set; }
        public double PrecipitacaoMm { get; set; }
        public double IrradiacaoSolarKwhM2 { get; set; }

        
        public string FonteDados { get; set; } = "NASA_POWER";

        public LeituraClimatica()
        {
            DataHoraUtc = DateTime.UtcNow;
        }

        public LeituraClimatica(int fazendaId, double temperaturaC, double umidadePercentual,
                                double precipitacaoMm, double irradiacaoSolarKwhM2)
        {
            FazendaId = fazendaId;
            DataHoraUtc = DateTime.UtcNow;
            TemperaturaC = temperaturaC;
            UmidadePercentual = umidadePercentual;
            PrecipitacaoMm = precipitacaoMm;
            IrradiacaoSolarKwhM2 = irradiacaoSolarKwhM2;
        }

        
        public DateTime ObterDataHoraBrasilia()
        {
            try
            {
                TimeZoneInfo fusoBrasilia = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
                return TimeZoneInfo.ConvertTimeFromUtc(DataHoraUtc, fusoBrasilia);
            }
            catch (TimeZoneNotFoundException)
            {
                
                return DataHoraUtc.AddHours(-3);
            }
        }

        
        public bool EstaDentroDaJanela(DateTime inicioUtc, DateTime fimUtc)
        {
            return DataHoraUtc >= inicioUtc && DataHoraUtc <= fimUtc;
        }

        
        public double IdadeEmHoras()
        {
            TimeSpan diferenca = DateTime.UtcNow - DataHoraUtc;
            return Math.Round(diferenca.TotalHours, 2);
        }
    }
}
