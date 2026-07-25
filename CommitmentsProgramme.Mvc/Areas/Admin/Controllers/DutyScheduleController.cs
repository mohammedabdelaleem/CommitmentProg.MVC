namespace CommitmentsProgramme.Mvc.Areas.Admin.Controllers
{
    [Area(DefaultRoles.Admin)]
  [Authorize(Roles = DefaultRoles.Admin)]
  public class DutyScheduleController(
    IUnitOfWork unitOfWork,
    IDutyScheduleService dutyScheduleService)
    : Controller
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IDutyScheduleService _dutyScheduleService = dutyScheduleService;

        public async Task<IActionResult> Index(
                  CancellationToken cancellationToken)
        {
            return View(
                await _dutyScheduleService.PrepareIndexVm(cancellationToken));
        }

    [HttpGet]
    public async Task<IActionResult> Details(
    int id,
    CancellationToken cancellationToken)
    {
      var duty = await _unitOfWork.DutySchedules.GetAsync(

          x => x.Id == id,

          include: q => q
              .Include(x => x.SeniorOfficer)
              .Include(x => x.DutyOfficer)
              .Include(x => x.AssistantDutyOfficer),

          cancellationToken);

      if (duty is null)
        return NotFound();

      var vm = duty.Adapt<DutyScheduleVm>();

      return View(vm);
    }


    [HttpGet]
    public async Task<IActionResult> CreateEdit(
 int? id,
 CancellationToken cancellationToken)
    {
      return PartialView(
          "_CreateEdit",
          await _dutyScheduleService.PrepareVm(id, cancellationToken));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(
    DutyScheduleVm vm,
    CancellationToken cancellationToken)
    {
      if (!ModelState.IsValid)
      {
        vm = await _dutyScheduleService.PrepareVm(vm, cancellationToken);
        return PartialView("_CreateEdit", vm);
      }

      var result = await _dutyScheduleService.SaveAsync(
        vm,
        User,
        User.GetUserFullname()!,
        ModelState,
        cancellationToken);



      if (!result)
      {
        vm = await _dutyScheduleService.PrepareVm(vm, cancellationToken);
        return PartialView("_CreateEdit", vm);
      }

      TempData["success"] = vm.Id == 0
          ? "تم إضافة النبطشية بنجاح."
          : "تم تعديل النبطشية بنجاح.";

      return RedirectToAction(nameof(Index));
    }
  }
}