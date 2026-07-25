
namespace CommitmentsProgramme.Infrastructure.Persistance.EntitiesConfigurations;

public class ApplicationUserConfigurations : IEntityTypeConfiguration<ApplicationUser>
{
  public void Configure(EntityTypeBuilder<ApplicationUser> builder)
  {
    builder.HasData(new ApplicationUser
    {
      Id = DefaultUsers.AdminId,
      FullName = DefaultUsers.AdminName,
      Email = DefaultUsers.AdminEmail,
      NormalizedEmail = DefaultUsers.AdminEmail.ToUpper(),
      UserName = DefaultUsers.AdminUsername,
      NormalizedUserName = DefaultUsers.AdminUsername.ToUpper(),
      ConcurrencyStamp = DefaultUsers.AdminConcurrencyStamp,
      SecurityStamp = DefaultUsers.AdminSecurityStamp,
      EmailConfirmed = true, // don't forget this , We don't need default admin to sign in
      PasswordHash = DefaultUsers.AdminPasswordHash,
      PhoneNumber = DefaultUsers.AdminPhoneNumber,
      CreatedAt = new DateTime(2026, 12, 10)
    },
    new ApplicationUser
    {
      Id = DefaultUsers.UserId,
      FullName = DefaultUsers.UserName,
      Email = DefaultUsers.UserEmail,
      NormalizedEmail = DefaultUsers.UserEmail.ToUpper(),
      UserName = DefaultUsers.User_Username,
      NormalizedUserName = DefaultUsers.User_Username.ToUpper(),
      ConcurrencyStamp = DefaultUsers.UserConcurrencyStamp,
      SecurityStamp = DefaultUsers.UserSecurityStamp,
      EmailConfirmed = true,
      PasswordHash = DefaultUsers.UserPasswordHash,
      PhoneNumber = DefaultUsers.UserPhoneNumber,
      CreatedAt = new DateTime(2026, 12, 10)
    },
    new ApplicationUser
    {
      Id = DefaultUsers.DummyUserId,
      FullName = DefaultUsers.DummyUserName,
      Email = DefaultUsers.DummyUserEmail,
      NormalizedEmail = DefaultUsers.DummyUserEmail.ToUpper(),
      UserName = DefaultUsers.DummyUsername,
      NormalizedUserName = DefaultUsers.DummyUsername.ToUpper(),
      ConcurrencyStamp = DefaultUsers.DummyUserConcurrencyStamp,
      SecurityStamp = DefaultUsers.DummyUserSecurityStamp,
      EmailConfirmed = true,
      PasswordHash = DefaultUsers.DummyUserPasswordHash,
      PhoneNumber = DefaultUsers.DummyUserPhoneNumber,
      CreatedAt = new DateTime(2026, 12, 10)
    },
    new ApplicationUser
    {
      Id = DefaultUsers.DailyPlannerUserId,
      FullName = DefaultUsers.DailyPlannerUserName,
      Email = DefaultUsers.DailyPlannerEmail,
      NormalizedEmail = DefaultUsers.DailyPlannerEmail.ToUpper(),
      UserName = DefaultUsers.DailyPlannerUsername,
      NormalizedUserName = DefaultUsers.DailyPlannerUsername.ToUpper(),
      ConcurrencyStamp = DefaultUsers.DailyPlannerUserConcurrencyStamp,
      SecurityStamp = DefaultUsers.DailyPlannerUserSecurityStamp,
      EmailConfirmed = true,
      PasswordHash = DefaultUsers.DailyPlannerUserPasswordHash,
      PhoneNumber = DefaultUsers.DailyPlannerUserPhoneNumber,
      CreatedAt = new DateTime(2026, 12, 10)
    },
new ApplicationUser
{
  Id = DefaultUsers.SeniorOfficerUserId,
  FullName = DefaultUsers.SeniorOfficerUserName,
  Email = DefaultUsers.SeniorOfficerEmail,
  NormalizedEmail = DefaultUsers.SeniorOfficerEmail.ToUpper(),
  UserName = DefaultUsers.SeniorOfficerUsername,
  NormalizedUserName = DefaultUsers.SeniorOfficerUsername.ToUpper(),
  ConcurrencyStamp = DefaultUsers.SeniorOfficerUserConcurrencyStamp,
  SecurityStamp = DefaultUsers.SeniorOfficerUserSecurityStamp,
  EmailConfirmed = true,
  PasswordHash = DefaultUsers.SeniorOfficerUserPasswordHash,
  PhoneNumber = DefaultUsers.SeniorOfficerUserPhoneNumber,
  CreatedAt = new DateTime(2026, 12, 10)
},
new ApplicationUser
{
  Id = DefaultUsers.DutyOfficerUserId,
  FullName = DefaultUsers.DutyOfficerUserName,
  Email = DefaultUsers.DutyOfficerEmail,
  NormalizedEmail = DefaultUsers.DutyOfficerEmail.ToUpper(),
  UserName = DefaultUsers.DutyOfficerUsername,
  NormalizedUserName = DefaultUsers.DutyOfficerUsername.ToUpper(),
  ConcurrencyStamp = DefaultUsers.DutyOfficerUserConcurrencyStamp,
  SecurityStamp = DefaultUsers.DutyOfficerUserSecurityStamp,
  EmailConfirmed = true,
  PasswordHash = DefaultUsers.DutyOfficerUserPasswordHash,
  PhoneNumber = DefaultUsers.DutyOfficerUserPhoneNumber,
  CreatedAt = new DateTime(2026, 12, 10)
},
new ApplicationUser
{
  Id = DefaultUsers.AssistantDutyOfficerUserId,
  FullName = DefaultUsers.AssistantDutyOfficerUserName,
  Email = DefaultUsers.AssistantDutyOfficerEmail,
  NormalizedEmail = DefaultUsers.AssistantDutyOfficerEmail.ToUpper(),
  UserName = DefaultUsers.AssistantDutyOfficerUsername,
  NormalizedUserName = DefaultUsers.AssistantDutyOfficerUsername.ToUpper(),
  ConcurrencyStamp = DefaultUsers.AssistantDutyOfficerUserConcurrencyStamp,
  SecurityStamp = DefaultUsers.AssistantDutyOfficerUserSecurityStamp,
  EmailConfirmed = true,
  PasswordHash = DefaultUsers.AssistantDutyOfficerUserPasswordHash,
  PhoneNumber = DefaultUsers.AssistantDutyOfficerUserPhoneNumber,
  CreatedAt = new DateTime(2026, 12, 10)
}
    );
  }
}


