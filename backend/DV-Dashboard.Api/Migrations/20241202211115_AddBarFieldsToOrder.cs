using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DvDashboard.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBarFieldsToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BarId",
                table: "Orders",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BarName",
                table: "Orders",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BarId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "BarName",
                table: "Orders");
        }
    }
}
