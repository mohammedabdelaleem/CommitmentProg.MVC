using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommitmentsProgramme.Mvc.ViewModels;

public class DailyPlanVm
{
  public int Id { get; set; }

  public DateOnly PlanDate { get; set; }

  //[Required(ErrorMessage = "اختر ضابط عظيم")]
  [Display(Name = "ضابط عظيم")]
  public int? SeniorOfficerId { get; set; }

  //[Required(ErrorMessage = "اختر ضابط نوبتجي")]
  [Display(Name = "ضابط نوبتجي")]
  public int? DutyOfficerId { get; set; }

  public bool IsInsideFirst { get; set; } = true;

  public List<CommitmentVm> Commitments { get; set; } =[];
    
  // SELECT LISTS

    public List<SelectListItem> CommitmentTypes { get; set; } =[];

    public List<SelectListItem> Branches { get; set; } =[];

    public List<SelectListItem> Places { get; set; } =[];

    public List<SelectListItem> SeniorOfficers { get; set; } =[];

    public List<SelectListItem> DutyOfficers { get; set; } =[];
}