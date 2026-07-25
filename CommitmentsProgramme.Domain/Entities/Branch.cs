namespace CommitmentsProgramme.Domain.Entities;

public class Branch : BaseEntity, IActivityEntity
{
  [Required(ErrorMessage = "{0} مطلوب")]
  [Display(Name = "اسم الفرع")]
  [StringLength(100, ErrorMessage = "{0} يجب ألا يزيد عن 100 حرف")]
  public string Name { get; set; } = string.Empty;

  public string ActivityTitle => Name;
 
  [Display(Name = "نشط")]
  public bool IsActive { get; set; } = true;

    public ICollection<CommitmentBranch> CommitmentBranches { get; set; } = [];

}