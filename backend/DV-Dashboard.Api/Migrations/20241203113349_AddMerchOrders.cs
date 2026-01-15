using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DvDashboard.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddMerchOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MerchOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Item = table.Column<int>(type: "integer", nullable: false),
                    Variation = table.Column<int>(type: "integer", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: false),
                    ArticleName = table.Column<string>(type: "text", nullable: false),
                    VariationName = table.Column<string>(type: "text", nullable: true),
                    IsPackage = table.Column<bool>(type: "boolean", nullable: false),
                    BelongsToPackage = table.Column<bool>(type: "boolean", nullable: false),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MerchOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MerchOrders_MerchOrders_ParentId",
                        column: x => x.ParentId,
                        principalTable: "MerchOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MerchOrders_ParentId",
                table: "MerchOrders",
                column: "ParentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MerchOrders");
        }
    }
}
