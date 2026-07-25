namespace CommitmentsProgramme.Mvc.ViewModels;

public class UpcomingDutyVm
{
  public int Id { get; set; }

  public DateOnly Date { get; set; }

  public string SeniorOfficer { get; set; } = "";

  public string DutyOfficer { get; set; } = "";

  public string AssistantDutyOfficer { get; set; } = "";
}