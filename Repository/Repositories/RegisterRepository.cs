using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class RegisterRepository : BaseRepository<RegisterModel>, IRegisterRepository
    {
        public RegisterRepository(AppDbContext context) : base(context) { }

    }
}
