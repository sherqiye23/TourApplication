using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IRegisterRepository RegisterRepository { get; }
        public ITourRepository TourRepository { get; }
        public IBookingRepository BookingRepository { get; }
        
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            RegisterRepository = new RegisterRepository(_context);
            TourRepository = new TourRepository(_context);
            BookingRepository = new BookingRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public void SaveChanges()
        {
            try
            {
                _context.SaveChanges();
            }
            catch
            {
                _context.ChangeTracker.Clear();
                throw;
            }
        }
    }
}
