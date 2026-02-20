using System;
using System.Web.Mvc;
using Application.DTOs;
using Application.Interfaces.Servicios;
using bibliotecaWeb.Models;

namespace bibliotecaWeb.Controllers
{
    public class AutoresController : Controller
    {
        private readonly IAutorService _autorService;

        public AutoresController(IAutorService autorService)
        {
            _autorService = autorService;
        }

        public ActionResult Index()
        {
            var autores = _autorService.Listar();
            return View(autores);
        }

        [HttpGet]
        public ActionResult Crear()
        {
            return View(new AutorCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Crear(AutorCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var dto = new AutorCreateDto
                {
                    NombreCompleto = model.NombreCompleto,
                    FechaNacimiento = model.FechaNacimiento,
                    CiudadProcedencia = model.CiudadProcedencia,
                    CorreoElectronico = model.CorreoElectronico
                };

                var id = _autorService.Crear(dto);

                TempData["Ok"] = $"Autor creado con Id: {id}";
                return RedirectToAction("Crear");
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error inesperado al crear el autor.");
                return View(model);
            }
        }
    }
}
