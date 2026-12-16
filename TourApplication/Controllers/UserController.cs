using Domain.Models;
using Service.Helpers.Constants.Error;
using Service.Services.IServices;
using ShopApplication.UI;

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
                ConsoleUi.Prompt($"Enter full name ({ConsoleUi.BackHint}): ");
                string? fullName = ConsoleUi.ReadInput();

                if (fullName is null || string.Equals(fullName, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    ConsoleUi.Error(RegisterErrorMessages.FullNameRequired);
                    continue;
                }

                ConsoleUi.Prompt($"Enter email ({ConsoleUi.BackHint}): ");
                string? email = ConsoleUi.ReadInput();

                if (email is null || string.Equals(email, "exit", StringComparison.OrdinalIgnoreCase)) return;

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

                ConsoleUi.Prompt($"Enter confirm password ({ConsoleUi.BackHint}): ");
                string? confirmPassword = ConsoleUi.ReadInput();

                if (confirmPassword is null || string.Equals(confirmPassword, "exit", StringComparison.OrdinalIgnoreCase)) return;

                if (string.IsNullOrWhiteSpace(confirmPassword))
                {
                    ConsoleUi.Error(RegisterErrorMessages.ConfirmPasswordRequired);
                    continue;
                }

                bool created = false;

                ConsoleUi.RunOperation(() =>
                {
                    _registerService.Create(new RegisterModel { 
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
    }
}
