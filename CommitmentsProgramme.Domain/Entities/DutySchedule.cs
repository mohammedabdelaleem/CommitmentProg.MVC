using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CommitmentsProgramme.Domain.Entities
{
   public partial class DutySchedule : BaseEntity
  {
    public DateOnly DutyDate { get; set; }

       
        public int? SeniorOfficerId { get; set; }
        public Officer? SeniorOfficer { get; set; }

        public int? DutyOfficerId { get; set; }
        public Officer? DutyOfficer { get; set; }

        public int? AssistantDutyOfficerId { get; set; }
        public Officer? AssistantDutyOfficer { get; set; }

        public bool IsDeleted { get; set; }
    }

  public partial class DutySchedule : BaseEntity, IActivityEntity
  {
    public string ActivityTitle => $"نبطشية {DutyDate:dd/MM/yyyy}";
  }
}
