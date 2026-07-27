using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommitmentsProgramme.Domain.Entities;

public class DraftInfo
{
  public int? PlanId { get; set; }
  public DateOnly? PlanDate { get; set; }
  public DateTime Timestamp { get; set; }
  public int CommitmentCount { get; set; }
}