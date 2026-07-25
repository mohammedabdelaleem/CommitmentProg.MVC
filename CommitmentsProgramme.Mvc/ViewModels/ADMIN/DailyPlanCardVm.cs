using CommitmentsProgramme.Mvc.ViewModels;

namespace CommitmentsProgramme.Mvc.ViewModels;

public class DailyPlanCardVm
{
  public int Id { get; set; }

  public DateOnly Date { get; set; } 

  public string SeniorOfficer { get; set; } = "";

  public string DutyOfficer { get; set; } = "";

  public int CommitmentsCount { get; set; }

  public int InsideCommitmentsCount { get; set; }

  public int OutsideCommitmentsCount { get; set; }

  public DashboardCommitmentVm? NextCommitment { get; set; }

  public List<DashboardCommitmentVm> Commitments { get; set; } = [];
}