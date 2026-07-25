using Microsoft.AspNetCore.Authorization;

namespace CommitmentsProgramme.Mvc.Controllers;

[Authorize]
public class CalendarController(ICalendarService calendarService) : Controller
{
  private readonly ICalendarService _calendarService = calendarService;
  public async Task<IActionResult> Mini(
         int? month,
         int? year,
         CancellationToken cancellationToken)
  {
    var vm = await _calendarService.PrepareVm(
            month,
            year,
            cancellationToken);
    return PartialView("_MiniCalendar",
        vm);
  }

  // todo : after debugging why this endpoint called twice , first with the actual month second with the ( month - 1)
  public async Task<IActionResult> Events(
      int? month,
      int? year,
      CancellationToken cancellationToken)
  {
    var events = await _calendarService.GetEvents(
        month,
        year,
        cancellationToken);

    return Json(events.Select(x => new
    {
      id = x.Id,
      start = x.Date.ToString("yyyy-MM-dd")
    }));
  }
}
