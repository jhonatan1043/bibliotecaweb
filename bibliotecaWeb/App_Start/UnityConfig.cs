using Application.Interfaces.Repositorios;
using Application.Interfaces.Servicios;
using Application.Interfaces.Unit_of_Work;
using Application.Servicios;
using Infrastructure;
using Infrastructure.Data;
using Infrastructure.Repositorios;
using System.Configuration;
using System.Web.Mvc;
using Unity;
using Unity.AspNet.Mvc;
using Unity.Injection;


namespace bibliotecaWeb
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
            var container = new UnityContainer();

            // DbContext por request (MVC)
            container.RegisterType<AppDbContext>(new PerRequestLifetimeManager());

            // Repositorios
            container.RegisterType<IAutorRepository, AutorRepository>();
            container.RegisterType<ILibroRepository, LibroRepository>();

            // Unit of Work
            container.RegisterType<IUnitOfWork, UnitOfWork>();

            // Servicios
            container.RegisterType<IAutorService, AutorService>();

            // Max libros desde web.config
            int maxLibros = int.Parse(ConfigurationManager.AppSettings["MaxLibrosPermitidos"]);

            // LibroService necesita el int en el constructor
            container.RegisterType<ILibroService, LibroService>(
                new InjectionConstructor(
                    typeof(ILibroRepository),
                    typeof(IAutorRepository),
                    typeof(IUnitOfWork),
                    maxLibros
                )
            );

            DependencyResolver.SetResolver(new Unity.AspNet.Mvc.UnityDependencyResolver(container));
        }
    }
}
