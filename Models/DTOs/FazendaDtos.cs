namespace AgroSpace.API.Models.DTOs
{
    public class FazendaCreateDto
    {
        public string Nome { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double AreaHectares { get; set; }
        public int CulturaId { get; set; }
    }

    public class FazendaResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double AreaHectares { get; set; }
        public int CulturaId { get; set; }
        public string NomeCultura { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; }
        public bool Ativa { get; set; }
    }
}
