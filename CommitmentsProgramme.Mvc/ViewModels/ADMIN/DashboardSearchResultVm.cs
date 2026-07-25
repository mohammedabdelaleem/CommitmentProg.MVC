  namespace CommitmentsProgramme.Mvc.ViewModels;

public class DashboardSearchResultVm
{
  public int Id { get; set; }

  public string Type { get; set; } = "";

  public DateOnly Date { get; set; }

  public string SeniorOfficer { get; set; } = "";

  public string DutyOfficer { get; set; } = "";

  public int CommitmentsCount { get; set; }

  public string DetailsUrl { get; set; } = "";

  public string PrintUrl { get; set; } = "";
}
