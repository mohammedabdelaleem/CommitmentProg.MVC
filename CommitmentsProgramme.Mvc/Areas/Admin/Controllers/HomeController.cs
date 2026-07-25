namespace CommitmentsProgramme.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class HomeController(
    IUnitOfWork unitOfWork,
    UserManager<ApplicationUser> userManager,
    IDashboardService dashboardService,
    IDutyScheduleService dutyScheduleService,
    IDailyPlanService dailyPlanService) : Controller
{

    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IDashboardService _dashboardService = dashboardService;
  private readonly IDutyScheduleService _dutyScheduleService = dutyScheduleService;
  private readonly IDailyPlanService _dailyPlanService = dailyPlanService;


  public async Task<IActionResult> Index(
            CancellationToken cancellationToken)
    {
        return View(
            await _dashboardService.PrepareVm(cancellationToken) ?? new DashboardVm());
    }



  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Search(
      DashboardSearchVm vm,
      CancellationToken cancellationToken)
  {
    var result = await _dashboardService.SearchAsync(vm, cancellationToken);

    return PartialView("_SearchResult", result);
  }

  [HttpPost]
  public async Task<IActionResult> CompleteAlert(
    int id,
    CancellationToken cancellationToken)
  {
    var alert =
        await _unitOfWork.Alerts.GetAsync(
            x => x.Id == id,
            cancellationToken: cancellationToken);

    if (alert == null)
      return NotFound();

    alert.IsDone = true;

    alert.DoneAt = DateTime.UtcNow;

    alert.DoneBy = User.GetUserFullname();

    await _unitOfWork.Alerts.SaveAsync(
        alert,
        User.GetUserFullname()!,
        cancellationToken);

    await _unitOfWork.CompleteAsync(cancellationToken);

    return Ok();
  }

    // todo: remove this service
    // for admin
    // username : admin123
    // pass : Pass@123

    // for manager
    // username : manager123
    // pass : Pass@123

    // for normal user
    // username : user123
    // pass : Pass@123


    //https://localhost:2010/Admin/home/GenerateMothDutyScheduleDailyPlan
    public async Task<IActionResult> GenerateMothDutyScheduleDailyPlan(CancellationToken cancellationToken = default)
  {
    var username = User.GetUserFullname()!;

        // current month : 7
    int month = DateTime.Now.Month;
    int year = DateTime.Now.Year;

    for(int i=1; i <= month; i++)
    {
      await _dutyScheduleService.GenerateMonthDutySchedule(year, i, username, cancellationToken);
      await _dailyPlanService.GenerateMonthDailyPlans(year, i, username, cancellationToken);
    }

    for(int i=month+1; i <= 12; i++)
    {
      await _dutyScheduleService.GenerateMonthDutySchedule(year, i, username, cancellationToken);
      await _dailyPlanService.GenerateMonthDailyPlans(year, i, username, cancellationToken);
    }
  
        return RedirectToAction(nameof(Index));
  }

  public IActionResult Error()
    {
        return View();
    }


}


