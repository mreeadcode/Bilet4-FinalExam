using System.ComponentModel.DataAnnotations;

namespace Bilet4.ViewModels.Auth
{
    public class LoginVM
    {
        [Required]
        public string UserNameOrEmail { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
