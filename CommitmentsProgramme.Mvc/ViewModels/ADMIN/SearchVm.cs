using static CommitmentsProgramme.Common.CommonResources;

namespace CommitmentsProgramme.Mvc.ViewModels;


public class SearchVm
{

  public string? Keyword { get; set; }

  // DailyPlan / DutySchedule
  public SearchTarget Target { get; set; }

  // Single Date
  public DateOnly? Date { get; set; }

  // Date Range
  public DateOnly? FromDate { get; set; }

  public DateOnly? ToDate { get; set; }

  // Only for Duty Schedule
  public int? OfficerId { get; set; }

  // Officer lookup
  public IEnumerable<SelectListItem> Officers { get; set; }=[];

  // Results
  public SearchResultManagerVm Result { get; set; } = new();
}