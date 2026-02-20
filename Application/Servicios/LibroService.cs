using Application.DTOs;
using Application.Interfaces.Repositorios;
using Application.Interfaces.Servicios;
using Application.Interfaces.Unit_of_Work;
using Domain.Entidade;
using Domain.Excepciones;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.Servicios
{
    public class LibroService : ILibroService
    {
        private readonly ILibroRepository _libroRepository;
        private readonly IAutorRepository _autorRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly int _maxLibrosPermitidos;

        public LibroService(
            ILibroRepository libroRepository,
            IAutorRepository autorRepository,
            IUnitOfWork unitOfWork,
            int maxLibrosPermitidos)
        {
            _libroRepository = libroRepository;
            _autorRepository = autorRepository;
            _unitOfWork = unitOfWork;
            _maxLibrosPermitidos = maxLibrosPermitidos;
        }

        public int Crear(LibroCreateDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Titulo))
                throw new ArgumentException("Titulo es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.Genero))
                throw new ArgumentException("Genero es obligatorio.");

            if (dto.Anio <= 0)
                throw new ArgumentException("Anio es obligatorio.");

            if (dto.NumeroPaginas <= 0)
                throw new ArgumentException("NumeroPaginas debe ser mayor a 0.");

            if (dto.AutorId <= 0)
                throw new ArgumentException("AutorId es obligatorio.");

            if (!_autorRepository.Existe(dto.AutorId))
                throw new AutorNoRegistradoException();

            var total = _libroRepository.Conteo();

            if (total >= _maxLibrosPermitidos)
                throw new MaximoLibrosException();

            var libro = new Libro
            {
                Titulo = dto.Titulo.Trim(),
                Anio = dto.Anio,
                Genero = dto.Genero.Trim(),
                NumeroPaginas = dto.NumeroPaginas,
                AutorId = dto.AutorId
            };

            _libroRepository.Agrega(libro);
            _unitOfWork.Guardar();

            return libro.LibroId;
        }

        public List<LibroDto> Listar()
        {
            return _libroRepository.ListarConAutor()
                     .Select(l => new LibroDto
                     {
                         LibroId = l.LibroId,
                         Titulo = l.Titulo,
                         Anio = l.Anio,
                         Genero = l.Genero,
                         NumeroPaginas = l.NumeroPaginas,
                         AutorNombre = l.Autor != null ? l.Autor.NombreCompleto : ""
                     })
                     .ToList();
        }
    }
}
