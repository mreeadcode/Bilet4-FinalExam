using System.ComponentModel.DataAnnotations;

namespace Bilet4.Areas.Admin.ViewModels.Member
{
    public class DetailMemberVM
    {

        public string FullName { get; set; }

        public string Designation { get; set; }

        public string? Image { get; set; }
    }
}
