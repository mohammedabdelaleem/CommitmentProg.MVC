namespace CommitmentsProgramme.Mvc.ViewModels;

public class DutyScheduleSearchVm
{
  public int Id { get; set; }

  public DateOnly Date { get; set; }

  public string SeniorOfficer { get; set; } = string.Empty;

  public string DutyOfficer { get; set; } = string.Empty;

  public string AssistantOfficer { get; set; } = string.Empty;
}