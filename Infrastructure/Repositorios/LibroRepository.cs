using Application.Interfaces.Repositorios;
using Domain.Entidade;
using Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace Infrastructure.Repositorios
{
    public class LibroRepository : ILibroRepository
    {
        private readonly AppDbContext _context;

        public LibroRepository(AppDbContext context)
        {
            _context = context;
        }

        public void Agrega(Libro libro)
        {
            _context.Libros.Add(libro);
        }

        public int Conteo()
        {
            return _context.Libros.Count();
        }

        public List<Libro> ListarConAutor()
        {
            return _context.Libros
                    .Include(l => l.Autor)
                    .OrderBy(l => l.Titulo)
                    .ToList();
        }
    }
}
