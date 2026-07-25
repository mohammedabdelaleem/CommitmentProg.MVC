namespace CommitmentsProgramme.Mvc.ViewModels;

public class CalendarVm
{
  public int Year { get; set; }

  public int Month { get; set; }

  public IEnumerable<CalendarEventVm> Events { get; set; } = [];

  public IEnumerable<SelectListItem> Years { get; set; } = [];

  public IEnumerable<SelectListItem> Months { get; set; } = [];
}