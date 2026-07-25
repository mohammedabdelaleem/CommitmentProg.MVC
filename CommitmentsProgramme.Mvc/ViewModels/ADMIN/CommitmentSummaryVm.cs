namespace CommitmentsProgramme.Mvc.ViewModels;

public class CommitmentSummaryVm
{
  public int Total { get; set; }

  public int VeryImportant { get; set; }

  public int Important { get; set; }

  public int Normal { get; set; }

  public int Done { get; set; }

  public int InProgress { get; set; }

  public int Late { get; set; }
}