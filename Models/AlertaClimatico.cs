using System;

namespace AgroSpace.API.Models
{
    
    public enum SeveridadeAlerta
    {
        BAIXO = 1,
        MEDIO = 2,
        ALTO = 3,
        CRITICO = 4
    }

    
    public enum TipoAlerta
    {
        SECA,
        GEADA,
        CALOR_EXTREMO,
        EXCESSO_CHUVA,
        VENTO_FORTE
    }

    
    public class AlertaClimatico
    {
        public int Id { get; set; }
        public int FazendaId { get; set; }
        public DateTime DataHoraUtc { get; set; }
        public TipoAlerta Tipo { get; set; }
        public SeveridadeAlerta Severidade { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public string Recomendacao { get; set; } = string.Empty;
        public bool Lido { get; set; }
        public DateTime? DataLeituraUtc { get; set; }

        public AlertaClimatico()
        {
            DataHoraUtc = DateTime.UtcNow;
            Lido = false;
        }

        public AlertaClimatico(int fazendaId, TipoAlerta tipo, SeveridadeAlerta severidade,
                                string mensagem, string recomendacao)
        {
            FazendaId = fazendaId;
            DataHoraUtc = DateTime.UtcNow;
            Tipo = tipo;
            Severidade = severidade;
            Mensagem = mensagem;
            Recomendacao = recomendacao;
            Lido = false;
        }

        
        public void MarcarComoLido()
        {
            Lido = true;
            DataLeituraUtc = DateTime.UtcNow;
        }
    }
}
