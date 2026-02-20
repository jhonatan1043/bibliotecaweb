using System.ComponentModel.DataAnnotations;

namespace bibliotecaWeb.Models
{
    public class LibroCreateViewModel
    {
        [Required]
        [StringLength(250)]
        public string Titulo { get; set; }

        [Required]
        public int Anio { get; set; }

        [Required]
        [StringLength(80)]
        public string Genero { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int NumeroPaginas { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int AutorId { get; set; }
    }
}
