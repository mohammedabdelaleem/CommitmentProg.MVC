namespace CommitmentsProgramme.Mvc.Services
{
    public interface IDashboardService
    {
    Task<DashboardVm> PrepareVm(CancellationToken cancellationToken = default);
   
    Task<List<DashboardSearchResultVm>> SearchAsync(
    DashboardSearchVm vm,
    CancellationToken cancellationToken = default);

    Task<SearchVm> GetSearchVm(
    CancellationToken cancellationToken = default);

    Task<SearchResultManagerVm> SearchManagerAsync(
        SearchVm vm,
        CancellationToken cancellationToken = default);

   
  }
} 
