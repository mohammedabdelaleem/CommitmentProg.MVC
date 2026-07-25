namespace CommitmentsProgramme.Mvc.ViewModels
{
    public class DutyScheduleVm
    {
        public int? Id { get; set; }

        [Required]
        [Display(Name = "التاريخ")]
        public DateOnly DutyDate { get; set; }

        //[Required]
        [Display(Name = "ضابط عظيم")]
        public int? SeniorOfficerId { get; set; }

        //[Required]
        [Display(Name = "ضابط نبطشي")]
        public int? DutyOfficerId { get; set; }

        //[Required]
        [Display(Name = "مساعد ضابط نبطشي")]
        public int? AssistantDutyOfficerId { get; set; }

    public string? SeniorOfficerName { get; set; }
    public string? DutyOfficerName { get; set; }
    public string? AssistantDutyOfficerName { get; set; }

    public IEnumerable<SelectListItem> SeniorOfficers { get; set; } = [];
        public IEnumerable<SelectListItem> DutyOfficers { get; set; } = [];
        public IEnumerable<SelectListItem> AssistantDutyOfficers { get; set; } = [];
    }
}
