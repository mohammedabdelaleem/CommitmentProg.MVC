using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommitmentsProgramme.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DB_Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyPlans_Officers_DutyOfficerId",
                table: "DailyPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyPlans_Officers_SeniorOfficerId",
                table: "DailyPlans");

            migrationBuilder.AlterColumn<int>(
                name: "SeniorOfficerId",
                table: "DailyPlans",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "DutyOfficerId",
                table: "DailyPlans",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsInsideFirst",
                table: "DailyPlans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyPlans_Officers_DutyOfficerId",
                table: "DailyPlans",
                column: "DutyOfficerId",
                principalTable: "Officers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyPlans_Officers_SeniorOfficerId",
                table: "DailyPlans",
                column: "SeniorOfficerId",
                principalTable: "Officers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyPlans_Officers_DutyOfficerId",
                table: "DailyPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyPlans_Officers_SeniorOfficerId",
                table: "DailyPlans");

            migrationBuilder.DropColumn(
                name: "IsInsideFirst",
                table: "DailyPlans");

            migrationBuilder.AlterColumn<int>(
                name: "SeniorOfficerId",
                table: "DailyPlans",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DutyOfficerId",
                table: "DailyPlans",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyPlans_Officers_DutyOfficerId",
                table: "DailyPlans",
                column: "DutyOfficerId",
                principalTable: "Officers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyPlans_Officers_SeniorOfficerId",
                table: "DailyPlans",
                column: "SeniorOfficerId",
                principalTable: "Officers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
