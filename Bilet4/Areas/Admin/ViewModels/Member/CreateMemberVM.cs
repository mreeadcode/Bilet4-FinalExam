using System.ComponentModel.DataAnnotations;

namespace Bilet4.Areas.Admin.ViewModels.Member
{
    public class CreateMemberVM
    {
        [Required]
        [StringLength(40, MinimumLength = 3)]
        public string FullName { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 3)]
        public string Designation { get; set; }

        [Required]
        public IFormFile Photo { get; set; }
    }
}
