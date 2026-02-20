
using Application.DTOs;
using System.Collections.Generic;

namespace Application.Interfaces.Servicios
{
    public interface IAutorService
    {
        int Crear(AutorCreateDto dto);
        List<AutorDto> Listar();
    }
}
