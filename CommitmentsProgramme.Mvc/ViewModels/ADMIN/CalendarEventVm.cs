namespace CommitmentsProgramme.Mvc.ViewModels;

public class CalendarEventVm
{
  public int Id { get; set; }

  public DateOnly Date { get; set; }

  public string Color { get; set; } = "#4169E1";
}