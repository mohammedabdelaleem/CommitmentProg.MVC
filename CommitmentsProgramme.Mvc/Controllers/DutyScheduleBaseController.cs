using static CommitmentsProgramme.Common.CommonResources;

namespace CommitmentsProgramme.Mvc.Controllers;


public abstract class DutyScheduleBaseController(
    IDutyScheduleService service) : Controller
{
  protected readonly IDutyScheduleService _service = service;
  protected abstract DutySchedulePageType PageType { get; }
  protected abstract string SuccessMessage { get; }

  [HttpGet]
  public virtual async Task<IActionResult> Index(
      CancellationToken cancellationToken)
  {
    var vm = await _service.PrepareIndexVm(cancellationToken);
    ViewBag.PageType = PageType;

    return View("~/Views/Shared/Index.cshtml", vm);
  }

  [HttpGet]
  public virtual async Task<IActionResult> Edit(
      int id,
      CancellationToken cancellationToken)
  {
    var vm = await _service.PrepareVm(id, cancellationToken);

    return View("~/Views/Shared/Edit.cshtml", vm);
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public virtual async Task<IActionResult> Edit(
      DutyScheduleVm vm,
      CancellationToken cancellationToken)
  {
    if (!ModelState.IsValid)
    {
      vm = await _service.PrepareVm(vm, cancellationToken);

      return View("~/Views/Shared/Edit.cshtml", vm);
    }

    bool result = await _service.SaveAsync(
        vm,
        User,
        User.GetUserFullname()!,
        ModelState,
        cancellationToken);

    if (!result)
    {
      vm = await _service.PrepareVm(vm, cancellationToken);

      return View("~/Views/Shared/Edit.cshtml", vm);
    }

    TempData[result ? "success" : "error"] =
        result
            ? SuccessMessage
            : "تعذر تحديث البيانات.";

    return RedirectToAction(nameof(Index));
  }
}