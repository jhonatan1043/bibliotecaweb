using Application.Interfaces.Servicios;
using bibliotecaWeb.Models;
using System.Web.Mvc;

namespace bibliotecaWeb.Controllers
{
    public class LibrosController : Controller
    {
        private readonly ILibroService _libroService;
        private readonly IAutorService _autorService;

        public LibrosController(ILibroService libroService, IAutorService autorService)
        {
            _libroService = libroService;
            _autorService = autorService;
        }

        public ActionResult Index()
        {
            var libros = _libroService.Listar();
            return View(libros);
        }

        private void CargarAutores(object seleccionado = null)
        {
            var autores = _autorService.Listar();
            ViewBag.Autores = new SelectList(autores, "AutorId", "NombreCompleto", seleccionado);
        }

        [HttpGet]
        public ActionResult Crear()
        {
            CargarAutores();
            return View(new LibroCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(LibroCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                CargarAutores(model.AutorId);
                return View(model);
            }

            try
            {
                var dto = new Application.DTOs.LibroCreateDto
                {
                    Titulo = model.Titulo,
                    Anio = model.Anio,
                    Genero = model.Genero,
                    NumeroPaginas = model.NumeroPaginas,
                    AutorId = model.AutorId
                };

                var id = _libroService.Crear(dto);

                TempData["Ok"] = $"Libro creado con Id: {id}";
                return RedirectToAction("Crear");
            }
            catch (Domain.Excepciones.AutorNoRegistradoException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (Domain.Excepciones.MaximoLibrosException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (System.Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al crear el libro.");
            }

            CargarAutores(model.AutorId);
            return View(model);
        }
    }
}
