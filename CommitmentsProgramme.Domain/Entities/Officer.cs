namespace CommitmentsProgramme.Domain.Entities;

public class Officer : BaseEntity, IActivityEntity
{

  public string ActivityTitle => Name;
  [Required(ErrorMessage = "{0} مطلوب")]
  [Display(Name = "الاسم")]
  public string Name { get; set; }

  [Required(ErrorMessage = "{0} مطلوب")]
  [Display(Name = "الرتبة")]
  public int RankId { get; set; }

  public Rank Rank { get; set; } = default!;

  [Display(Name = "رقم المحمول")]
  public string PhoneNumber { get; set; }
  public bool IsActive { get; set; } = true;

  public MilitaryRank MilitaryRank { get; set; }

}