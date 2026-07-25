namespace CommitmentsProgramme.Mvc.ViewModels
{
    public class SharedCalendarVm
    {
        public int? Id { get; set; }

        public DateOnly PlanDate { get; set; }

        public bool HasPlan { get; set; }

        public bool CanEdit => Id.HasValue;
    }
}
