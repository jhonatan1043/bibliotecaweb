using System;
using System.Collections.Generic;

namespace Domain.Entidade
{
    public class Autor
    {
        public int AutorId { get; set; }

        public string NombreCompleto { get; set; }

        public DateTime FechaNacimiento { get; set; }

        public string CiudadProcedencia { get; set; }

        public string CorreoElectronico { get; set; }

        public virtual ICollection<Libro> Libros { get; set; }

        public Autor()
        {
            Libros = new HashSet<Libro>();
        }
    }
}
