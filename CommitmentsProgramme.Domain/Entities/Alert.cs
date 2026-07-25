using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommitmentsProgramme.Domain.Entities;

public class Alert : BaseEntity
{
  public DateOnly AlertDate { get; set; }

  [MaxLength(250)]
  public string Title { get; set; } = string.Empty;

  [MaxLength(1000)]
  public string? Description { get; set; }

  public bool IsDone { get; set; }

  public DateTime? DoneAt { get; set; }

  public string? DoneBy { get; set; }

  public AlertPriority Priority { get; set; }
}