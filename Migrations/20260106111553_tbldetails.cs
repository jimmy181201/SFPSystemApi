using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApis.Migrations
{
    /// <inheritdoc />
    public partial class tbldetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblUserDetails",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserDetails", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "tblAdvisorDetails",
                columns: table => new
                {
                    AdvisorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAdvisorDetails", x => x.AdvisorId);
                    table.ForeignKey(
                        name: "FK_tblAdvisorDetails_tblUserDetails_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUserDetails",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblClientDetails",
                columns: table => new
                {
                    ClientId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AdvisorId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblClientDetails", x => x.ClientId);
                    table.ForeignKey(
                        name: "FK_tblClientDetails_tblUserDetails_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUserDetails",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tblUserDetails",
                columns: new[] { "UserId", "CreatedDate", "IsActive", "Password", "Role", "UserName" },
                values: new object[] { 1, new DateTime(2026, 1, 6, 11, 15, 52, 785, DateTimeKind.Utc).AddTicks(3815), true, "YourHashedPasswordHere", "Admin", "Dhaval" });

            migrationBuilder.CreateIndex(
                name: "IX_tblAdvisorDetails_UserId",
                table: "tblAdvisorDetails",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblClientDetails_UserId",
                table: "tblClientDetails",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblAdvisorDetails");

            migrationBuilder.DropTable(
                name: "tblClientDetails");

            migrationBuilder.DropTable(
                name: "tblUserDetails");
        }
    }
}
