using Domain.Models;
using Service.Helpers.Constants.Error;
using Service.Services.IServices;
using TourApplication.UI;
using System.Text.RegularExpressions;

namespace TourApplication.Controllers
{
    public class UserController
    {
        public RegisterModel? LoggedInUser { get; private set; }
        private readonly IRegisterService _registerService;
        public UserController(IRegisterService registerService)
        {
            _registerService = registerService;
        }
        public void CreateUser()
        {
            while (true)
            {
                string? fullName;
                string? email;
                string? password;
                string? confirmPassword;

                while (true)
                {
                    ConsoleUi.Prompt($"Enter full name ({ConsoleUi.BackHint}): ");
                    fullName = ConsoleUi.ReadInput();

                    if (fullName is null || string.Equals(fullName, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(fullName))
                    {
                        ConsoleUi.Error(RegisterErrorMessages.FullNameRequired);
                        continue;
                    }

                    if (!Regex.IsMatch(fullName, @"^\p{L}+(?:['-]\p{L}+)*(?: +\p{L}+(?:['-]\p{L}+)*)+$"))
                    {
                        ConsoleUi.Error(RegisterErrorMessages.InvalidFullName);
                        continue;
                    }
                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter email ({ConsoleUi.BackHint}): ");
                    email = ConsoleUi.ReadInput();

                    if (email is null || string.Equals(email, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        ConsoleUi.Error(RegisterErrorMessages.EmailRequired);
                        continue;
                    }

                    if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    {
                        ConsoleUi.Error(RegisterErrorMessages.InvalidEmail);
                        continue;
                    }

                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter password ({ConsoleUi.BackHint}): ");
                    password = ConsoleUi.ReadInput();

                    if (password is null || string.Equals(password, "exit", StringComparison.OrdinalIgnoreCase))
                        return;

                    if (string.IsNullOrWhiteSpace(password))
                    {
                        ConsoleUi.Error(RegisterErrorMessages.PasswordRequired);
                        continue;
                    }

                    if (!Regex.IsMatch(password, @"^(?=.*\p{Lu})(?=.*\p{Ll})(?=.*\d)(?=.*[^\p{L}\d\s]).{8,}$"))
                    {
                        ConsoleUi.Error(RegisterErrorMessages.InvalidPassword);
                        continue;
                    }

                    break;
                }

                while (true)
                {
                    ConsoleUi.Prompt($"Enter confirm password ({ConsoleUi.BackHint}): ");
                    confirmPassword = ConsoleUi.ReadInput();

                    if (confirmPassword is null || string.Equals(confirmPassword, "exit", StringComparison.OrdinalIgnoreCase)) return;

                    if (string.IsNullOrWhiteSpace(confirmPassword))
                    {
                        ConsoleUi.Error(RegisterErrorMessages.ConfirmPasswordRequired);
                        continue;
                    }

                    if (password != confirmPassword)
                    {
                        ConsoleUi.Error(RegisterErrorMessages.PasswordMismatch);
                        continue;
                    }
                    break;
                }

                bool created = false;
                ConsoleUi.RunOperation(() =>
                {
                    _registerService.Create(new RegisterModel
                    {
                        FullName = fullName,
                        Email = email,
                        Password = password,
                        ConfirmPassword = confirmPassword
                    });

                    created = true;
                });

                if (created)
                {
                    ConsoleUi.Success("User created successfully. Go to Login");
                    return;
                }
            }
        }
        public void Login()
        {
            while (true)
            {
                ConsoleUi.Prompt($"Enter email ({ConsoleUi.BackHint}): ");
                string? email = ConsoleUi.ReadInput();

                if (email is null || string.Equals(email, "exit", StringComparison.OrdinalIgnoreCase)) return;
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    ConsoleUi.Error(RegisterErrorMessages.InvalidEmail);
                    continue;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    ConsoleUi.Error(RegisterErrorMessages.EmailRequired);
                    continue;
                }

                ConsoleUi.Prompt($"Enter password ({ConsoleUi.BackHint}): ");
                string? password = ConsoleUi.ReadInput();

                if (password is null || string.Equals(password, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (string.IsNullOrWhiteSpace(password))
                {
                    ConsoleUi.Error(RegisterErrorMessages.PasswordRequired);
                    continue;
                }

                bool login = false;
                ConsoleUi.RunOperation(() =>
                {
                    LoggedInUser = _registerService.Login(email, password);
                    login = true;
                });

                if (login)
                {
                    ConsoleUi.Success("Login successfully");
                    return;
                }
            }
        }
        public void Logout()
        {
            LoggedInUser = null;
        }
    }
}
