namespace CommitmentsProgramme.Mvc.ViewModels;

public class DailyPlanSearchVm
{
  public int Id { get; set; }

  public DateOnly Date { get; set; }

  public string SeniorOfficer { get; set; } = string.Empty;

  public string DutyOfficer { get; set; } = string.Empty;

  public int CommitmentsCount { get; set; }
}