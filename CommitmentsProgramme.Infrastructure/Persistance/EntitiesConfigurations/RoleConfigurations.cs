
namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class RoleConfigurations : IEntityTypeConfiguration<ApplicationRole>
{
	public void Configure(EntityTypeBuilder<ApplicationRole> builder)
	{

		builder.HasData(
		[
		new ApplicationRole {
				Id = DefaultRoles.AdminRoleId,
				Name = DefaultRoles.Admin,
				DisplayName = DefaultRoles.AdminDisplayName,
				NormalizedName = DefaultRoles.Admin.ToUpper(),
				ConcurrencyStamp = DefaultRoles.AdminConcurrencyStamp,CreatedAt = new DateTime(2026,12,10)
			},
			new ApplicationRole {
				Id = DefaultRoles.MemberRoleId,
				Name = DefaultRoles.Member,
                DisplayName = DefaultRoles.MemberDisplayName,
                NormalizedName = DefaultRoles.Member.ToUpper(),
				ConcurrencyStamp = DefaultRoles.MemberConcurrencyStamp,
				IsDefault = true,CreatedAt = new DateTime(2026,12,10)
			},

			new ApplicationRole {
				Id = DefaultRoles.DailyPlannerRoleId,
				Name = DefaultRoles.DailyPlanner,
                DisplayName = DefaultRoles.DailyPlannerDisplayName,
                NormalizedName = DefaultRoles.DailyPlanner.ToUpper(),
				ConcurrencyStamp = DefaultRoles.DailyPlannerConcurrencyStamp,
				IsDefault = false,
			    CreatedAt = new DateTime(2026,12,10)
			},

			new ApplicationRole {
				Id = DefaultRoles.SeniorOfficerRoleId ,
				Name = DefaultRoles.SeniorOfficer,
                DisplayName = DefaultRoles.SeniorOfficerDisplayName,
                NormalizedName = DefaultRoles.SeniorOfficer.ToUpper(),
				ConcurrencyStamp = DefaultRoles.SeniorOfficerConcurrencyStamp,
				IsDefault = false,
			  CreatedAt = new DateTime(2026,12,10)
			},


			new ApplicationRole {
				Id = DefaultRoles.DutyOfficerRoleId,
				Name = DefaultRoles.DutyOfficer,
                DisplayName = DefaultRoles.DutyOfficerDisplayName,
                NormalizedName = DefaultRoles.DutyOfficer.ToUpper(),
				ConcurrencyStamp = DefaultRoles.DutyOfficerConcurrencyStamp,
				IsDefault = false,
			  CreatedAt = new DateTime(2026,12,10)
			},


			new ApplicationRole {
				Id = DefaultRoles.AssistantOfficerRoleId,
				Name = DefaultRoles.AssistantOfficer,
                DisplayName = DefaultRoles.AssistantOfficerDisplayName,
                NormalizedName = DefaultRoles.AssistantOfficer.ToUpper(),
				ConcurrencyStamp = DefaultRoles.AssistantOfficerConcurrencyStamp,
				IsDefault = false,
			  CreatedAt = new DateTime(2026,12,10)
			}
		]
		);

	}


}


