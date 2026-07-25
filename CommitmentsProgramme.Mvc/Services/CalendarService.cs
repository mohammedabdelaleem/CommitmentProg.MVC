using System.Globalization;

namespace CommitmentsProgramme.Mvc.Services;

public class CalendarService(IUnitOfWork unitOfWork) : ICalendarService
{
  private readonly IUnitOfWork _unitOfWork = unitOfWork;

  public async Task<CalendarVm> PrepareVm(
         int? month,
         int? year,
         CancellationToken cancellationToken = default)
  {
    month ??= DateTime.Today.Month;
    year ??= DateTime.Today.Year;


    var vm = new CalendarVm
    {
      Month = month.Value,

      Year = year.Value,

      Years = Enumerable
            .Range(year.Value - 5, 11)
            .Select(x => new SelectListItem
            {
              Value = x.ToString(),
              Text = x.ToString()
            })
    };

    var culture = new CultureInfo("ar-EG");

    vm.Months = Enumerable.Range(1, 12)
        .Select(m => new SelectListItem
        {
          Value = m.ToString(),
          Text = culture.DateTimeFormat.GetMonthName(m)
        })
        .ToList(); ;

    return vm;


  }

  public async Task<List<CalendarEventVm>> GetEvents(
      int? month,
      int? year,
      CancellationToken cancellationToken = default)
  {
    month ??= DateTime.Today.Month;
    year ??= DateTime.Today.Year;

    var plans = await _unitOfWork.DailyPlans.GetAllAsync(

        x => x.PlanDate.Month == month
          && x.PlanDate.Year == year,

        cancellationToken: cancellationToken);

    return plans.Select(x => new CalendarEventVm
    {
      Id = x.Id,

      Date = x.PlanDate,

      Color = "#4169E1"

    }).ToList();
  }
}
