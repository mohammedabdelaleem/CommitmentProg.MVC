using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CommitmentsProgramme.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class startupDbAgain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alerts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlertDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDone = table.Column<bool>(type: "bit", nullable: false),
                    DoneAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DoneBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alerts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsDisabled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Branches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CommitmentType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommitmentType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Places",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Places", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ranks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ranks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Officers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RankId = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    MilitaryRank = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Officers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Officers_Ranks_RankId",
                        column: x => x.RankId,
                        principalTable: "Ranks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DailyPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanDate = table.Column<DateOnly>(type: "date", nullable: false),
                    SeniorOfficerId = table.Column<int>(type: "int", nullable: false),
                    DutyOfficerId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyPlans_Officers_DutyOfficerId",
                        column: x => x.DutyOfficerId,
                        principalTable: "Officers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DailyPlans_Officers_SeniorOfficerId",
                        column: x => x.SeniorOfficerId,
                        principalTable: "Officers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DutySchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DutyDate = table.Column<DateOnly>(type: "date", nullable: false),
                    SeniorOfficerId = table.Column<int>(type: "int", nullable: true),
                    DutyOfficerId = table.Column<int>(type: "int", nullable: true),
                    AssistantDutyOfficerId = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DutySchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DutySchedules_Officers_AssistantDutyOfficerId",
                        column: x => x.AssistantDutyOfficerId,
                        principalTable: "Officers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DutySchedules_Officers_DutyOfficerId",
                        column: x => x.DutyOfficerId,
                        principalTable: "Officers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DutySchedules_Officers_SeniorOfficerId",
                        column: x => x.SeniorOfficerId,
                        principalTable: "Officers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Commitments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Time = table.Column<TimeOnly>(type: "time", nullable: true),
                    CommitmentTypeId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    DailyPlanId = table.Column<int>(type: "int", nullable: false),
                    PlaceId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsHiddenFromReport = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commitments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Commitments_CommitmentType_CommitmentTypeId",
                        column: x => x.CommitmentTypeId,
                        principalTable: "CommitmentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Commitments_DailyPlans_DailyPlanId",
                        column: x => x.DailyPlanId,
                        principalTable: "DailyPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Commitments_Places_PlaceId",
                        column: x => x.PlaceId,
                        principalTable: "Places",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CommitmentBranches",
                columns: table => new
                {
                    CommitmentId = table.Column<int>(type: "int", nullable: false),
                    BranchId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommitmentBranches", x => new { x.CommitmentId, x.BranchId });
                    table.ForeignKey(
                        name: "FK_CommitmentBranches_Branches_BranchId",
                        column: x => x.BranchId,
                        principalTable: "Branches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommitmentBranches_Commitments_CommitmentId",
                        column: x => x.CommitmentId,
                        principalTable: "Commitments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CommitmentsAttendances",
                columns: table => new
                {
                    CommitmentId = table.Column<int>(type: "int", nullable: false),
                    AttendanceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommitmentsAttendances", x => new { x.CommitmentId, x.AttendanceId });
                    table.ForeignKey(
                        name: "FK_CommitmentsAttendances_Attendances_AttendanceId",
                        column: x => x.AttendanceId,
                        principalTable: "Attendances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CommitmentsAttendances_Commitments_CommitmentId",
                        column: x => x.CommitmentId,
                        principalTable: "Commitments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "Discriminator", "DisplayName", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "01979187-c392-77be-89d1-ffe5c2623fae", "01979187-c392-77be-89d1-ffe6910b4102", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ApplicationRole", "مدير النظام", false, false, "Admin", "ADMIN" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "01979187-c392-77be-89d1-ffe8850dfea6", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ApplicationRole", "مستخدم", true, false, "Member", "MEMBER" },
                    { "0197a0c4-5d21-73a4-9d16-6d4b8f1b2c11", "0197a0c4-5d21-76b9-8c3a-4f97e1d7a8c2", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ApplicationRole", "مخطط اليومية", false, false, "DailyPlanner", "DAILYPLANNER" },
                    { "0197a0c4-5d22-71e8-a92b-1c4d5e6f7a33", "0197a0c4-5d22-7f14-b8d1-93a5c7e2f644", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ApplicationRole", "الضابط الأعلى", false, false, "SeniorOfficer", "SENIOROFFICER" },
                    { "0197a0c4-5d23-75c2-8f47-2e8b9a1c5d55", "0197a0c4-5d23-7a8d-b613-7f2c4e9a8b66", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ApplicationRole", "ضابط النوبة", false, false, "DutyOfficer", "DUTYOFFICER" },
                    { "0197a0c4-5d24-724f-9b81-3d6f8a2b7c77", "0197a0c4-5d24-7d35-ae29-5b1c9f4d8e88", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "ApplicationRole", "مساعد الضابط", false, false, "AssistantOfficer", "ASSISTANTOFFICER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Bio", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FullName", "IsDisabled", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "01978f6e-267c-7c96-b179-d2e08d73f69b", 0, null, "01078f6e-267c-7c96-b179-d2e127b3bb2c", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@gso.com", true, "gso admin", false, false, null, "ADMIN@GSO.COM", "ADMIN123", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030608090", false, "35744942C16C49B9B2300A03094FAF85", false, "admin123" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a016", 0, null, "b63b1db4-7a34-4c1a-93c1-83f312cd1016", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "dummy@wegoo.com", true, "dummy user", false, false, null, "DUMMY@WEGOO.COM", "DUMMY123", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632216", false, "A92F1E67F4514B47B2A2C0D384C92A16", false, "dummy123" },
                    { "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c", 0, null, "b63b1db4-7a34-4c1a-93c1-83f312cd12d7", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "user@gso.com", true, "gso user", false, false, null, "USER@GSO.COM", "USER123", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632200", false, "A92F1E67F4514B47B2A2C0D384C92A7D", false, "user123" },
                    { "a3b3f53e-6f64-4b44-b9c0-4d30d93d1001", 0, null, "f2f0b7d0-3d4f-4b0d-84ef-ef7fcb001001", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "dailyplanner@gso.com", true, "daily planner", false, false, null, "DAILYPLANNER@GSO.COM", "DAILYPLANNER123", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632201", false, "C5F7E4A59A5A4B33B6FCE7C4A29D1001", false, "dailyplanner123" },
                    { "a3b3f53e-6f64-4b44-b9c0-4d30d93d1002", 0, null, "f2f0b7d0-3d4f-4b0d-84ef-ef7fcb001002", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "seniorofficer@gso.com", true, "senior officer", false, false, null, "SENIOROFFICER@GSO.COM", "SENIOR123", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632202", false, "D8A1E7B8F4D94E09A1F2E3D7B29D1002", false, "senior123" },
                    { "a3b3f53e-6f64-4b44-b9c0-4d30d93d1003", 0, null, "f2f0b7d0-3d4f-4b0d-84ef-ef7fcb001003", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "dutyofficer@gso.com", true, "duty officer", false, false, null, "DUTYOFFICER@GSO.COM", "DUTY123", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632203", false, "E9B2F8C9A5E14F0AB2D3F4E8C39D1003", false, "duty123" },
                    { "a3b3f53e-6f64-4b44-b9c0-4d30d93d1004", 0, null, "f2f0b7d0-3d4f-4b0d-84ef-ef7fcb001004", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "assistantdutyofficer@gso.com", true, "assistant duty officer", false, false, null, "ASSISTANTDUTYOFFICER@GSO.COM", "ASS123", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "01030632204", false, "F0C3A9DAB6F24A1BC3E4A5F9D49D1004", false, "ass123" }
                });

            migrationBuilder.InsertData(
                table: "Attendances",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "IsDeleted", "Name", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "السيد مدير الجهاز", null, null },
                    { 2, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "نائب مدبر الجهاز", null, null }
                });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "IsActive", "Name", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "المشروعات", null, null },
                    { 2, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "السكرتارية والإدارة المحلية", null, null },
                    { 3, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "الشئون الإدارية", null, null },
                    { 4, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "شئون العاملين", null, null },
                    { 5, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "الشئون المالية", null, null },
                    { 6, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "المراجعة", null, null },
                    { 7, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "المخازن", null, null },
                    { 8, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "المشتريات", null, null },
                    { 9, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "النقل والحركة", null, null },
                    { 10, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "الصيانة", null, null },
                    { 11, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "الأمن", null, null },
                    { 12, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "الخدمات", null, null },
                    { 13, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "العلاقات العامة", null, null },
                    { 14, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "الشئون القانونية", null, null },
                    { 15, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "الحاسب الآلي", null, null }
                });

            migrationBuilder.InsertData(
                table: "CommitmentType",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "IsActive", "Name", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "داخلي", null, null },
                    { 2, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "خارجي", null, null }
                });

            migrationBuilder.InsertData(
                table: "Places",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "IsDeleted", "Name", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "قاعة 6 أكتوبر", null, null },
                    { 2, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "قاعة الاجتماعات الرئيسية", null, null },
                    { 3, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "قاعة المؤتمرات", null, null },
                    { 4, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "مكتب مدير الجهاز", null, null },
                    { 5, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "مكتب نائب المدير", null, null },
                    { 6, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "قاعة التدريب", null, null },
                    { 7, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "مركز المعلومات", null, null },
                    { 8, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "مسرح الجهاز", null, null },
                    { 9, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "ساحة الطابور", null, null },
                    { 10, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "نادي الضباط", null, null },
                    { 11, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "نادي ضباط الصف", null, null },
                    { 12, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, "الاستراحة", null, null }
                });

            migrationBuilder.InsertData(
                table: "Ranks",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "IsActive", "Name", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "لواء", null, null },
                    { 2, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "عميد", null, null },
                    { 3, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "عقيد", null, null },
                    { 4, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "مقدم", null, null },
                    { 5, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "رائد", null, null },
                    { 6, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "نقيب", null, null },
                    { 7, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "ملازم أول", null, null },
                    { 8, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "ملازم", null, null },
                    { 9, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "مساعد أول", null, null },
                    { 10, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "مساعد", null, null },
                    { 11, "admin", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "رقيب أول", null, null },
                    { 12, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "رقيب", null, null }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "01979187-c392-77be-89d1-ffe5c2623fae", "01978f6e-267c-7c96-b179-d2e08d73f69b" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "8f6b2a34-0b19-4b27-91d0-ec4f74f1a29c" },
                    { "0197a0c4-5d21-73a4-9d16-6d4b8f1b2c11", "a3b3f53e-6f64-4b44-b9c0-4d30d93d1001" },
                    { "0197a0c4-5d22-71e8-a92b-1c4d5e6f7a33", "a3b3f53e-6f64-4b44-b9c0-4d30d93d1002" },
                    { "0197a0c4-5d23-75c2-8f47-2e8b9a1c5d55", "a3b3f53e-6f64-4b44-b9c0-4d30d93d1003" },
                    { "0197a0c4-5d24-724f-9b81-3d6f8a2b7c77", "a3b3f53e-6f64-4b44-b9c0-4d30d93d1004" }
                });

            migrationBuilder.InsertData(
                table: "Officers",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "IsActive", "MilitaryRank", "Name", "PhoneNumber", "RankId", "UpdatedBy", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "محمد صبحي هنداوي", "01000000001", 3, null, null },
                    { 2, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "وائل عماد جميل", "01000000002", 3, null, null },
                    { 3, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "محمد محمد سيد فراج", "01000000003", 3, null, null },
                    { 4, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "أحمد إبراهيم حلمي طنطاوي", "01000000004", 3, null, null },
                    { 5, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "أحمد حسن محمد سعد", "01000000005", 3, null, null },
                    { 6, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "معز أحمد محمد", "01000000006", 4, null, null },
                    { 7, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "عبدالمنعم مصطفى عبدالمنعم", "01000000007", 4, null, null },
                    { 8, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "محمد محروس عبدالمقصود", "01000000008", 4, null, null },
                    { 9, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "مصطفى محمد زكي", "01000000009", 4, null, null },
                    { 10, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "كريم محمد عبدالوهاب", "01000000010", 5, null, null },
                    { 11, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "محمود حلمي أحمد", "01000000011", 5, null, null },
                    { 12, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "وليد محمد علي", "01000000012", 5, null, null },
                    { 13, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "أحمد إبراهيم أحمد", "01000000013", 5, null, null },
                    { 14, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "درويش السيد عيد", "01000000014", 5, null, null },
                    { 15, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, "محمد صبري محمود", "01000000015", 6, null, null },
                    { 16, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, "السيد عبدالله إمام", "01000000016", 6, null, null },
                    { 17, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "محمد خالد عبدالمنعم", "01000000017", 7, null, null },
                    { 18, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "عبدالحميد علي فياض", "01000000018", 7, null, null },
                    { 19, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "محمد عبدالعظيم تمراز", "01000000019", 8, null, null },
                    { 20, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "السعيد السيد إمبابي", "01000000020", 9, null, null },
                    { 21, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "أحمد عبدالحي أحمد", "01000000021", 10, null, null },
                    { 22, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "السعودي عبدالله السعودي", "01000000022", 10, null, null },
                    { 23, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "أحمد إبراهيم الحنفي", "01000000023", 10, null, null },
                    { 24, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "محمد عبدالفتاح نجلة", "01000000024", 10, null, null },
                    { 25, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "محمد عبدالله محمود", "01000000025", 10, null, null },
                    { 26, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "أحمد واصل محمد", "01000000026", 11, null, null },
                    { 27, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "عبدالسميع محمود محمد", "01000000027", 11, null, null },
                    { 28, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "حسين يوسف حميدة", "01000000028", 11, null, null },
                    { 29, "Admin", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "محمد رأفت معوض", "01000000029", 12, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CommitmentBranches_BranchId",
                table: "CommitmentBranches",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_CommitmentBranches_CommitmentId_BranchId",
                table: "CommitmentBranches",
                columns: new[] { "CommitmentId", "BranchId" });

            migrationBuilder.CreateIndex(
                name: "IX_Commitments_CommitmentTypeId",
                table: "Commitments",
                column: "CommitmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Commitments_DailyPlanId",
                table: "Commitments",
                column: "DailyPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Commitments_PlaceId",
                table: "Commitments",
                column: "PlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_CommitmentsAttendances_AttendanceId",
                table: "CommitmentsAttendances",
                column: "AttendanceId");

            migrationBuilder.CreateIndex(
                name: "IX_CommitmentsAttendances_CommitmentId_AttendanceId",
                table: "CommitmentsAttendances",
                columns: new[] { "CommitmentId", "AttendanceId" });

            migrationBuilder.CreateIndex(
                name: "IX_DailyPlans_DutyOfficerId",
                table: "DailyPlans",
                column: "DutyOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyPlans_SeniorOfficerId",
                table: "DailyPlans",
                column: "SeniorOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_DutySchedules_AssistantDutyOfficerId",
                table: "DutySchedules",
                column: "AssistantDutyOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_DutySchedules_DutyDate",
                table: "DutySchedules",
                column: "DutyDate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DutySchedules_DutyOfficerId",
                table: "DutySchedules",
                column: "DutyOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_DutySchedules_SeniorOfficerId",
                table: "DutySchedules",
                column: "SeniorOfficerId");

            migrationBuilder.CreateIndex(
                name: "IX_Officers_RankId",
                table: "Officers",
                column: "RankId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alerts");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CommitmentBranches");

            migrationBuilder.DropTable(
                name: "CommitmentsAttendances");

            migrationBuilder.DropTable(
                name: "DutySchedules");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Branches");

            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "Commitments");

            migrationBuilder.DropTable(
                name: "CommitmentType");

            migrationBuilder.DropTable(
                name: "DailyPlans");

            migrationBuilder.DropTable(
                name: "Places");

            migrationBuilder.DropTable(
                name: "Officers");

            migrationBuilder.DropTable(
                name: "Ranks");
        }
    }
}
