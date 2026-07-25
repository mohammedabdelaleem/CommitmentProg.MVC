using CommitmentsProgramme.Common;
using CommitmentsProgramme.Mvc.ViewModels;
using Humanizer;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq.Expressions;
using static CommitmentsProgramme.Common.CommonResources;

namespace CommitmentsProgramme.Mvc.Services;

public class DashboardService(
    IUnitOfWork unitOfWork)
    : IDashboardService
{
  private readonly IUnitOfWork _unitOfWork = unitOfWork;

  public async Task<DashboardVm> PrepareVm(
      CancellationToken cancellationToken = default)
  {
    var today = DateOnly.FromDateTime(DateTime.Today);

    DashboardVm vm = new();

    #region Today Duty

    var duty = await _unitOfWork.DutySchedules.GetAsync(

        x => x.DutyDate == today,

        include: q => q
            .Include(x => x.SeniorOfficer)
            .Include(x => x.DutyOfficer)
            .Include(x => x.AssistantDutyOfficer),
        
        cancellationToken);

    vm.TodayDuty = new TodayDutyVm
    {
      Date = today,

      SeniorOfficer = duty?.SeniorOfficer?.FullMilitaryName() ?? "-",

      DutyOfficer = duty?.DutyOfficer? .FullMilitaryName() ?? "-",

      AssistantDutyOfficer =
            duty?.AssistantDutyOfficer?.FullMilitaryName() ?? "-"
    };

    #endregion
    #region Activity Log

    var activities = new List<ActivityVm>();

    await AddActivitiesAsync(
        _unitOfWork.DailyPlans,
        "خطة يومية",
        activities,
        cancellationToken);

    await AddActivitiesAsync(
        _unitOfWork.Commitments,
        "التزام",
        activities,
        cancellationToken);

    await AddActivitiesAsync(
        _unitOfWork.DutySchedules,
        "نبطشية",
        activities,
        cancellationToken);

    await AddActivitiesAsync(
        _unitOfWork.Officers,
        "ضابط",
        activities,
        cancellationToken);

    
    await AddActivitiesAsync(
        _unitOfWork.Branches,
        "فرع",
        activities,
        cancellationToken);

    await AddActivitiesAsync(
        _unitOfWork.Places,
        "مكان",
        activities,
        cancellationToken);

    await AddActivitiesAsync(
        _unitOfWork.CommitmentTypes,
        "نوع التزام",
        activities,
        cancellationToken);

    

    vm.LastActivities = activities
        .OrderByDescending(x => x.Date)
        .Take(20)
        .ToList();

    #endregion


    #region Daily Plan

    var plan = await _unitOfWork.DailyPlans.GetAsync(

        x => x.PlanDate == today,

        include: q => q
        .Include(x => x.SeniorOfficer)
        .Include(x => x.DutyOfficer)

        .Include(x => x.Commitments)
            .ThenInclude(c => c.Place)

        .Include(x => x.Commitments)
        .ThenInclude(c => c.CommitmentType),

        cancellationToken);

    if (plan is null)
    {
      plan = await _unitOfWork.DailyPlans
           .GetQueryable(include: q => q
           .Include(x => x.SeniorOfficer)
           .Include(x => x.DutyOfficer)
           .Include(x => x.Commitments))
           .OrderByDescending(x => x.PlanDate)
           .FirstOrDefaultAsync(cancellationToken);


    }


    // todo
    if (plan is not null)
    {
      vm.DailyPlan = new DailyPlanCardVm
      {
        Id = plan.Id,

        Date = plan.PlanDate,

        SeniorOfficer = plan.SeniorOfficer.FullMilitaryName(),

        DutyOfficer = plan.DutyOfficer.FullMilitaryName(),

        CommitmentsCount = plan.Commitments.Count,

        InsideCommitmentsCount =
        plan.Commitments.Count(x => x.CommitmentTypeId == InsideUnit),

        OutsideCommitmentsCount =
        plan.Commitments.Count(x => x.CommitmentTypeId != InsideUnit),

        Commitments = plan.Commitments

        .OrderBy(x => x.Time)

        .Select(x => new DashboardCommitmentVm
        {
          Id = x.Id,

          Time = x.Time,

          Name = x.Name,

          Place = x.Place.Name,

          CommitmentType = x.CommitmentType.Name,

          Priority = x.Priority,

          IsInsideUnit = (x.CommitmentTypeId == InsideUnit)
        })

        .ToList()
      };
    }

    #endregion

    #region Commitment Summary

    var commitments = await _unitOfWork.Commitments.GetAllAsync(

        predicate: x =>
            x.DailyPlan.PlanDate == today,

        include: q => q
            .Include(x => x.DailyPlan),

        cancellationToken: cancellationToken);

    #endregion

    #region Upcoming Duties

    vm.UpcomingDuties =

        (await _unitOfWork.DutySchedules.GetAllAsync(

            x => x.DutyDate > today,

            include: q => q
                .Include(x => x.SeniorOfficer)
                .Include(x => x.DutyOfficer)
                .Include(x => x.AssistantDutyOfficer),

            size: 7,

            orderByExpression: x => x.DutyDate,

            cancellationToken: cancellationToken))

        .Select(x => new UpcomingDutyVm
        {
          Id = x.Id,

          Date = x.DutyDate,

          SeniorOfficer =
                x.SeniorOfficer?.FullMilitaryName() ?? "-",

          DutyOfficer =
                x.DutyOfficer?.FullMilitaryName() ?? "-",

          AssistantDutyOfficer =
                x.AssistantDutyOfficer?.FullMilitaryName() ?? "-"
        })

        .ToList();

    #endregion

    #region Search Lookup

    vm.Search.Officers =

        (await _unitOfWork.Officers.GetAllInShortAsync(
            cancellationToken: cancellationToken))

        .Select(x => new SelectListItem
        {
          Value = x.Id.ToString(),

          Text = x.Name
        });

    #endregion

    #region Alerts

    vm.Alerts =
    (
    await _unitOfWork.Alerts.GetAllAsync(

    x => x.AlertDate == today &&
    !x.IsDone,

    orderByExpression: x => x.Priority,

    order: OrderBy.Descending,

    cancellationToken: cancellationToken)

    )

    .Select(x => new AlertVm
    {
      Id = x.Id,

      Title = x.Title,

      Description = x.Description,

      Priority = x.Priority,

      Date = x.AlertDate

    }).ToList();

    #endregion



    return vm;
  }


  public async Task<List<DashboardSearchResultVm>> SearchAsync(
    DashboardSearchVm vm,
    CancellationToken cancellationToken = default)
  {
    if (vm.SearchType == "DailyPlan")
    {
      var query = _unitOfWork.DailyPlans.GetQueryable(
          include: q => q
              .Include(x => x.SeniorOfficer)
              .Include(x => x.DutyOfficer)
              .Include(x => x.Commitments));

      if (vm.Date.HasValue)
        query = query.Where(x => x.PlanDate == vm.Date);

      if (vm.FromDate.HasValue)
        query = query.Where(x => x.PlanDate >= vm.FromDate);

      if (vm.ToDate.HasValue)
        query = query.Where(x => x.PlanDate <= vm.ToDate);

      return await query
          .OrderByDescending(x => x.PlanDate)
          .Take(20)
          .Select(x => new DashboardSearchResultVm
          {
            Id = x.Id,

            Type = "خطة يومية",

            Date = x.PlanDate,

            SeniorOfficer = x.SeniorOfficer.FullMilitaryName(),

            DutyOfficer = x.DutyOfficer.FullMilitaryName(),

            CommitmentsCount = x.Commitments.Count,

            DetailsUrl = $"/Admin/DailyPlan/Details/{x.Id}",

            PrintUrl = $"/Admin/DailyPlan/Print/{x.Id}"
          })
          .ToListAsync(cancellationToken);
    }


    var dutyQuery = _unitOfWork.DutySchedules.GetQueryable(

        include: q => q
            .Include(x => x.SeniorOfficer)
            .Include(x => x.DutyOfficer));

    if (vm.Date.HasValue)
      dutyQuery = dutyQuery.Where(x => x.DutyDate == vm.Date);

    if (vm.FromDate.HasValue)
      dutyQuery = dutyQuery.Where(x => x.DutyDate >= vm.FromDate);

    if (vm.ToDate.HasValue)
      dutyQuery = dutyQuery.Where(x => x.DutyDate <= vm.ToDate);

    if (vm.OfficerId.HasValue)
    {
      dutyQuery = dutyQuery.Where(x =>
          x.SeniorOfficerId == vm.OfficerId ||
          x.DutyOfficerId == vm.OfficerId ||
          x.AssistantDutyOfficerId == vm.OfficerId);
    }

    return await dutyQuery

        .OrderBy(x => x.DutyDate)

        .Take(20)

        .Select(x => new DashboardSearchResultVm
        {
          Id = x.Id,

          Type = "نبطشية",

          Date = x.DutyDate,

          SeniorOfficer = x.SeniorOfficer.FullMilitaryName(),

          DutyOfficer = x.DutyOfficer.FullMilitaryName(),

          DetailsUrl = $"/Admin/DutySchedule/Details/{x.Id}",

          PrintUrl = $"/Admin/DutySchedule/Print/{x.Id}"
        })

        .ToListAsync(cancellationToken);
  }


  private ActivityVm BuildActivity(
    string entityName,
    string createdBy,
    DateTime createdDate,
    string? updatedBy,
    DateTime? updatedDate)
  {
    if (updatedDate.HasValue)
    {
      return new ActivityVm
      {
        UserName = updatedBy ?? "غير معروف",
        Action = "قام بتعديل",
        EntityName = entityName,
        Date = updatedDate.Value,
        Icon = "bi-pencil-square",
        Color = "warning"
      };
    }

    return new ActivityVm
    {
      UserName = createdBy,
      Action = "قام بإضافة",
      EntityName = entityName,
      Date = createdDate,
      Icon = "bi-plus-circle-fill",
      Color = "success"
    };
  }

  private async Task AddActivitiesAsync<T>(
      IGenericRepository<T> repository,
      string entityName,
      List<ActivityVm> activities,
      CancellationToken cancellationToken)
      where T : BaseEntity
  {
    var items = await repository.GetAllAsync(
        size: 10,
        orderByExpression: x => x.CreatedDate,
        order: OrderBy.Descending,
        cancellationToken: cancellationToken);

    activities.AddRange(items.Select(x =>
        BuildActivity(
            entityName,
            x.CreatedBy,
            x.CreatedDate,
            x.UpdatedBy,
            x.UpdatedDate)));
  }


  public async Task GenerateMonthDutySchedule(
     int year,
     int month,
     CancellationToken cancellationToken = default)
  {
    var days = DateTime.DaysInMonth(year, month);

    var seniorOfficers = (await _unitOfWork.Officers.GetAllInShortAsync(
        x => x.MilitaryRank >= MilitaryRank.Aqid &&
             x.MilitaryRank <= MilitaryRank.Raqeeb,
        cancellationToken: cancellationToken))
        .ToList();

    var dutyOfficers = (await _unitOfWork.Officers.GetAllInShortAsync(
         x => x.MilitaryRank >= MilitaryRank.Aqid &&
             x.MilitaryRank <= MilitaryRank.Raqeeb,
        cancellationToken: cancellationToken))
        .ToList();

    var assistantDutyOfficers = (await _unitOfWork.Officers.GetAllInShortAsync(
         x => x.MilitaryRank >= MilitaryRank.Aqid &&
             x.MilitaryRank <= MilitaryRank.Raqeeb,
        cancellationToken: cancellationToken))
        .ToList();

    if (!seniorOfficers.Any()
        || !dutyOfficers.Any()
        || !assistantDutyOfficers.Any())
    {
      throw new Exception("لا يوجد عدد كاف من الضباط لإنشاء النبطشيات.");
    }

    for (int day = 1; day <= days; day++)
    {
      var date = new DateOnly(year, month, day);

      bool exists = await _unitOfWork.DutySchedules.IsExistsAsync(
          x => x.DutyDate == date,
          cancellationToken);

      if (exists)
        continue;

      var schedule = new DutySchedule
      {
        DutyDate = date,

        SeniorOfficerId =
              seniorOfficers[(day - 1) % seniorOfficers.Count].Id,

        DutyOfficerId =
              dutyOfficers[(day - 1) % dutyOfficers.Count].Id,

        AssistantDutyOfficerId =
              assistantDutyOfficers[(day - 1) % assistantDutyOfficers.Count].Id
      };

      await _unitOfWork.DutySchedules.SaveAsync(
          schedule,
          "AdminUser",
          cancellationToken);
    }

    await _unitOfWork.CompleteAsync(cancellationToken);
  }



  public async Task<SearchVm> GetSearchVm(
    CancellationToken cancellationToken = default)
  {
    SearchVm vm = new();

    vm.Target = SearchTarget.DailyPlan;

    vm.Date = DateOnly.FromDateTime(DateTime.Today);

    vm.Officers = (await unitOfWork.Officers
        .GetAllInShortAsync(cancellationToken: cancellationToken))
        .Select(x => new SelectListItem
        {
          Value = x.Id.ToString(),
          Text = x.Name
        });

    return vm;
  }

  public async Task<SearchResultManagerVm> SearchManagerAsync(
    SearchVm vm,
    CancellationToken cancellationToken = default)
  {
    SearchResultManagerVm result = new();

    if (vm.Target == SearchTarget.DailyPlan)
    {
      await SearchDailyPlans(vm, result, cancellationToken);
    }
    else
    {
      await SearchDutySchedules(vm, result, cancellationToken);
    }

    result.HasResult =
        result.DailyPlans.Any() ||
        result.DutySchedules.Any();

    return result;
  }


  private async Task SearchDailyPlans(
    SearchVm vm,
    SearchResultManagerVm result,
    CancellationToken cancellationToken)
  {
    Expression<Func<DailyPlan, bool>> predicate = x => true;

    if (vm.Date.HasValue)
    {
      predicate = x => x.PlanDate == vm.Date.Value;
    }
    else if (vm.FromDate.HasValue && vm.ToDate.HasValue)
    {
      predicate = x =>
          x.PlanDate >= vm.FromDate &&
          x.PlanDate <= vm.ToDate;
    }

    var plans =
        await unitOfWork.DailyPlans.GetAllAsync(

        predicate,

        include: q => q
            .Include(x => x.SeniorOfficer)
            .Include(x => x.DutyOfficer)
            .Include(x => x.Commitments),

        orderByExpression: x => x.PlanDate,

        cancellationToken: cancellationToken);

    result.DailyPlans = plans.Select(x => new DailyPlanSearchVm
    {
      Id = x.Id,

      Date = x.PlanDate,

      SeniorOfficer = x.SeniorOfficer.FullMilitaryName(),

      DutyOfficer = x.DutyOfficer.FullMilitaryName(),

      CommitmentsCount = x.Commitments.Count

    }).ToList();
  }

  private async Task SearchDutySchedules(
    SearchVm vm,
    SearchResultManagerVm result,
    CancellationToken cancellationToken)
  {
    Expression<Func<DutySchedule, bool>> predicate = x => true;

    IQueryable<DutySchedule> query =
      _unitOfWork.DutySchedules.GetQueryable();

    if (vm.Date.HasValue)
    {
      query = query.Where(x => x.DutyDate == vm.Date);
    }

    if (vm.FromDate.HasValue && vm.ToDate.HasValue)
    {
      query = query.Where(x =>
          x.DutyDate >= vm.FromDate &&
          x.DutyDate <= vm.ToDate);
    }

    if (vm.OfficerId.HasValue)
    {
      query = query.Where(x =>
          x.SeniorOfficerId == vm.OfficerId ||
          x.DutyOfficerId == vm.OfficerId ||
          x.AssistantDutyOfficerId == vm.OfficerId);
    }

    var duties =
        await unitOfWork.DutySchedules.GetAllAsync(

        predicate,

        include: q => q
            .Include(x => x.SeniorOfficer)
            .Include(x => x.DutyOfficer)
            .Include(x => x.AssistantDutyOfficer),

        orderByExpression: x => x.DutyDate,

        cancellationToken: cancellationToken);

    result.DutySchedules =
        duties.Select(x => new DutyScheduleSearchVm
        {
          Id = x.Id,

          Date = x.DutyDate,

          SeniorOfficer = x.SeniorOfficer.FullMilitaryName(),

          DutyOfficer = x.DutyOfficer.FullMilitaryName(),

          AssistantOfficer =
                x.AssistantDutyOfficer.FullMilitaryName()

        }).ToList();
  }

  
}