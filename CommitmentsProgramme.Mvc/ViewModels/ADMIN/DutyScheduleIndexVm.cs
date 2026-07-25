namespace CommitmentsProgramme.Mvc.ViewModels
{
  public class DutyScheduleIndexVm
  {
    public List<DutyScheduleVm> DutySchedules { get; set; } = [];

    public IEnumerable<SelectListItem> SeniorOfficers { get; set; } = [];

    public IEnumerable<SelectListItem> DutyOfficers { get; set; } = [];

    public IEnumerable<SelectListItem> AssistantDutyOfficers { get; set; } = [];
  }
}