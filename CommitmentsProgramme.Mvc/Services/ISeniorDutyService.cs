using CommitmentsProgramme.Mvc.ViewModels;

namespace CommitmentsProgramme.Mvc.Services;

public interface ISeniorDutyService
{
   Task<List<SeniorDutyVm>> GetAllAsync(
     CancellationToken cancellationToken = default);


  Task<SeniorDutyVm> GetAsync(
     int id,
     CancellationToken cancellationToken = default);

  Task UpdateAsync(
      SeniorDutyVm vm,
      string userName,
      CancellationToken cancellationToken = default);

}
