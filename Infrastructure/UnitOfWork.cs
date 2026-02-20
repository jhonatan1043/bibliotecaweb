using Application.Interfaces.Unit_of_Work;
using Infrastructure.Data;

namespace Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public void Guardar()
        {
            _context.SaveChanges();
        }
    }
}
