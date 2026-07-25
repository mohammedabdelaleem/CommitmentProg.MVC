namespace CommitmentsProgramme.Mvc.ViewModels;

public class SearchResultVm
{
  public SearchVm Search { get; set; } = new();

  public List<DashboardSearchResultVm> Results { get; set; } = [];
}
