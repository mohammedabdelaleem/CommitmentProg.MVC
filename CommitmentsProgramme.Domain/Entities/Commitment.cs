
namespace CommitmentsProgramme.Domain.Entities;

public class Commitment : BaseEntity, IActivityEntity
{

  [Required(ErrorMessage = "{0} مطلوب")]
  [Display(Name = "اسم الالتزام")]
  [StringLength(500)]
  public string Name { get; set; } = string.Empty;

  public string ActivityTitle => Name;

  [Display(Name = "التوقيت")]
  public TimeOnly? Time { get; set; }

 
  [Display(Name = "نوع الالتزام")]
  public int CommitmentTypeId { get; set; }

  public CommitmentType CommitmentType { get; set; } = default!;

  [Display(Name = "الأولوية")]
  public int Priority { get; set; }

  public int DailyPlanId { get; set; }

  public DailyPlan DailyPlan { get; set; } = default!;


    public List<CommitmentBranch> CommitmentBranches { get; set; } = [];
  
  public string Attendances { get; set; } = string.Empty;
  public int PlaceId { get; set; }
    public Place Place { get; set; }

  public string Status { get; set; } = CommitmentStatus.Done;

  public bool IsHiddenFromReport { get; set; }
}