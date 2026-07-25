using CommitmentsProgramme.Application.Interfaces;

namespace CommitmentsProgramme.Infrastructure.Repository;

public class DutyScheduleRepository : GenericRepository<DutySchedule>, IDutyScheduleRepository
{
  private readonly AppDbContext _context;

  public DutyScheduleRepository(AppDbContext context) : base(context)
  {
	this._context = context;
  }

  // custome for this service 

}


