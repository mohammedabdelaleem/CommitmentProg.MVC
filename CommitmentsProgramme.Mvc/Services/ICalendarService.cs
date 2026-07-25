namespace CommitmentsProgramme.Mvc.Services;

public interface ICalendarService
{
  Task<CalendarVm> PrepareVm(
       int? month = null,
       int? year = null,
       CancellationToken cancellationToken = default);

  Task<List<CalendarEventVm>> GetEvents(
      int? month,
      int? year,
      CancellationToken cancellationToken = default);
}