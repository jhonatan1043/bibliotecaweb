using System;

namespace Domain.Excepciones
{
    public class MaximoLibrosException : Exception
    {
        public MaximoLibrosException()
            : base("No es posible registrar el libro, se alcanzó el máximo permitido.")
        {
        }
    }
}
