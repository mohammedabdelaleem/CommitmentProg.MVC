using Microsoft.AspNetCore.Authorization;

namespace CommitmentsProgramme.Mvc.Controllers;

[Authorize]
public class HomeController : Controller
{
  public IActionResult Index()
  {
    if (User.IsInRole(DefaultRoles.DailyPlanner))
      return RedirectToAction("Index", "DailyPlan");

    if (User.IsInRole(DefaultRoles.Admin))
      return RedirectToAction("Index", "Home", new { area = SharedData.Areas.Admin });

    //if (User.IsInRole(DefaultRoles.SeniorOfficer))
    //  return RedirectToAction("Dashboard", "SeniorDuty");

    //if (User.IsInRole(DefaultRoles.DutyOfficer))
    //  return RedirectToAction("Dashboard", "DutyOfficerDuty");

    //if (User.IsInRole(DefaultRoles.AssistantOfficer))
    //  return RedirectToAction("Dashboard", "AssistantDuty");

    return RedirectToAction("AccessDenied", "Auth", new { area = "" });
  }
}