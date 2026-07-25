namespace CommitmentsProgramme.Mvc.Mapping;

public class MappingConfigurations : IRegister
{
  public void Register(TypeAdapterConfig config)
  {


    config.NewConfig<UpdateProfileVM, ApplicationUser>()
    .Ignore(nameof(ApplicationUser.Email));

    //TypeAdapterConfig<DailyPlan, DailyPlanEditVm>
    //.NewConfig();

    TypeAdapterConfig<Commitment, CommitmentVm>
        .NewConfig()
        .Map(d => d.BranchIds,
            s => s.CommitmentBranches.Select(x => x.BranchId))
        
        .Map(d => d.BranchNames,
            s => s.CommitmentBranches.Select(x => x.Branch.Name));


    TypeAdapterConfig<DutySchedule, DutyScheduleVm>
    .NewConfig()
    .Map(dest => dest.SeniorOfficerName,
         src => src.SeniorOfficer != null ? src.SeniorOfficer.Name : "")

    .Map(dest => dest.DutyOfficerName,
         src => src.DutyOfficer != null ? src.DutyOfficer.Name : "")

    .Map(dest => dest.AssistantDutyOfficerName,
         src => src.AssistantDutyOfficer != null ? src.AssistantDutyOfficer.Name : "");
  }
}

