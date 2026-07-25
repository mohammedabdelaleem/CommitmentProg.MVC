  namespace CommitmentsProgramme.Mvc.ViewModels;

public class ActivityVm
{
  public string UserName { get; set; } = "";

  public string Action { get; set; } = "";

  public string EntityName { get; set; } = "";

  public DateTime Date { get; set; }

  public string Icon { get; set; } = "bi-clock-history";

  public string Color { get; set; } = "primary";
}