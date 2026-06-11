using Bilet4.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Bilet4.Models
{
    public class Member : BaseEntity
    {
        [Required]
        [StringLength(40, MinimumLength = 3)]
        public string FullName { get; set; }

        [Required]
        [StringLength(255, MinimumLength = 3)]
        public string Designation { get; set; }

        [Required]
        public string Image { get; set; }
    }
}
