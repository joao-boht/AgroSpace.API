using System;

namespace AgroSpace.API.Exceptions
{
    
    public abstract class AgroSpaceException : Exception
    {
        public int CodigoHttp { get; protected set; }

        protected AgroSpaceException(string mensagem, int codigoHttp = 500) : base(mensagem)
        {
            CodigoHttp = codigoHttp;
        }
    }

    public class RecursoNaoEncontradoException : AgroSpaceException
    {
        public RecursoNaoEncontradoException(string recurso, object id)
            : base($"{recurso} com id '{id}' nao encontrado", 404) { }
    }

    public class ValidacaoException : AgroSpaceException
    {
        public ValidacaoException(string mensagem) : base(mensagem, 400) { }
    }

    public class AutenticacaoException : AgroSpaceException
    {
        public AutenticacaoException(string mensagem) : base(mensagem, 401) { }
    }

    public class ConflitoException : AgroSpaceException
    {
        public ConflitoException(string mensagem) : base(mensagem, 409) { }
    }
}
