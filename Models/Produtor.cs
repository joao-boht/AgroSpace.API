using System;

namespace AgroSpace.API.Models
{
    
    public class Produtor
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        
        public string SenhaHash { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; }
        public DateTime? UltimoLogin { get; set; }
        public bool Ativo { get; set; } = true;

        public Produtor() { }

        public Produtor(string nome, string email, string senhaHash)
        {
            Nome = nome;
            Email = email;
            SenhaHash = senhaHash;
            DataCadastro = DateTime.UtcNow;
            Ativo = true;
        }
    }
}
