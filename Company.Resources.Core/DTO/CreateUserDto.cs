using System.ComponentModel.DataAnnotations;

namespace Company.Resources.Core.DTO
{
    public class CreateUserDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Пароль должен быть не менее 8 символов")]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; }

        public List<string> Roles { get; set; } = new();
        public List<string> AllRoles { get; set; } = new();
    }
}
