namespace CommitmentsProgramme.Mvc.Services;

public class DailyPlanService(IUnitOfWork unitOfWork,
    ICommitmentService commitmentService) : IDailyPlanService
{
  private readonly IUnitOfWork _unitOfWork = unitOfWork;
  private readonly ICommitmentService _commitmentService = commitmentService;

  public async Task<SharedCalendarVm> GetSharedCalendarVm(
      DateOnly? date = null,
      CancellationToken cancellationToken = default)
  {
    date ??= DateOnly.FromDateTime(DateTime.Today);

    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => x.PlanDate == date,
        cancellationToken: cancellationToken);

    return new SharedCalendarVm
    {
      Id = plan?.Id,
      PlanDate = date.Value,
      HasPlan = plan != null
    };
  }

  public async Task<DailyPlanDetailsVm> GetDetailsAsync(DailyPlanRequestVM requestVM, CancellationToken cancellationToken = default)
  {
    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => x.Id == requestVM.Id || x.PlanDate == requestVM.Date,
        include: q => q
            .Include(x => x.SeniorOfficer)
                .ThenInclude(x => x.Rank)
            .Include(x => x.DutyOfficer)
                .ThenInclude(x => x.Rank)
            .Include(x => x.Commitments)
                .ThenInclude(x => x.CommitmentType)
            .Include(x => x.Commitments)
                .ThenInclude(x => x.Place)
            .Include(x => x.Commitments)
                .ThenInclude(x => x.CommitmentBranches)
                    .ThenInclude(x => x.Branch),
        cancellationToken: cancellationToken);

    if (plan is null)
    {
      return new DailyPlanDetailsVm()
      {
        PlanDate = DateOnly.FromDateTime(DateTime.Now),
        IsInsideFirst = true // Default
      };
    }

    var vm = new DailyPlanDetailsVm
    {
      Id = plan.Id,
      PlanDate = plan.PlanDate,
      IsInsideFirst = plan.IsInsideFirst,
      SeniorOfficer = new OfficerInfoVm
      {
        Name = plan.SeniorOfficerId > 0 ? plan.SeniorOfficer.FullMilitaryName() : "لا يوجد " ,
        PhoneNumber = plan.SeniorOfficerId > 0 ? plan.SeniorOfficer.PhoneNumber : "لا يوجد"
      },
      DutyOfficer = new OfficerInfoVm
      {
        Name = plan.DutyOfficerId > 0 ? plan.DutyOfficer.FullMilitaryName() : "لا يوجد ",
        PhoneNumber = plan.DutyOfficerId > 0 ? plan.DutyOfficer.PhoneNumber : "لا يوجد "
      }
    };

    var commitments = plan.Commitments
        .OrderBy(x => x.Time)
        .Select(c => new CommitmentVm
        {
          Id = c.Id,
          Name = c.Name,
          Time = c.Time,
          CommitmentTypeId = c.CommitmentTypeId,
          CommitmentTypeName = c.CommitmentType.Name,
          IsHiddenFromReport = c.IsHiddenFromReport,
          Priority = c.Priority,
          PlaceId = c.PlaceId,
          PlaceName = c.Place.Name,
          Attendances = c.Attendances ?? string.Empty, // Now just a string
          BranchIds = c.CommitmentBranches
                .Select(x => x.BranchId)
                .ToList(),
          BranchNames = c.CommitmentBranches
                .Select(x => x.Branch.Name)
                .ToList()
        })
        .ToList();

    vm.OutsideCommitments = commitments
        .Where(x => x.CommitmentTypeName.Contains("خارجي"))
        .OrderBy(x => x.Priority)
        .ToList();

    vm.InsideCommitments = commitments
        .Where(x => x.CommitmentTypeName.Contains("داخلي"))
        .OrderBy(x => x.Priority)
        .ToList();

    return vm;
  }

  public async Task<DailyPlanVm> GetForEditAsync(int id, CancellationToken cancellationToken = default)
  {
    var vm = new DailyPlanVm();

    // ==========================
    // Load lookup lists
    // ==========================

    vm.SeniorOfficers = await GetOfficers(MilitaryRank.Aqid, MilitaryRank.Raqeeb);
    vm.DutyOfficers = await GetOfficers(MilitaryRank.Aqid, MilitaryRank.Raqeeb);

    vm.CommitmentTypes = (await _unitOfWork.CommitmentTypes.GetAllAsync(cancellationToken: cancellationToken))
        .Select(x => new SelectListItem
        {
          Value = x.Id.ToString(),
          Text = x.Name
        })
        .ToList();

    var branches = await _unitOfWork.Branches.GetAllAsync(x => x.IsActive, cancellationToken: cancellationToken) ?? [];

    vm.Branches = branches
        .Select(x => new SelectListItem
        {
          Value = x.Id.ToString(),
          Text = x.Name
        })
        .ToList();

    vm.Places = (await _unitOfWork.Places.GetAllAsync(x => !x.IsDeleted, cancellationToken: cancellationToken))
        .Select(x => new SelectListItem
        {
          Value = x.Id.ToString(),
          Text = x.Name
        })
        .ToList();

    // ==========================
    // New Daily Plan
    // ==========================

    if (id == 0)
    {
      vm.PlanDate = DateOnly.FromDateTime(DateTime.Today);
      return vm;
    }

    // ==========================
    // Edit Existing Daily Plan
    // ==========================

    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => x.Id == id,
        include: q => q
            .Include(x => x.Commitments)
                .ThenInclude(x => x.CommitmentBranches)
            .Include(x => x.Commitments)
                .ThenInclude(x => x.Place)
            .Include(x => x.Commitments)
                .ThenInclude(x => x.CommitmentType),
        cancellationToken: cancellationToken);

    if (plan is null)
    {
      throw new InvalidOperationException($"DailyPlan with Id {id} was not found.");
    }

    vm.Id = plan.Id;
    vm.PlanDate = plan.PlanDate;
    vm.IsInsideFirst = plan.IsInsideFirst;
    vm.SeniorOfficerId = plan.SeniorOfficerId;
    vm.DutyOfficerId = plan.DutyOfficerId;

    vm.Commitments = plan.Commitments
        .OrderBy(x => x.Time)
        .Select(c => new CommitmentVm
        {
          Id = c.Id,
          Name = c.Name,
          Time = c.Time,
          IsHiddenFromReport = c.IsHiddenFromReport,
          CommitmentTypeId = c.CommitmentTypeId,
          CommitmentTypeName = c.CommitmentType.Name,
          Priority = c.Priority,
          PlaceId = c.PlaceId,
          PlaceName = c.Place.Name,
          Attendances = c.Attendances ?? string.Empty, 
          BranchIds = c.CommitmentBranches
                .Select(x => x.BranchId)
                .ToList(),
          BranchNames = c.CommitmentBranches
                .Select(x => x.Branch.Name)
                .ToList()
        })
        .ToList();

    return vm;
  }

  public async Task<DailyPlanPrintVm> GetForPrintAsync(DailyPlanRequestVM requestVM, CancellationToken cancellationToken = default)
  {
    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => requestVM.Id > 0 ? x.Id == requestVM.Id : x.PlanDate == requestVM.Date,
        include: q => q
            .Include(x => x.SeniorOfficer)
                .ThenInclude(x => x.Rank)
            .Include(x => x.DutyOfficer)
                .ThenInclude(x => x.Rank)
            .Include(x => x.Commitments.Where(c => !c.IsHiddenFromReport))
                .ThenInclude(x => x.CommitmentType)
            .Include(x => x.Commitments.Where(c => !c.IsHiddenFromReport))
                .ThenInclude(x => x.Place)
            .Include(x => x.Commitments.Where(c => !c.IsHiddenFromReport))
                .ThenInclude(x => x.CommitmentBranches)
                    .ThenInclude(x => x.Branch),
        cancellationToken: cancellationToken);

    if (plan is null)
    {
      throw new InvalidOperationException("Daily Plan was not found.");
    }

    var vm = new DailyPlanPrintVm
    {
      PlanDate = plan.PlanDate,
      IsInsideFirst = plan.IsInsideFirst,
      SeniorOfficerName = plan.SeniorOfficer.FullMilitaryName(),
      SeniorOfficerPhone = plan.SeniorOfficer.PhoneNumber,
      DutyOfficerName = plan.DutyOfficer.FullMilitaryName(),
      DutyOfficerPhone = plan.DutyOfficer.PhoneNumber
    };

    vm.OutsideCommitments = plan.Commitments
        .OrderBy(x => x.Priority)
        .Where(x => x.CommitmentType.Name.Contains("خار"))
        .Select(c => new CommitmentPrintVm
        {
          Priority = c.Priority,
          Name = c.Name,
          PlaceName = c.Place.Name,
          Time = c.Time,
          Attendances = c.Attendances ?? string.Empty, // Now just a string
          Branches = c.CommitmentBranches
                .Select(x => x.Branch.Name)
                .ToList()
        })
        .ToList();

    vm.InsideCommitments = plan.Commitments
        .OrderBy(x => x.Priority)
        .Where(x => x.CommitmentType.Name.Contains("داخ"))
        .Select(c => new CommitmentPrintVm
        {
          Priority = c.Priority,
          Name = c.Name,
          PlaceName = c.Place.Name,
          Time = c.Time,
          Attendances = c.Attendances ?? string.Empty, // Now just a string
          Branches = c.CommitmentBranches
                .Select(x => x.Branch.Name)
                .ToList()
        })
        .ToList();

    return vm;
  }

  public async Task SaveAsync(DailyPlanVm vm, string userFullName, CancellationToken cancellationToken = default)
  {
    DailyPlan plan;

    // ==========================
    // CREATE
    // ==========================

    if (vm.Id == 0)
    {
      plan = new DailyPlan
      {
        PlanDate = vm.PlanDate,
        IsInsideFirst = vm.IsInsideFirst,
        SeniorOfficerId = vm.SeniorOfficerId,
        DutyOfficerId = vm.DutyOfficerId
      };

      foreach (var c in vm.Commitments ?? [])
      {
        var commitment = new Commitment
        {
          Name = c.Name,
          Time = c.Time,
          CommitmentTypeId = c.CommitmentTypeId,
          Priority = c.Priority,
          PlaceId = c.PlaceId,
          IsHiddenFromReport = c.IsHiddenFromReport,
          Attendances = c.Attendances ?? string.Empty, // Store as string
          CreatedDate = DateTime.UtcNow,
          CreatedBy = userFullName,
          CommitmentBranches = (c.BranchIds ?? [])
                .Select(branchId => new CommitmentBranch
                {
                  BranchId = branchId
                })
                .ToList()
        };

        plan.Commitments.Add(commitment);
      }

      await _unitOfWork.DailyPlans.SaveAsync(
          plan,
          userFullName,
          cancellationToken);
    }

    // ==========================
    // UPDATE
    // ==========================

    else
    {
      plan = await _unitOfWork.DailyPlans.GetAsync(
          x => x.Id == vm.Id,
          include: q => q
              .Include(x => x.Commitments)
                  .ThenInclude(x => x.CommitmentBranches),
          cancellationToken: cancellationToken);

      if (plan is null)
      {
        throw new InvalidOperationException($"DailyPlan with Id {vm.Id} was not found.");
      }

      // Update header
      plan.PlanDate = vm.PlanDate;
      plan.IsInsideFirst = vm.IsInsideFirst;
      plan.SeniorOfficerId = vm.SeniorOfficerId;
      plan.DutyOfficerId = vm.DutyOfficerId;

      // Remove old commitments
      var commitmentsToDelete = plan.Commitments.ToList();
      _unitOfWork.Commitments.RemoveRange(commitmentsToDelete);
      plan.Commitments.Clear();

      // Recreate commitments
      foreach (var c in vm.Commitments ?? [])
      {
        var commitment = new Commitment
        {
          Name = c.Name,
          Time = c.Time,
          CommitmentTypeId = c.CommitmentTypeId,
          Priority = c.Priority,
          PlaceId = c.PlaceId,
          IsHiddenFromReport = c.IsHiddenFromReport,
          Attendances = c.Attendances ?? string.Empty, // Store as string
          UpdatedDate = DateTime.UtcNow,
          UpdatedBy = userFullName,
          CommitmentBranches = (c.BranchIds ?? [])
                .Select(branchId => new CommitmentBranch
                {
                  BranchId = branchId
                })
                .ToList()
        };

        plan.Commitments.Add(commitment);
      }

      await _unitOfWork.DailyPlans.SaveAsync(
          plan,
          userFullName,
          cancellationToken);
    }

    await _unitOfWork.CompleteAsync(cancellationToken);
  }

  private async Task<List<SelectListItem>> GetOfficers(
      MilitaryRank fromRank,
      MilitaryRank toRank,
      CancellationToken cancellationToken = default)
  {
    return (await _unitOfWork.Officers.GetAllAsync(
            x => x.MilitaryRank >= fromRank &&
                 x.MilitaryRank <= toRank &&
                 x.IsActive,
            cancellationToken: cancellationToken))
        .Select(x => new SelectListItem
        {
          Value = x.Id.ToString(),
          Text = x.FullMilitaryName()
        })
        .ToList();
  }

  public async Task<bool> ToggleHideCommitmentFromReport(int commitmentId, CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        cancellationToken: cancellationToken);

    if (commitment is null)
      return false;

    commitment.IsHiddenFromReport = !commitment.IsHiddenFromReport;

    await _unitOfWork.CompleteAsync(cancellationToken);

    return commitment.IsHiddenFromReport;
  }

  public async Task GenerateMonthDailyPlans(
      int year,
      int month,
      string username,
      CancellationToken cancellationToken = default)
  {
    var days = DateTime.DaysInMonth(year, month);

    var dutySchedules = await _unitOfWork.DutySchedules.GetAllAsync(
        x => x.DutyDate.Month == month &&
             x.DutyDate.Year == year,
        include: q => q
            .Include(x => x.SeniorOfficer)
            .Include(x => x.DutyOfficer),
        cancellationToken: cancellationToken);

    foreach (var duty in dutySchedules)
    {
      bool exists = await _unitOfWork.DailyPlans.IsExistsAsync(
          x => x.PlanDate == duty.DutyDate,
          cancellationToken);

      if (exists)
        continue;

      await _unitOfWork.DailyPlans.SaveAsync(
          new DailyPlan
          {
            PlanDate = duty.DutyDate,
            SeniorOfficerId = duty.SeniorOfficerId ?? 0,
            DutyOfficerId = duty.DutyOfficerId ?? 0
          },
          username,
          cancellationToken);
    }

    await _unitOfWork.CompleteAsync(cancellationToken);

    // Get daily plans for target month
    var dailyPlanIds = (await _unitOfWork.DailyPlans.GetAllInShortAsync(
        x => x.PlanDate.Month == month && x.PlanDate.Year == year,
        cancellationToken: cancellationToken))
        .Select(x => x.Id)
        .ToList();

    foreach (var id in dailyPlanIds)
    {
      await _commitmentService.GenerateCommitments(id, username, cancellationToken);
    }
  }

  public async Task ReloadLookupsAsync(
      DailyPlanVm vm,
      CancellationToken cancellationToken = default)
  {
    var lookupVm = await GetForEditAsync(vm.Id, cancellationToken);
    lookupVm.Adapt(vm);
  }

  public async Task<SharedCalendarVm> GetSharedCalendarVm(
      CancellationToken cancellationToken = default)
  {
    var today = DateOnly.FromDateTime(DateTime.Today);

    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => x.PlanDate == today,
        cancellationToken: cancellationToken);

    return new SharedCalendarVm
    {
      Id = plan?.Id,
      PlanDate = today,
      HasPlan = plan != null
    };
  }
}