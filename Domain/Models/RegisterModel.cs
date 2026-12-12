using Domain.Models.Base_Entities;

namespace Domain.Models
{
    public sealed class RegisterModel : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
