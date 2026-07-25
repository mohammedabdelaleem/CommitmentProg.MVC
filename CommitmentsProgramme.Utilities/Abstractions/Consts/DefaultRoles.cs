namespace CommitmentsProgramme.Utilities.Abstractions.Consts;

public static class DefaultRoles
{
	public const string Admin = nameof(Admin);
	public const string AdminDisplayName = "مدير النظام";
	public const string AdminRoleId = "01979187-c392-77be-89d1-ffe5c2623fae";
	public const string AdminConcurrencyStamp = "01979187-c392-77be-89d1-ffe6910b4102";

	public const string Member = nameof(Member);
	public const string MemberDisplayName = "مستخدم";
	public const string MemberRoleId = "01979187-c392-77be-89d1-ffe7d2df25d4";
	public const string MemberConcurrencyStamp = "01979187-c392-77be-89d1-ffe8850dfea6";

  public const string DailyPlanner = nameof(DailyPlanner);
  public const string DailyPlannerDisplayName = "مخطط اليومية";
  public const string DailyPlannerRoleId = "0197a0c4-5d21-73a4-9d16-6d4b8f1b2c11";
  public const string DailyPlannerConcurrencyStamp = "0197a0c4-5d21-76b9-8c3a-4f97e1d7a8c2";

  public const string SeniorOfficer = nameof(SeniorOfficer);
  public const string SeniorOfficerDisplayName = "الضابط الأعلى";
  public const string SeniorOfficerRoleId = "0197a0c4-5d22-71e8-a92b-1c4d5e6f7a33";
  public const string SeniorOfficerConcurrencyStamp = "0197a0c4-5d22-7f14-b8d1-93a5c7e2f644";

  public const string DutyOfficer = nameof(DutyOfficer);
  public const string DutyOfficerDisplayName = "ضابط النوبة";
  public const string DutyOfficerRoleId = "0197a0c4-5d23-75c2-8f47-2e8b9a1c5d55";
  public const string DutyOfficerConcurrencyStamp = "0197a0c4-5d23-7a8d-b613-7f2c4e9a8b66";

  public const string AssistantOfficer = nameof(AssistantOfficer);
  public const string AssistantOfficerDisplayName = "مساعد الضابط";
  public const string AssistantOfficerRoleId = "0197a0c4-5d24-724f-9b81-3d6f8a2b7c77";
  public const string AssistantOfficerConcurrencyStamp = "0197a0c4-5d24-7d35-ae29-5b1c9f4d8e88";

  public static readonly string[] All =
  {
        Admin,
        DailyPlanner,
        SeniorOfficer,
        DutyOfficer,
        AssistantOfficer
    };
}


