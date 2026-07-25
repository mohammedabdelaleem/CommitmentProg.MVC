using CommitmentsProgramme.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommitmentsProgramme.Mvc.ViewModels
{
    public class OfficerVm
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "اسم الضابط")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "الرتبة")]
        public int RankId { get; set; }

        [ValidateNever]
   
        public MilitaryRank MilitaryRank { get; set; }
        public bool IsActive { get; set; } = true;

    [Display(Name = "الرتبة")]
    public string PhoneNumber { get; set; }

    public IEnumerable<SelectListItem> Ranks { get; set; }
            = new List<SelectListItem>();

    }
}
