using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DvDashboard.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddStaffAndSkillFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AnotherSkill",
                table: "Orders",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedTask",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedTaskOther",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanDriveForklift",
                table: "Orders",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanDriveLoader",
                table: "Orders",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanLeadGroups",
                table: "Orders",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DrugCooling",
                table: "Orders",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MedicalSkills",
                table: "Orders",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MySecondSkillIs",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MySkillIs",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SkillContact",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SkillPlace",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SkillSecondPlace",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SkillSecondTimeslot",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SkillTimeslot",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SkillsOther",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SupportNeeded",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WantToSpreadMyDiversity",
                table: "Orders",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkingGroup",
                table: "Orders",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnotherSkill",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AssignedTask",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AssignedTaskOther",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CanDriveForklift",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CanDriveLoader",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CanLeadGroups",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DrugCooling",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "MedicalSkills",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "MySecondSkillIs",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "MySkillIs",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SkillContact",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SkillPlace",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SkillSecondPlace",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SkillSecondTimeslot",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SkillTimeslot",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SkillsOther",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SupportNeeded",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "WantToSpreadMyDiversity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "WorkingGroup",
                table: "Orders");
        }
    }
}
