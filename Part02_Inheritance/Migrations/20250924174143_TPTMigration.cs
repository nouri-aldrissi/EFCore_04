using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Part02_Inheritance.Migrations
{
    /// <inheritdoc />
    public partial class TPTMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees03",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees03", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FullTimeEmployees03",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FullTimeEmployees03", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FullTimeEmployees03_Employees03_Id",
                        column: x => x.Id,
                        principalTable: "Employees03",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartTimeEmployees03",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    HourRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CountOfHours = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartTimeEmployees03", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartTimeEmployees03_Employees03_Id",
                        column: x => x.Id,
                        principalTable: "Employees03",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FullTimeEmployees03");

            migrationBuilder.DropTable(
                name: "PartTimeEmployees03");

            migrationBuilder.DropTable(
                name: "Employees03");
        }
    }
}
