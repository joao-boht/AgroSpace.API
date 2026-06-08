using System;

namespace AgroSpace.API.Models.Culturas
{
    
    public abstract class Cultura
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string NomeCientifico { get; set; } = string.Empty;

       
        public double TemperaturaMinimaIdeal { get; protected set; }
        public double TemperaturaMaximaIdeal { get; protected set; }
        public double PrecipitacaoMinimaMmDiaria { get; protected set; }

        protected Cultura() { }

        protected Cultura(string nome, string nomeCientifico)
        {
            Nome = nome;
            NomeCientifico = nomeCientifico;
        }

        
        /// <param name="temperatura">Temperatura média atual em °C</param>
        /// <param name="precipitacaoMmDia">Precipitação acumulada em mm/dia</param>
        /// <returns>Nível de risco: BAIXO, MEDIO, ALTO, CRITICO</returns>
        public abstract string CalcularRiscoClimatico(double temperatura, double precipitacaoMmDia);

        
        public virtual bool EstaEmCondicaoIdeal(double temperatura, double precipitacaoMmDia)
        {
            bool tempOk = temperatura >= TemperaturaMinimaIdeal && temperatura <= TemperaturaMaximaIdeal;
            bool aguaOk = precipitacaoMmDia >= PrecipitacaoMinimaMmDiaria;
            return tempOk && aguaOk;
        }
    }
}
