using Domain.Entidade;
using System.Collections.Generic;

namespace Application.Interfaces.Repositorios
{
    public interface IAutorRepository
    {
        bool Existe(int autorId);
        void Agrega(Autor autor);
        List<Autor> Listar();
    }
}
