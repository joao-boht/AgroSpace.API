using System;
using AgroSpace.API.Models.Base;

namespace AgroSpace.API.Models.Equipamentos
{
    
    public class EstacaoTerrestre : EquipamentoEspacial
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Pais { get; set; } = "Brasil";
        public double DiametroAntenaMetros { get; set; }

        public EstacaoTerrestre() : base() { }

        public EstacaoTerrestre(string nome, string fabricante, DateTime dataLancamento,
                                double latitude, double longitude, double diametroAntenaMetros)
            : base(nome, fabricante, dataLancamento)
        {
            Latitude = latitude;
            Longitude = longitude;
            DiametroAntenaMetros = diametroAntenaMetros;
        }

        public override string GerarTelemetria()
        {
            return $"[TELEMETRIA] Estacao {Nome} ({Latitude:F4}, {Longitude:F4}) - " +
                   $"Antena {DiametroAntenaMetros}m - {Pais}";
        }
    }
}
