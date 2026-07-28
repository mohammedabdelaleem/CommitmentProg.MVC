using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommitmentsProgramme.Utilities.Extensions;

public static class TimeExtensions
{
  public static string ToTimeString(this TimeOnly? time)
  {
    return time.HasValue ? time.Value.ToString("HH:mm") : null;
  }

  public static TimeOnly? ToTimeOnly(this string timeStr)
  {
    if (string.IsNullOrEmpty(timeStr))
      return null;

    // Try parsing with seconds (HH:mm:ss)
    if (TimeOnly.TryParse(timeStr, out var parsedTime))
      return parsedTime;

    // Try parsing without seconds (HH:mm)
    if (TimeOnly.TryParseExact(timeStr, "HH:mm", null, System.Globalization.DateTimeStyles.None, out var parsedTimeNoSeconds))
      return parsedTimeNoSeconds;

    return null;
  }
}
