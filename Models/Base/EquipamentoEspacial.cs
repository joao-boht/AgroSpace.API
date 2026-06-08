using System;

namespace AgroSpace.API.Models.Base
{
   
    public abstract class EquipamentoEspacial
    {
       
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Fabricante { get; set; } = string.Empty;
        public DateTime DataLancamento { get; set; }
        public bool Operacional { get; set; }

        
        protected EquipamentoEspacial(string nome, string fabricante, DateTime dataLancamento)
        {
            Nome = nome;
            Fabricante = fabricante;
            DataLancamento = dataLancamento;
            Operacional = true;
        }

        
        protected EquipamentoEspacial() { }

       
        public abstract string GerarTelemetria();

        
        public virtual string ObterStatusOperacional()
        {
            int diasOperacao = (DateTime.UtcNow - DataLancamento).Days;
            string statusBase = Operacional ? "OPERACIONAL" : "INATIVO";
            return $"{Nome} [{statusBase}] - {diasOperacao} dias em operação";
        }

        
        public int CalcularIdadeEmAnos()
        {
            return (DateTime.UtcNow - DataLancamento).Days / 365;
        }
    }
}
