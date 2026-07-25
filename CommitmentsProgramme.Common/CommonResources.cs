using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommitmentsProgramme.Common;

public static class CommonResources
{

  public enum SearchTarget
  {
    DailyPlan = 1,
    DutySchedule = 2
  }

  public enum DutySchedulePageType
  {
    Senior,
    DutyOfficer,
    AssistantOfficer
  }

  public const int InsideUnit = 3;

}
