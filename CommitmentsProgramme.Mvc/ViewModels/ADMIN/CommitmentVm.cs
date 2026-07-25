using static CommitmentsProgramme.Common.CommonResources;

namespace CommitmentsProgramme.Mvc.ViewModels;

public class CommitmentVm
{
  public int Id { get; set; }

  [Required(ErrorMessage = "عنوان الالتزام مطلوب")]
  public string Name { get; set; } = string.Empty;

  public TimeOnly? Time { get; set; }

  [Required(ErrorMessage = "نوع الالتزام مطلوب")]
  public int CommitmentTypeId { get; set; }

  public string CommitmentTypeName { get; set; } = string.Empty;

  [Required(ErrorMessage = "درجة الأولوية مطلوبة")]
  public int Priority { get; set; }


  [Required(ErrorMessage = "مكان التنفيذ مطلوب")]
  public int PlaceId { get; set; }

  public string PlaceName { get; set; } = string.Empty;

  public bool IsHiddenFromReport { get; set; }
  // Selected Values
  public List<int> BranchIds { get; set; } = [];

  public string? Attendances { get; set; } = string.Empty;

  // Display Values (Details Page)
  public List<string> BranchNames { get; set; } = [];

}