namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class UserRoleConfigurations : IEntityTypeConfiguration<IdentityUserRole<string>>
{
  public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
  {
    builder.HasData(
    new IdentityUserRole<string>
    {
      UserId = DefaultUsers.AdminId,
      RoleId = DefaultRoles.AdminRoleId
    },
    new IdentityUserRole<string>
    {
      UserId = DefaultUsers.UserId,
      RoleId = DefaultRoles.MemberRoleId
    }
    ,
    new IdentityUserRole<string>
    {
      UserId = DefaultUsers.DailyPlannerUserId,
      RoleId = DefaultRoles.DailyPlannerRoleId
    },
    new IdentityUserRole<string>
    {
      UserId = DefaultUsers.SeniorOfficerUserId,
      RoleId = DefaultRoles.SeniorOfficerRoleId
    },
    new IdentityUserRole<string>
    {
      UserId = DefaultUsers.DutyOfficerUserId,
      RoleId = DefaultRoles.DutyOfficerRoleId
    },
    new IdentityUserRole<string>
    {
      UserId = DefaultUsers.AssistantDutyOfficerUserId,
      RoleId = DefaultRoles.AssistantOfficerRoleId
    }
    );
  }
}