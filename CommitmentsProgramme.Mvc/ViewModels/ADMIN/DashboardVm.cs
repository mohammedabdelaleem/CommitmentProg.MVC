namespace CommitmentsProgramme.Mvc.ViewModels;

public class DashboardVm
{
  public TodayDutyVm TodayDuty { get; set; } = new();
  public string DayName { get; set; } = string.Empty;

  public DailyPlanCardVm DailyPlan { get; set; } = new();


  public SearchDashboardVm Search { get; set; } = new();
  public string DashboardActionsPartial { get; set; } = string.Empty;


  public List<SearchResultManagerVm> SearchResults { get; set; } = [];

  public List<UpcomingDutyVm> UpcomingDuties { get; set; } = [];

  public List<ActivityVm> LastActivities { get; set; } = [];

  public List<AlertVm> Alerts { get; set; } = [];
}