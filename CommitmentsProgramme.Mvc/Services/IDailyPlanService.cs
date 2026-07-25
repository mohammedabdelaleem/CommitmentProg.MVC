namespace CommitmentsProgramme.Mvc.Services;

public interface IDailyPlanService
{

    Task<SharedCalendarVm> GetSharedCalendarVm(
    DateOnly? date = null,
    CancellationToken cancellationToken = default);


    Task<DailyPlanDetailsVm> GetDetailsAsync(DailyPlanRequestVM requestVM, CancellationToken cancellationToken = default);
    Task<DailyPlanVm> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    Task SaveAsync(DailyPlanVm vm, string userFullName, CancellationToken cancellationToken = default);

    Task<DailyPlanPrintVm> GetForPrintAsync(DailyPlanRequestVM requestVM, CancellationToken cancellationToken = default);


  Task GenerateMonthDailyPlans(
      int year,
      int month,
      string username,
      CancellationToken cancellationToken = default);


  Task ReloadLookupsAsync(
    DailyPlanVm vm,
    CancellationToken cancellationToken = default);

  Task<bool> ToggleHideCommitmentFromReport(int commitmentid, CancellationToken cancellationToken = default);

}