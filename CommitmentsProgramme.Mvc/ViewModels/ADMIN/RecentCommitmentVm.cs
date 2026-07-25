namespace CommitmentsProgramme.Mvc.ViewModels
{
    public class RecentCommitmentVm
    {
        public string Name { get; set; } = "";

        public string Branches { get; set; } = "";

        public int Priority { get; set; } 

        public int BranchesCount { get; set; }

        public DateOnly Date { get; set; }
    }
}
