using Application.DTOs;
using Application.Interfaces.Repositorios;
using Application.Interfaces.Servicios;
using Application.Interfaces.Unit_of_Work;
using Domain.Entidade;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Application.Servicios
{
    public class AutorService : IAutorService
    {
        private readonly IAutorRepository _autorRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AutorService(IAutorRepository autorRepository, IUnitOfWork unitOfWork)
        {
            _autorRepository = autorRepository;
            _unitOfWork = unitOfWork;
        }

        public int Crear(AutorCreateDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.NombreCompleto))
                throw new ArgumentException("NombreCompleto es obligatorio.");

            if (dto.FechaNacimiento == default(DateTime))
                throw new ArgumentException("FechaNacimiento es obligatoria.");

            if (string.IsNullOrWhiteSpace(dto.CiudadProcedencia))
                throw new ArgumentException("CiudadProcedencia es obligatoria.");

            if (string.IsNullOrWhiteSpace(dto.CorreoElectronico))
                throw new ArgumentException("CorreoElectronico es obligatorio.");

            var autor = new Autor
            {
                NombreCompleto = dto.NombreCompleto.Trim(),
                FechaNacimiento = dto.FechaNacimiento,
                CiudadProcedencia = dto.CiudadProcedencia.Trim(),
                CorreoElectronico = dto.CorreoElectronico.Trim()
            };

            _autorRepository.Agrega(autor);
            _unitOfWork.Guardar();

            return autor.AutorId;
        }

        public List<AutorDto> Listar()
        {
            return _autorRepository.Listar()
                     .Select(a => new AutorDto
                     {
                         AutorId = a.AutorId,
                         NombreCompleto = a.NombreCompleto
                     })
                     .ToList();
        }
    }
}
