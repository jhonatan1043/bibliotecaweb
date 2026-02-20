namespace Application.DTOs
{
    public class LibroDto
    {
        public int LibroId { get; set; }
        public string Titulo { get; set; }
        public int Anio { get; set; }
        public string Genero { get; set; }
        public int NumeroPaginas { get; set; }
        public string AutorNombre { get; set; }
    }
}