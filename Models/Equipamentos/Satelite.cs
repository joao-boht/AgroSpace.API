using System;
using AgroSpace.API.Models.Base;

namespace AgroSpace.API.Models.Equipamentos
{
    
    public class Satelite : EquipamentoEspacial
    {
        
        public double AltitudeKm { get; set; }
        public string TipoOrbita { get; set; } = "LEO"; 
        public string Sensores { get; set; } = string.Empty;

       
        private int _passagensRealizadas;

        public static readonly double VelocidadeOrbitalMediaKmS = 7.8;

        public Satelite() : base() { }

        public Satelite(string nome, string fabricante, DateTime dataLancamento,
                        double altitudeKm, string tipoOrbita, string sensores)
            : base(nome, fabricante, dataLancamento)
        {
            AltitudeKm = altitudeKm;
            TipoOrbita = tipoOrbita;
            Sensores = sensores;
            _passagensRealizadas = 0;
        }

        
        public override string GerarTelemetria()
        {
            
            string detalhe = TipoOrbita switch
            {
                "LEO" => $"orbita baixa - revisita a cada {CalcularRevisitaEmHoras():F1}h",
                "MEO" => "orbita media - cobertura regional",
                "GEO" => "orbita geoestacionaria - cobertura continua",
                _ => "orbita desconhecida"
            };

            return $"[TELEMETRIA] {Nome} @ {AltitudeKm}km ({detalhe}) - Sensores: {Sensores}";
        }

        
        public override string ObterStatusOperacional()
        {
            string statusBase = base.ObterStatusOperacional();
            return $"{statusBase} | Passagens: {_passagensRealizadas}";
        }

        
        private double CalcularRevisitaEmHoras()
        {
            
            return Math.Round(1.5 + (AltitudeKm / 1000.0), 2);
        }

        
        public void RegistrarPassagem()
        {
            _passagensRealizadas++;
        }

        public int ObterPassagensRealizadas() => _passagensRealizadas;
    }
}
