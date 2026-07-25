using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CommitmentsProgramme.Mvc.Services
{
  public class DutyScheduleService(IUnitOfWork unitOfWork)
: IDutyScheduleService
  {

    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<DutyScheduleIndexVm> PrepareIndexVm(
      CancellationToken cancellationToken = default)
    {
      var schedules = await _unitOfWork.DutySchedules.GetAllAsync(
          include: q => q
              .Include(x => x.SeniorOfficer)
              .Include(x => x.DutyOfficer)
              .Include(x => x.AssistantDutyOfficer),
          orderByExpression: x => x.DutyDate,
          order: OrderBy.Descending,
          cancellationToken: cancellationToken);

      return new DutyScheduleIndexVm
      {
        DutySchedules = schedules.Select(x => new DutyScheduleVm
        {
          Id = x.Id,
          DutyDate = x.DutyDate,

          SeniorOfficerId = x.SeniorOfficerId,
          DutyOfficerId = x.DutyOfficerId,
          AssistantDutyOfficerId = x.AssistantDutyOfficerId,

          SeniorOfficerName = x.SeniorOfficer?.FullMilitaryName(),
                

          DutyOfficerName =x.DutyOfficer?.FullMilitaryName(),

          AssistantDutyOfficerName =x.AssistantDutyOfficer.FullMilitaryName(),

        }).ToList()
      };
    }

    public async Task<DutyScheduleVm> PrepareVm(
        int? id,
        CancellationToken cancellationToken = default)
    {
      DutyScheduleVm vm;

      if (id is null)
      {
        vm = new DutyScheduleVm
        {
          DutyDate = DateOnly.FromDateTime(DateTime.Today)
        };
      }
      else
      {
        var entity = await _unitOfWork.DutySchedules.GetAsync(

            x => x.Id == id,

            include: q => q
                .Include(x => x.SeniorOfficer)
                .Include(x => x.DutyOfficer)
                .Include(x => x.AssistantDutyOfficer),

            cancellationToken: cancellationToken);

        if (entity is null)
          throw new Exception("النبطشية غير موجودة.");

        vm = entity.Adapt<DutyScheduleVm>();
      }

      return await PrepareVm(vm, cancellationToken);
    }

    public async Task<DutyScheduleVm> PrepareVm(
        DutyScheduleVm vm,
        CancellationToken cancellationToken = default)
    {
      vm.SeniorOfficers = await _unitOfWork.Officers
          .GetQueryable(x => x.MilitaryRank >= MilitaryRank.Aqid &&
                   x.MilitaryRank <= MilitaryRank.Raqeeb)
          .OrderBy(x => x.MilitaryRank)
          .ThenBy(x => x.Name)
          .Select(x => new SelectListItem
          {
            Value = x.Id.ToString(),
            Text = x.FullMilitaryName()
          })
          .ToListAsync(cancellationToken);

      vm.DutyOfficers = await _unitOfWork.Officers
          .GetQueryable(x => x.MilitaryRank >= MilitaryRank.Aqid &&
                   x.MilitaryRank <= MilitaryRank.Raqeeb)
          .OrderBy(x => x.MilitaryRank)
          .ThenBy(x => x.Name)
          .Select(x => new SelectListItem
          {
            Value = x.Id.ToString(),
            Text = x.FullMilitaryName(),
          })
          .ToListAsync(cancellationToken);

      vm.AssistantDutyOfficers = await _unitOfWork.Officers
          .GetQueryable(x => x.MilitaryRank >= MilitaryRank.Aqid &&
                   x.MilitaryRank <= MilitaryRank.Raqeeb)
          .OrderBy(x => x.MilitaryRank)
          .ThenBy(x => x.Name)
          .Select(x => new SelectListItem
          {
            Value = x.Id.ToString(),
            Text = x.FullMilitaryName()
          })
          .ToListAsync(cancellationToken);

      return vm;
    }

    public async Task<bool> SaveAsync(
      DutyScheduleVm vm,
      ClaimsPrincipal user,
      string username,
      ModelStateDictionary modelState,
      CancellationToken cancellationToken = default)
    {
      var repo = _unitOfWork.DutySchedules;

      bool exists = await repo.IsExistsAsync(
          x => x.DutyDate == vm.DutyDate &&
               x.Id != vm.Id,
          cancellationToken);

      if (exists)
      {
        modelState.AddModelError(
            nameof(vm.DutyDate),
            "تم تسجيل نبطشية لهذا اليوم بالفعل.");

        return false;
      }

      DutySchedule entity;

      if (vm.Id is null || vm.Id == 0)
      {
        entity = new DutySchedule
        {
          DutyDate = vm.DutyDate
        };
      }
      else
      {
        entity = await repo.GetAsync(
            x => x.Id == vm.Id,
            cancellationToken: cancellationToken);

        if (entity is null)
        {
          modelState.AddModelError(
              string.Empty,
              "النبطشية غير موجودة.");

          return false;
        }

        entity.DutyDate = vm.DutyDate;
      }

      // ===========================
      // Update according to Role
      // ===========================

      if (user.IsInRole(DefaultRoles.Admin))
      {
        entity.SeniorOfficerId = vm.SeniorOfficerId!.Value;
        entity.DutyOfficerId = vm.DutyOfficerId!.Value;
        entity.AssistantDutyOfficerId = vm.AssistantDutyOfficerId!.Value;
      }
      else if (user.IsInRole(DefaultRoles.SeniorOfficer))
      {
        entity.SeniorOfficerId = vm.SeniorOfficerId!.Value;
      }
      else if (user.IsInRole(DefaultRoles.DutyOfficer))
      {
        entity.DutyOfficerId = vm.DutyOfficerId!.Value;
      }
      else if (user.IsInRole(DefaultRoles.AssistantOfficer))
      {
        entity.AssistantDutyOfficerId = vm.AssistantDutyOfficerId!.Value;
      }
      else
      {
        modelState.AddModelError(
            string.Empty,
            "ليس لديك صلاحية لتعديل النبطشية.");

        return false;
      }

      await repo.SaveAsync(
          entity,
          username,
          cancellationToken);

      await _unitOfWork.CompleteAsync(cancellationToken);

      return true;
    }

    public async Task GenerateMonthDutySchedule(
        int year,
        int month,
        string username,
        CancellationToken cancellationToken = default)
    {
      var days = DateTime.DaysInMonth(year, month);

      var seniorOfficers = Shuffle.ShuffleList(
          await _unitOfWork.Officers.GetAllInShortAsync(
              x => x.MilitaryRank >= MilitaryRank.Aqid &&
                   x.MilitaryRank <= MilitaryRank.Raqeeb,
              cancellationToken: cancellationToken));

      var dutyOfficers = Shuffle.ShuffleList(
          await _unitOfWork.Officers.GetAllInShortAsync(
              x => x.MilitaryRank >= MilitaryRank.Aqid &&
                   x.MilitaryRank <= MilitaryRank.Raqeeb,
              cancellationToken: cancellationToken));

      var assistantDutyOfficers = Shuffle.ShuffleList(
          await _unitOfWork.Officers.GetAllInShortAsync(
             x => x.MilitaryRank >= MilitaryRank.Aqid &&
                   x.MilitaryRank <= MilitaryRank.Raqeeb,
              cancellationToken: cancellationToken));

      if (!seniorOfficers.Any())
        throw new InvalidOperationException(
            "No senior officers are available to generate the duty schedule.");

      if (!dutyOfficers.Any())
        throw new InvalidOperationException(
            "No duty officers are available to generate the duty schedule.");

      if (!assistantDutyOfficers.Any())
        throw new InvalidOperationException(
            "No assistant duty officers are available to generate the duty schedule.");

      int seniorIndex = 0;
      int dutyIndex = 0;
      int assistantIndex = 0;

      for (int day = 1; day <= days; day++)
      {
        var date = new DateOnly(year, month, day);

        if (await _unitOfWork.DutySchedules.IsExistsAsync(
                x => x.DutyDate == date,
                cancellationToken))
        {
          continue;
        }

        await _unitOfWork.DutySchedules.SaveAsync(
            new DutySchedule
            {
              DutyDate = date,

              SeniorOfficerId =
                    seniorOfficers[seniorIndex].Id,

              DutyOfficerId =
                    dutyOfficers[dutyIndex].Id,

              AssistantDutyOfficerId =
                    assistantDutyOfficers[assistantIndex].Id
            },
            username,
            cancellationToken);

        seniorIndex = (seniorIndex + 1) % seniorOfficers.Count;
        dutyIndex = (dutyIndex + 1) % dutyOfficers.Count;
        assistantIndex = (assistantIndex + 1) % assistantDutyOfficers.Count;
      }

      await _unitOfWork.CompleteAsync(cancellationToken);
    }


  }
}
  
