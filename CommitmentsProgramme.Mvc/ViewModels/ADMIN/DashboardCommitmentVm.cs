namespace CommitmentsProgramme.Mvc.ViewModels;

public class DashboardCommitmentVm
{
  public int Id { get; set; }

  public TimeOnly? Time { get; set; }

  public string Name { get; set; } = string.Empty;

  public string Place { get; set; } = string.Empty;

  public bool IsInsideUnit { get; set; }

  public string CommitmentType { get; set; } = string.Empty;

  public int Priority { get; set; } 
}