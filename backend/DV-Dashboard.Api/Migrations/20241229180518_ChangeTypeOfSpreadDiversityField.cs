using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DvDashboard.Api.Migrations
{
    /// <inheritdoc />
    public partial class ChangeTypeOfSpreadDiversityField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WantToSpreadMyDiversity",
                table: "Orders",
                type: "text",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "WantToSpreadMyDiversity",
                table: "Orders",
                type: "boolean",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }
    }
}
