namespace CommitmentsProgramme.Mvc.ViewModels;

public class SeniorDutyVm
{
  public int Id { get; set; }

  public DateOnly DutyDate { get; set; }

  public int SeniorOfficerId { get; set; }

  public string? SeniorOfficerName { get; set; }

  public IEnumerable<SelectListItem> Officers { get; set; }
      = Enumerable.Empty<SelectListItem>();
}