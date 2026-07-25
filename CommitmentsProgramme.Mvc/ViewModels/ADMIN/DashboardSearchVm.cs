namespace CommitmentsProgramme.Mvc.ViewModels;

public class DashboardSearchVm
{
  public string SearchType { get; set; } = "DailyPlan";

  public DateOnly? Date { get; set; }

  public DateOnly? FromDate { get; set; }

  public DateOnly? ToDate { get; set; }

  public int? OfficerId { get; set; }
}