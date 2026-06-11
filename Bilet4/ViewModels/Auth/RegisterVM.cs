using System.ComponentModel.DataAnnotations;

namespace Bilet4.ViewModels.Auth
{
    public class RegisterVM
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}
