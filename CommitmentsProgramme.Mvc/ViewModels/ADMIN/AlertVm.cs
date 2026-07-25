namespace CommitmentsProgramme.Mvc.ViewModels;

public class AlertVm
{
  public int Id { get; set; }

  public string Title { get; set; } = "";

  public string? Description { get; set; }

  public AlertPriority Priority { get; set; }

  public DateOnly Date { get; set; }
}