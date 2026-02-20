using System;

namespace Domain.Excepciones
{
    public class AutorNoRegistradoException : Exception
    {
        public AutorNoRegistradoException()
            : base("El autor no está registrado")
        {
        }
    }
}
