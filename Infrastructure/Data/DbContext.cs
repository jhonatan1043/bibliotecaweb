using Domain.Entidade;
using System.Data.Entity;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=AppDbContext")
        {
        }

        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Autor>()
                .HasKey(a => a.AutorId);

            modelBuilder.Entity<Autor>()
                .Property(a => a.NombreCompleto)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Autor>()
                .Property(a => a.CiudadProcedencia)
                .IsRequired()
                .HasMaxLength(120);

            modelBuilder.Entity<Autor>()
                .Property(a => a.CorreoElectronico)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Libro>()
                .HasKey(l => l.LibroId);

            modelBuilder.Entity<Libro>()
                .Property(l => l.Titulo)
                .IsRequired()
                .HasMaxLength(250);

            modelBuilder.Entity<Libro>()
                .Property(l => l.Genero)
                .IsRequired()
                .HasMaxLength(80);

            modelBuilder.Entity<Libro>()
                .Property(l => l.Anio)
                .IsRequired();

            modelBuilder.Entity<Libro>()
                .Property(l => l.NumeroPaginas)
                .IsRequired();

            modelBuilder.Entity<Libro>()
                .HasRequired(l => l.Autor)
                .WithMany(a => a.Libros)
                .HasForeignKey(l => l.AutorId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }

    }
}
