namespace AgroSpace.API.Models.Culturas
{
    
    public class Soja : Cultura
    {
        public Soja() : base("Soja", "Glycine max")
        {
            TemperaturaMinimaIdeal = 20.0;
            TemperaturaMaximaIdeal = 30.0;
            PrecipitacaoMinimaMmDiaria = 3.5;
        }

        public override string CalcularRiscoClimatico(double temperatura, double precipitacaoMmDia)
        {
            
            if (temperatura < 5)
                return "CRITICO"; 

           
            if (temperatura > 35 && precipitacaoMmDia < 1)
                return "ALTO";

           
            if (precipitacaoMmDia < 1.5)
                return "MEDIO";

            if (!EstaEmCondicaoIdeal(temperatura, precipitacaoMmDia))
                return "MEDIO";

            return "BAIXO";
        }
    }
}
