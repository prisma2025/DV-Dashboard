using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DvDashboard.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDioezesanverbandsCookingGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CookingGroupId",
                table: "AspNetUsers",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CookingGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CookingGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dioezesanverbands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dioezesanverbands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CookingGroupDioezesanverband",
                columns: table => new
                {
                    CookingGroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    DioezesanverbandId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CookingGroupDioezesanverband", x => new { x.CookingGroupId, x.DioezesanverbandId });
                    table.ForeignKey(
                        name: "FK_CookingGroupDioezesanverband_CookingGroups_CookingGroupId",
                        column: x => x.CookingGroupId,
                        principalTable: "CookingGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CookingGroupDioezesanverband_Dioezesanverbands_Dioezesanver~",
                        column: x => x.DioezesanverbandId,
                        principalTable: "Dioezesanverbands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CookingGroupId",
                table: "AspNetUsers",
                column: "CookingGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_CookingGroupDioezesanverband_DioezesanverbandId",
                table: "CookingGroupDioezesanverband",
                column: "DioezesanverbandId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_CookingGroups_CookingGroupId",
                table: "AspNetUsers",
                column: "CookingGroupId",
                principalTable: "CookingGroups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_CookingGroups_CookingGroupId",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "CookingGroupDioezesanverband");

            migrationBuilder.DropTable(
                name: "CookingGroups");

            migrationBuilder.DropTable(
                name: "Dioezesanverbands");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_CookingGroupId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CookingGroupId",
                table: "AspNetUsers");
        }
    }
}
