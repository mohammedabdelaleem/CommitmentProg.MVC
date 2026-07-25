using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CommitmentsProgramme.Mvc.Services
{
  public interface IDutyScheduleService
  {
    Task<DutyScheduleIndexVm> PrepareIndexVm(
        CancellationToken cancellationToken = default);

    Task<DutyScheduleVm> PrepareVm(
        DutyScheduleVm vm,
        CancellationToken cancellationToken = default);

    Task<DutyScheduleVm> PrepareVm(
        int? id,
        CancellationToken cancellationToken = default);

    Task<bool> SaveAsync(
    DutyScheduleVm vm,
    ClaimsPrincipal user,
    string username,
    ModelStateDictionary modelState,
    CancellationToken cancellationToken = default);


    Task GenerateMonthDutySchedule(
      int year,
      int month,
      string username,
      CancellationToken cancellationToken = default);

  }
}
