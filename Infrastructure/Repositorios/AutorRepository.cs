using Application.Interfaces.Repositorios;
using Domain.Entidade;
using Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Repositorios
{
    public class AutorRepository : IAutorRepository
    {
        private readonly AppDbContext _context;

        public AutorRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Agrega(Autor autor)
        {
            _context.Autores.Add(autor);
        }

        public bool Existe(int autorId)
        {
            return _context.Autores.Any(a => a.AutorId == autorId);
        }

        public List<Autor> Listar()
        {
            return _context.Autores
                     .OrderBy(a => a.NombreCompleto)
                     .ToList();
        }
    }
}
