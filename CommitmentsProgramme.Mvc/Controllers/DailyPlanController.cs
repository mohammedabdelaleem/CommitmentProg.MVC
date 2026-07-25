using Microsoft.AspNetCore.Authorization;

namespace CommitmentsProgramme.Mvc.Controllers;

[Authorize(Roles = DefaultRoles.DailyPlanner)]
public class DailyPlanController(
    IDailyPlanService dailyPlanService,
    IUnitOfWork unitOfWork,
    IDashboardService dashboardService,
    ICalendarService calendarService) : Controller
{
  private readonly IDailyPlanService _dailyPlanService = dailyPlanService;
  private readonly IUnitOfWork _unitOfWork = unitOfWork;
  private readonly IDashboardService _dashboardService = dashboardService;
  private readonly ICalendarService _calendarService = calendarService;


  [HttpGet]
  public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
  {
    var vm = await _dashboardService.PrepareVm(cancellationToken);

    vm.DashboardActionsPartial =
        "~/Views/DailyPlan/_DashboardActions.cshtml";

    return View(
        "~/Views/Shared/_Dashboard.cshtml",
        vm);
  }

  
  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  public async Task<IActionResult> Index(CancellationToken cancellationToken)
  {
    var request = new DailyPlanRequestVM
    {
      Date = DateOnly.FromDateTime(DateTime.Today)
    };

    var vm = await _dailyPlanService.GetDetailsAsync(
        request,
        cancellationToken);

    ViewData["CurrentPlanDate"] = vm.PlanDate;

    // ADD THESE FOR THE SWAP BUTTON
    ViewBag.CurrentPlanId = vm.Id;
    ViewBag.IsInsideFirst = vm.IsInsideFirst;

    ViewBag.ResetCalendar =
        TempData["ResetCalendar"] != null;

    return View(vm);
  }

  // ============================================================
  // DETAILS
  // ============================================================

  [HttpGet]
  public async Task<IActionResult> Details(
      DailyPlanRequestVM requestVM,
      CancellationToken cancellationToken = default)
  {
    DailyPlanDetailsVm vm;

    if (requestVM.Id > 0)
    {
      vm = await _dailyPlanService.GetDetailsAsync(requestVM, cancellationToken);
    }
    else if (requestVM.Date is not null)
    {
      vm = await _dailyPlanService.GetDetailsAsync(requestVM, cancellationToken);
      vm.PlanDate = requestVM.Date.Value;
    }
    else
    {
      // Default to today if no parameters provided
      vm = new DailyPlanDetailsVm
      {
        PlanDate = DateOnly.FromDateTime(DateTime.Today)
      };
    }

    ViewData["CurrentPlanDate"] = vm.PlanDate;

    // ADD THESE FOR THE SWAP BUTTON
    ViewBag.CurrentPlanId = vm.Id;
    ViewBag.IsInsideFirst = vm.IsInsideFirst;


    return View(vm);
  }

  // ============================================================
  // PRINT
  // ============================================================

  [HttpGet]
  public async Task<IActionResult> Print(
      DailyPlanRequestVM requestVM,
      CancellationToken cancellationToken = default)
  {
    var vm = await _dailyPlanService.GetForPrintAsync(requestVM, cancellationToken);
    return View(vm);
  }

  // ============================================================
  // CREATE / EDIT
  // ============================================================

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpGet]
  public async Task<IActionResult> Create(
      int? id,
      DateOnly? date,
      CancellationToken cancellationToken)
  {
    DailyPlanVm vm;

    if (id is not null)
    {
      vm = await _dailyPlanService.GetForEditAsync(id.Value, cancellationToken);
    }
    else if (date is not null)
    {
      var dailyPlan = await _unitOfWork.DailyPlans.GetAsync(
          x => x.PlanDate == date,
          cancellationToken: cancellationToken);

      if (dailyPlan is not null)
      {
        vm = await _dailyPlanService.GetForEditAsync(dailyPlan.Id, cancellationToken);
      }
      else
      {
        vm = await _dailyPlanService.GetForEditAsync(0, cancellationToken);
        vm.PlanDate = date.Value;
      }
    }
    else
    {
      vm = await _dailyPlanService.GetForEditAsync(0, cancellationToken);
    }

    ViewBag.CommitmentIndex = vm.Commitments?.Count ?? 0;
    ViewData["CurrentPlanDate"] = vm.PlanDate;

    return View(vm);
  }

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(
      DailyPlanVm vm,
      CancellationToken cancellationToken = default)
  {
    ViewData["CurrentPlanDate"] = vm.PlanDate;

    // Check if a plan already exists for this date
    bool exists = await _unitOfWork.DailyPlans.IsExistsAsync(
        x => x.PlanDate == vm.PlanDate &&
             x.Id != vm.Id,
        cancellationToken: cancellationToken);

    if (!ModelState.IsValid)
    {
      await _dailyPlanService.ReloadLookupsAsync(vm, cancellationToken);

      var errors = ModelState
          .Where(x => x.Value.Errors.Any())
          .SelectMany(x => x.Value.Errors.Select(e =>
              $" {e.ErrorMessage}"));

      TempData["error"] = string.Join(@" , ", errors);

      return View(vm);
    }

    if (!ModelState.IsValid)
    {
      await _dailyPlanService.ReloadLookupsAsync(vm, cancellationToken);

      //TempData["error"] = errorMesssage;
      return View(vm);
    }

    await _dailyPlanService.SaveAsync(
        vm,
        User.GetUserFullname()!,
        cancellationToken);

    TempData["success"] =
        vm.Id == 0
        ? "تم إنشاء الخطة اليومية بنجاح"
        : "تم تعديل الخطة اليومية بنجاح";

    return RedirectToAction(nameof(Details), "DailyPlan", new { date = vm.PlanDate });
  }

  // ============================================================
  // DELETE
  // ============================================================

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  public async Task<IActionResult> Delete(
      int id,
      CancellationToken cancellationToken = default)
  {
    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => x.Id == id,
        include: q => q
            .Include(x => x.Commitments)
                .ThenInclude(x => x.CommitmentBranches),
        cancellationToken: cancellationToken);

    if (plan is null)
    {
      TempData["error"] = Messages.ItemNotFound;
      return RedirectToAction(nameof(Index));
    }

    try
    {
      // Clear commitment branches
      foreach (var commitment in plan.Commitments)
      {
        commitment.CommitmentBranches.Clear();
      }

      _unitOfWork.Commitments.RemoveRange(plan.Commitments);
      _unitOfWork.DailyPlans.Remove(plan);

      var result = await _unitOfWork.CompleteAsync(cancellationToken);

      if (result > 0)
      {
        TempData["success"] = Messages.SuccessRemoveItem;
        TempData["ResetCalendar"] = true;

        return RedirectToAction(nameof(Index));
      }

      TempData["error"] = Messages.ErrorRemoveItem;
      return RedirectToAction(nameof(Index));
    }
    catch
    {
      TempData["error"] = Messages.ErrorRemoveItem;
      return RedirectToAction(nameof(Index));
    }
  }

  // ============================================================
  // TOGGLE HIDE FROM REPORT
  // ============================================================



  [HttpPost]
  public async Task<IActionResult> ToggleHideCommitmentFromReport(
      int commitmentId,
      CancellationToken cancellationToken = default)
  {
    var hidden = await _dailyPlanService.ToggleHideCommitmentFromReport(
        commitmentId,
        cancellationToken);

    return Ok(new
    {
      success = true,
      hidden
    });
  }

  // ============================================================
  // TOGGLE INSIDE FIRST
  // ============================================================

  [HttpPost]
  public async Task<IActionResult> ToggleInsideFirst(
      int planId,
      CancellationToken cancellationToken = default)
  {
    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => x.Id == planId,
        cancellationToken: cancellationToken);

    if (plan is null)
    {
      return NotFound(new { success = false, message = "الخطة غير موجودة" });
    }

    plan.IsInsideFirst = !plan.IsInsideFirst;
    await _unitOfWork.CompleteAsync(cancellationToken);

    return Ok(new
    {
      success = true,
      isInsideFirst = plan.IsInsideFirst
    });
  }
  // ============================================================
  // GENERATE MONTHLY PLANS
  // ============================================================

  public async Task<IActionResult> GenerateMonthDailyPlans(
      CancellationToken cancellationToken = default)
  {
    int month = DateTime.Now.Month;
    int year = DateTime.Now.Year;

    await _dailyPlanService.GenerateMonthDailyPlans(
        year,
        month,
        User.GetUserFullname()!,
        cancellationToken);

    TempData["success"] = "تم إنشاء خطط الشهر بنجاح";

    return RedirectToAction(nameof(Index));
  }

  // ============================================================
  // ATTENDANCE MANAGEMENT ENDPOINTS
  // ============================================================

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpPost]
  public async Task<IActionResult> UpdateAttendance(
      int commitmentId,
      string attendances,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        cancellationToken: cancellationToken);

    if (commitment is null)
    {
      return NotFound(new
      {
        success = false,
        message = "الالتزام غير موجود"
      });
    }

    commitment.Attendances = attendances ?? string.Empty;
    commitment.UpdatedDate = DateTime.UtcNow;
    commitment.UpdatedBy = User.GetUserFullname();

    await _unitOfWork.CompleteAsync(cancellationToken);

    return Ok(new
    {
      success = true,
      message = "تم تحديث الحضور بنجاح"
    });
  }

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpGet]
  public async Task<IActionResult> GetAttendances(
      int commitmentId,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        cancellationToken: cancellationToken);

    if (commitment is null)
    {
      return NotFound(new
      {
        success = false,
        message = "الالتزام غير موجود"
      });
    }

    return Ok(new
    {
      success = true,
      attendances = commitment.Attendances ?? string.Empty
    });
  }

  // ============================================================
  // BRANCH MANAGEMENT ENDPOINTS (Optional)
  // ============================================================

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpPost]
  public async Task<IActionResult> UpdateBranches(
      int commitmentId,
      List<int> branchIds,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        include: q => q
            .Include(x => x.CommitmentBranches),
        cancellationToken: cancellationToken);

    if (commitment is null)
    {
      return NotFound(new
      {
        success = false,
        message = "الالتزام غير موجود"
      });
    }

    // Clear existing branches
    commitment.CommitmentBranches.Clear();

    // Add new branches
    foreach (var branchId in branchIds ?? [])
    {
      commitment.CommitmentBranches.Add(new CommitmentBranch
      {
        BranchId = branchId
      });
    }

    commitment.UpdatedDate = DateTime.UtcNow;
    commitment.UpdatedBy = User.GetUserFullname();

    await _unitOfWork.CompleteAsync(cancellationToken);

    return Ok(new
    {
      success = true,
      message = "تم تحديث الفروع بنجاح"
    });
  }

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpGet]
  public async Task<IActionResult> GetBranches(
      int commitmentId,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        include: q => q
            .Include(x => x.CommitmentBranches)
                .ThenInclude(x => x.Branch),
        cancellationToken: cancellationToken);

    if (commitment is null)
    {
      return NotFound(new
      {
        success = false,
        message = "الالتزام غير موجود"
      });
    }

    return Ok(new
    {
      success = true,
      branchIds = commitment.CommitmentBranches
            .Select(x => x.BranchId)
            .ToList(),
      branchNames = commitment.CommitmentBranches
            .Select(x => x.Branch.Name)
            .ToList()
    });
  }



  List<string> GetAttendancesList(string attendances)
  {
    if (string.IsNullOrWhiteSpace(attendances))
      return new List<string>();

    return attendances.Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .Select(a => a.Trim())
                     .ToList();
  }
}