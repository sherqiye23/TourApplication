using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants.Error;
using Service.Services.IServices;
using System.Text.RegularExpressions;

namespace Service.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegisterService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void Create(RegisterModel user)
        {
            if (user is null) throw new Exception(RegisterErrorMessages.UserNotFound);
            if (string.IsNullOrWhiteSpace(user.FullName)) throw new Exception(RegisterErrorMessages.FullNameRequired);

            user.FullName = user.FullName.Trim();
            if (!Regex.IsMatch(user.FullName, @"^\p{L}+(?:['-]\p{L}+)*(?: +\p{L}+(?:['-]\p{L}+)*)+$")) throw new Exception(RegisterErrorMessages.InvalidFullName);

            if (string.IsNullOrWhiteSpace(user.Email)) throw new Exception(RegisterErrorMessages.EmailRequired);

            user.Email = user.Email.Trim().ToLowerInvariant();
            if (!Regex.IsMatch(user.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new Exception(RegisterErrorMessages.InvalidEmail);

            var existsUser = _unitOfWork.RegisterRepository
                .Find(x => x.Email.ToLower() == user.Email)
                .FirstOrDefault();
            if (existsUser is not null) throw new Exception(RegisterErrorMessages.EmailAlreadyExists);

            if (string.IsNullOrWhiteSpace(user.Password)) throw new Exception(RegisterErrorMessages.PasswordRequired);
            if (!Regex.IsMatch(user.Password, @"^(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d)(?=.*[^\p{L}\d\s]).{8,}$")) throw new Exception(RegisterErrorMessages.InvalidPassword);

            if (string.IsNullOrWhiteSpace(user.ConfirmPassword)) throw new Exception(RegisterErrorMessages.ConfirmPasswordRequired);
            if (user.Password != user.ConfirmPassword) throw new Exception(RegisterErrorMessages.PasswordMismatch);

            _unitOfWork.RegisterRepository.Create(user);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int userId)
        {
            if (userId <= 0) throw new Exception(RegisterErrorMessages.InvalidUserId);
            var deletedUser = _unitOfWork.RegisterRepository.GetById(userId);
            if (deletedUser is null) throw new Exception(RegisterErrorMessages.UserNotFound);

            _unitOfWork.RegisterRepository.Delete(deletedUser);
            _unitOfWork.SaveChanges();
        }

        public List<RegisterModel> GetAll()
        {
            var users = _unitOfWork.RegisterRepository.GetAll();
            if (users.Count == 0) throw new Exception(RegisterErrorMessages.EmptyUserTable);
            return users;
        }

        public RegisterModel GetById(int userId)
        {
            if (userId <= 0) throw new Exception(RegisterErrorMessages.InvalidUserId);
            var user = _unitOfWork.RegisterRepository.GetById(userId);
            if (user is null) throw new Exception(RegisterErrorMessages.UserNotFound);

            return user;
        }

        public RegisterModel Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))  throw new Exception(RegisterErrorMessages.LoginError);

            email = email.Trim().ToLowerInvariant();
            var user = _unitOfWork.RegisterRepository.Find(x => x.Email.ToLower() == email && x.Password == password).FirstOrDefault();

            if (user is null) throw new Exception(RegisterErrorMessages.LoginError);
            return user;
        }

        public void Update(int userId, RegisterModel user)
        {
            if (userId <= 0) throw new Exception(RegisterErrorMessages.InvalidUserId);

            var findedUser = _unitOfWork.RegisterRepository.GetById(userId);
            if (findedUser is null || user is null) throw new Exception(RegisterErrorMessages.UserNotFound);

            if (string.IsNullOrWhiteSpace(user.FullName)) throw new Exception(RegisterErrorMessages.FullNameRequired);

            user.FullName = user.FullName.Trim();
            if (!Regex.IsMatch(user.FullName, @"^\p{L}+(?:['-]\p{L}+)*(?: +\p{L}+(?:['-]\p{L}+)*)+$")) throw new Exception(RegisterErrorMessages.InvalidFullName);

            if (string.IsNullOrWhiteSpace(user.Email)) throw new Exception(RegisterErrorMessages.EmailRequired);

            user.Email = user.Email.Trim().ToLowerInvariant();
            if (!Regex.IsMatch(user.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new Exception(RegisterErrorMessages.InvalidEmail);

            var existsUser = _unitOfWork.RegisterRepository.Find(x => x.Email.ToLower() == user.Email && x.Id != userId).FirstOrDefault();
            if (existsUser is not null) throw new Exception(RegisterErrorMessages.EmailAlreadyExists);

            if (string.IsNullOrWhiteSpace(user.Password)) throw new Exception(RegisterErrorMessages.PasswordRequired);
            if (!Regex.IsMatch(user.Password, @"^(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d)(?=.*[^\p{L}\d\s]).{8,}$")) throw new Exception(RegisterErrorMessages.InvalidPassword);

            if (string.IsNullOrWhiteSpace(user.ConfirmPassword)) throw new Exception(RegisterErrorMessages.ConfirmPasswordRequired);
            if (user.Password != user.ConfirmPassword) throw new Exception(RegisterErrorMessages.PasswordMismatch);

            findedUser.FullName = user.FullName;
            findedUser.Email = user.Email;
            findedUser.Password = user.Password;

            _unitOfWork.RegisterRepository.Update(findedUser);
            _unitOfWork.SaveChanges();
        }
    }
}
