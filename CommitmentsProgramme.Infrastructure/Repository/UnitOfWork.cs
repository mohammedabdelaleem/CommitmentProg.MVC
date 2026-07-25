namespace CommitmentsProgramme.Infrastructure.Repository;

public class UnitOfWork : IUnitOfWork
{
	private readonly AppDbContext context;

	public IDailyPlanRepository DailyPlans { get; set; }
	public IBranchRepository Branches { get; set; }
	public ICommitmentRepository Commitments { get; set; }
	public ICommitmentTypeRepository CommitmentTypes { get; set; }
	public IOfficerRepository Officers { get; set; }
	public IRankRepository Ranks { get; set; }
	public IPlaceRepository Places { get; set; }
	public IDutyScheduleRepository DutySchedules { get; set; }
	public IAlertRepository Alerts { get; set; }
	

    public UnitOfWork(AppDbContext context)
	{
		this.context = context;

		DailyPlans = new DailyPlanRepository(context);
		Branches = new BranchRepository(context);
		Commitments = new CommitmentRepository(context);
		CommitmentTypes = new CommitmentTypeRepository(context);
		Officers = new OfficerRepository(context);
		Ranks = new RankRepository(context);
        Places = new PlaceRepository(context);
        DutySchedules = new DutyScheduleRepository(context);
    Alerts = new AlertRepository(context);
		
    }
    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
	{
		return await context.SaveChangesAsync(cancellationToken);
	}

	public void Dispose()
	{
		context.Dispose();
	}

}


