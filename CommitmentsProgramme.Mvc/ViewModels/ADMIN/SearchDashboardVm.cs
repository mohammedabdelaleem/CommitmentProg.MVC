using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommitmentsProgramme.Mvc.ViewModels;

public class SearchDashboardVm
{
  public string SearchIn { get; set; } = "DailyPlan";

  public DateOnly? Date { get; set; }

  public DateOnly? From { get; set; }

  public DateOnly? To { get; set; }

  public int? OfficerId { get; set; }

  public IEnumerable<SelectListItem> Officers { get; set; } = [];
}