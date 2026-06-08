namespace AgroSpace.API.Models.Culturas
{
    
    public class Cafe : Cultura
    {
        public Cafe() : base("Cafe", "Coffea arabica")
        {
            TemperaturaMinimaIdeal = 18.0;
            TemperaturaMaximaIdeal = 24.0;
            PrecipitacaoMinimaMmDiaria = 4.5;
        }

        public override string CalcularRiscoClimatico(double temperatura, double precipitacaoMmDia)
        {
            
            if (temperatura < 4)
                return "CRITICO"; 

            
            if (temperatura > 30)
                return "ALTO";

           
            if (precipitacaoMmDia < 1)
                return "ALTO";

            if (!EstaEmCondicaoIdeal(temperatura, precipitacaoMmDia))
                return "MEDIO";

            return "BAIXO";
        }
    }
}
