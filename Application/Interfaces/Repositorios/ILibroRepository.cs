using Domain.Entidade;
using System.Collections.Generic;

namespace Application.Interfaces.Repositorios
{
    public interface ILibroRepository
    {
        int Conteo();
        void Agrega(Libro libro);
        List<Libro> ListarConAutor();
    }
}
