using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BookingRepository : BaseRepository<BookingModel>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context) { }
    }
}
