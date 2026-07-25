using CommitmentsProgramme.Mvc.ViewModels;

namespace CommitmentsProgramme.Mvc.Services;

public class SeniorDutyService : ISeniorDutyService
{
  private readonly IUnitOfWork _unitOfWork;

  public SeniorDutyService(IUnitOfWork unitOfWork)
  {
    _unitOfWork = unitOfWork;
  }

  public async Task<List<SeniorDutyVm>> GetAllAsync(
      CancellationToken cancellationToken = default)
  {
    var duties = await _unitOfWork.DutySchedules.GetAllAsync(

        include: q => q.Include(x => x.SeniorOfficer),

        orderByExpression: x => x.DutyDate,

        cancellationToken: cancellationToken);

    return duties.Select(x => new SeniorDutyVm
    {
      Id = x.Id,

      DutyDate = x.DutyDate,

      SeniorOfficerId = x.SeniorOfficerId ?? 0,

      SeniorOfficerName = x.SeniorOfficer?.Name
    }).ToList();
  }

  public async Task<SeniorDutyVm> GetAsync(
      int id,
      CancellationToken cancellationToken = default)
  {
    var duty = await _unitOfWork.DutySchedules.GetAsync(

        x => x.Id == id,

        include: q => q.Include(x => x.SeniorOfficer),

        cancellationToken);

    var officers = await _unitOfWork.Officers.GetAllInShortAsync(

        x => x.MilitaryRank >= MilitaryRank.Aqid &&
             x.MilitaryRank <= MilitaryRank.Raid,

        cancellationToken: cancellationToken);

    return new SeniorDutyVm
    {
      Id = duty.Id,

      DutyDate = duty.DutyDate,

      SeniorOfficerId = duty.SeniorOfficerId ?? 0,

      Officers = officers.Select(x => new SelectListItem
      {
        Value = x.Id.ToString(),

        Text = x.Name
      })
    };
  }

  public async Task UpdateAsync(
      SeniorDutyVm vm,
      string userName,
      CancellationToken cancellationToken = default)
  {
    var duty = await _unitOfWork.DutySchedules.GetAsync(

        x => x.Id == vm.Id,

        cancellationToken: cancellationToken);

    duty.SeniorOfficerId = vm.SeniorOfficerId;

   await  _unitOfWork.DutySchedules.SaveAsync(duty,userName, cancellationToken);

    await _unitOfWork.CompleteAsync(cancellationToken);
  }
}