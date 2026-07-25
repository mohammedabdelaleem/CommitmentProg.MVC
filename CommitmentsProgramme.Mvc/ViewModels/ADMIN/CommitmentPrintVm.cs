namespace CommitmentsProgramme.Mvc.ViewModels
{
    public class CommitmentPrintVm
    {
    public int Priority { get; set; }
    public string Name { get; set; }

        public string PlaceName { get; set; }

        public TimeOnly? Time { get; set; }

        public List<string> Branches { get; set; } = [];

        public string Attendances { get; set; } 
    }
}
