
using Application.DTOs;
using System.Collections.Generic;

namespace Application.Interfaces.Servicios
{
    public interface ILibroService
    {
        int Crear(LibroCreateDto dto);
        List<LibroDto> Listar();
    }
}
