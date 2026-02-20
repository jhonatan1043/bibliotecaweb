using System;
using System.ComponentModel.DataAnnotations;

namespace bibliotecaWeb.Models
{
    public class AutorCreateViewModel
    {
        [Required]
        [StringLength(200)]
        public string NombreCompleto { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        [StringLength(120)]
        public string CiudadProcedencia { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string CorreoElectronico { get; set; }
    }
}
