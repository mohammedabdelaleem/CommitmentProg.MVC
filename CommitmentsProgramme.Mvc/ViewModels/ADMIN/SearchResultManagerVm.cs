namespace CommitmentsProgramme.Mvc.ViewModels;


public class SearchResultManagerVm
{
  public bool HasResult { get; set; }

  public List<DailyPlanSearchVm> DailyPlans { get; set; } = [];

  public List<DutyScheduleSearchVm> DutySchedules { get; set; } = [];
}