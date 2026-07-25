using CommitmentsProgramme.Application.Interfaces;

namespace CommitmentsProgramme.Infrastructure.Repository;

public class AlertRepository : GenericRepository<Alert>, IAlertRepository
{
  private readonly AppDbContext _context;

  public AlertRepository(AppDbContext context) : base(context)
  {
	this._context = context;
  }

  // custome for this service 



}


