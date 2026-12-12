using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class TourRepository : BaseRepository<TourModel>, ITourRepository
    {
        public TourRepository() : base(new AppDbContext()) { }
    }
}
