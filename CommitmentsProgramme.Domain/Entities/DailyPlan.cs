using System.Xml.Linq;

namespace CommitmentsProgramme.Domain.Entities;

public partial class DailyPlan : BaseEntity
{
  [Required(ErrorMessage = "{0} مطلوب")]
  [Display(Name = "التاريخ")]
  public DateOnly PlanDate { get; set; }

  //[Required(ErrorMessage = "{0} مطلوب")]
  [Display(Name = "ضابط عظيم")]
  public int? SeniorOfficerId { get; set; }

  public Officer SeniorOfficer { get; set; } = default!;

  //[Required(ErrorMessage = "{0} مطلوب")]
  [Display(Name = "الضابط النوبتجي")]
  public int? DutyOfficerId { get; set; }

  public Officer DutyOfficer { get; set; } = default!;

  public bool IsInsideFirst { get; set; } = true; 

  [Display(Name = "ملاحظات")]
  public string? Notes { get; set; } 

  public ICollection<Commitment> Commitments { get; set; }
      = [];
}

public partial class DailyPlan : BaseEntity, IActivityEntity
{
  public string ActivityTitle => $"خطة {PlanDate:dd/MM/yyyy}";
}