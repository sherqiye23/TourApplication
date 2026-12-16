using Domain.Models;

namespace Service.Services.IServices
{
    public interface IRegisterService
    {
        void Create(RegisterModel user);
        void Update(int userId, RegisterModel user);
        void Delete(int userId);
        RegisterModel GetById(int userId);
        List<RegisterModel> GetAll();
        RegisterModel Login(string email, string password);
    }
}
