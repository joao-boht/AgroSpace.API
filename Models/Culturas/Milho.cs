namespace AgroSpace.API.Models.Culturas
{
    
    public class Milho : Cultura
    {
        public Milho() : base("Milho", "Zea mays")
        {
            TemperaturaMinimaIdeal = 18.0;
            TemperaturaMaximaIdeal = 32.0;
            PrecipitacaoMinimaMmDiaria = 4.0;
        }

        public override string CalcularRiscoClimatico(double temperatura, double precipitacaoMmDia)
        {
           
            if (precipitacaoMmDia < 0.5 && temperatura > 30)
                return "CRITICO"; 

            if (temperatura < 10)
                return "ALTO"; 

            if (precipitacaoMmDia < 2 || temperatura > 35)
                return "MEDIO";

            if (!EstaEmCondicaoIdeal(temperatura, precipitacaoMmDia))
                return "MEDIO";

            return "BAIXO";
        }
    }
}
