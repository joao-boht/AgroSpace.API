using System;

namespace AgroSpace.API.Models
{
   
    public class Fazenda
    {
        public int Id { get; set; }
        public int ProdutorId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double AreaHectares { get; set; }
        public int CulturaId { get; set; }
        public string NomeCultura { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        public bool Ativa { get; set; } = true;

        public Fazenda() { }

        public Fazenda(int produtorId, string nome, double latitude, double longitude,
                       double areaHectares, int culturaId)
        {
            ProdutorId = produtorId;
            Nome = nome;
            Latitude = latitude;
            Longitude = longitude;
            AreaHectares = areaHectares;
            CulturaId = culturaId;
            DataCadastro = DateTime.UtcNow;
            Ativa = true;
        }

        
        public bool CoordenadaValidaParaBrasil()
        {
            
            return Latitude >= -33 && Latitude <= 5
                && Longitude >= -74 && Longitude <= -34;
        }
    }
}
