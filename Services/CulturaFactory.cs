using System;
using AgroSpace.API.Models.Culturas;
using AgroSpace.API.Exceptions;

namespace AgroSpace.API.Services
{
    
    public static class CulturaFactory
    {
        
        public const int ID_SOJA = 1;
        public const int ID_MILHO = 2;
        public const int ID_CAFE = 3;

        
        public static Cultura Criar(int culturaId)
        {
            
            Cultura cultura = culturaId switch
            {
                ID_SOJA  => new Soja(),
                ID_MILHO => new Milho(),
                ID_CAFE  => new Cafe(),
                _ => throw new ValidacaoException(
                    $"Cultura com ID {culturaId} nao reconhecida. Valores validos: 1=Soja, 2=Milho, 3=Cafe")
            };

            cultura.Id = culturaId;
            return cultura;
        }

        
        public static string ObterNome(int culturaId)
        {
            return culturaId switch
            {
                ID_SOJA  => "Soja",
                ID_MILHO => "Milho",
                ID_CAFE  => "Cafe",
                _ => "Desconhecida"
            };
        }
    }
}
