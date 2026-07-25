using CommitmentsProgramme.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommitmentsProgramme.Common.Extenstions;
namespace CommitmentsProgramme.Utilities.Extensions;

public static class OfficerExtensions
{
  public static string FullMilitaryName(this Officer? officer)
  {
    if (officer is null)
      return "-";

    return $"{officer.MilitaryRank.GetDisplayName()} / {officer.Name}";
  }
}
