namespace CommitmentsProgramme.Mvc.Services;

public interface ICommitmentService
{
Task GenerateCommitments(
    int dailyPlanId,
    string username,
    CancellationToken cancellationToken = default);
}
