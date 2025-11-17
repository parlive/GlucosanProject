using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class RemitMasters : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RemitMasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RemittanceTypes = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RemitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RemitMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Remittances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RemitMasterId = table.Column<int>(type: "int", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContractType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganizationUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Remittances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Remittances_RemitMasters_RemitMasterId",
                        column: x => x.RemitMasterId,
                        principalTable: "RemitMasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c1601f0d-f78c-406a-bc2a-a9d689e7b0c9", "AQAAAAEAACcQAAAAEEk1xHyBUFbfft/LFaLVKmeWDB4P6UKUIMjHwkhYECy05mcadjDT1XcaLav1l5L5EA==", "3939184a-2da9-4173-bf78-11221f783939" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "33834b38-740c-4ec4-86b6-33338973e3b8", "AQAAAAEAACcQAAAAEDJC+VmywjECnFqL0LmLwwT4jhlcNbQ99Nfu8UKx200w/nBbcZ8qB1YQGKw5+ignqg==", "bab1d7d6-8253-459b-9af0-2d708db39cfa" });

            migrationBuilder.CreateIndex(
                name: "IX_Remittances_RemitMasterId",
                table: "Remittances",
                column: "RemitMasterId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Remittances");

            migrationBuilder.DropTable(
                name: "RemitMasters");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "81d26ca5-3fda-4813-a92f-581d3a5d1196", "AQAAAAEAACcQAAAAEIwhDwKhI4E3krnueQ22GX8BeKo7A5u31ndjf5B+EWNCegkhyKi4uIXzaKSt1qq6iA==", "d4635278-01db-4f92-bad6-8920906f7238" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d2e9611f-7892-4911-addb-6a65b51ef22b", "AQAAAAEAACcQAAAAEKCGL1hV+V2eQXbV4lawtuNuiCOw4YW7Gs1S5u40vD0KpZwfEIaMWKA9oSUuJHlazw==", "53c843c0-4543-408c-ba4b-f8a92c11e7f7" });
        }
    }
}
