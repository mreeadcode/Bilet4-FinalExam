using Microsoft.AspNetCore.Identity;

namespace Bilet4.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
