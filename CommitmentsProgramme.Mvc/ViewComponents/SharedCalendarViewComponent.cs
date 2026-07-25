namespace CommitmentsProgramme.Mvc.ViewComponents
{
  public class SharedCalendarViewComponent(IDailyPlanService dailyPlanService) : ViewComponent
  {
    private readonly IDailyPlanService _dailyPlanService = dailyPlanService;

    public async Task<IViewComponentResult> InvokeAsync(
        DateOnly? date = null,
        CancellationToken cancellationToken = default)
    {
      if (!date.HasValue || date.Value == default)
      {
        date = DateOnly.FromDateTime(DateTime.Today);
      }

      var vm = await _dailyPlanService.GetSharedCalendarVm(
          date,
          cancellationToken);

      return View(vm);
    }
  }
}
