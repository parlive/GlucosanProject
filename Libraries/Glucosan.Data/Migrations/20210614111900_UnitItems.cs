using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class UnitItems : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UnitItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ItemCountAll = table.Column<int>(type: "int", nullable: false),
                    UnitId = table.Column<int>(type: "int", nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnitItems_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TicketUnitItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    UnitItemId = table.Column<int>(type: "int", nullable: false),
                    ItemCountUse = table.Column<int>(type: "int", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketUnitItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TicketUnitItems_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TicketUnitItems_UnitItems_UnitItemId",
                        column: x => x.UnitItemId,
                        principalTable: "UnitItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "0d308a6c-24eb-4838-b2e0-4d93868f9b82", "AQAAAAEAACcQAAAAEGlrgbhcgknXI5YMsQznEdnT5TU/PZRHTdgGj5UTq3uLj3jvczfn6yoghsRKezPi/Q==", "b0d39099-25c7-4390-a1b5-e3271d32292b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "8a64ec59-db87-4a59-a5a4-2af687a789c4", "AQAAAAEAACcQAAAAEC4LAgVD8gH1jj68MTtRCyUlO9D6AbXqRCFpsLbMBlPp8+xfDG0bEk9uSl3iZ45FRw==", "df7e6111-df19-446a-8f51-051c85c22193" });

            migrationBuilder.CreateIndex(
                name: "IX_TicketUnitItems_TicketId",
                table: "TicketUnitItems",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_TicketUnitItems_UnitItemId",
                table: "TicketUnitItems",
                column: "UnitItemId");

            migrationBuilder.CreateIndex(
                name: "IX_UnitItems_UnitId",
                table: "UnitItems",
                column: "UnitId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TicketUnitItems");

            migrationBuilder.DropTable(
                name: "UnitItems");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e0aeb469-70d9-40cd-aced-4c6e29d04aac", "AQAAAAEAACcQAAAAEO9qjIg4ovGe7BuAbER2kADQme951/cZ/JaL4tDanvVj9ARTNocAEb+dK+Sl7DltAA==", "084df6d9-c27e-487d-b0aa-ec43614fab66" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b48dd12c-3169-456d-9f97-cc92ddf0b512", "AQAAAAEAACcQAAAAELVcdsnsrG3QRtng4jcbETc5TiGBcRh+Nl99px+XtrD2d+Mqp/K22aJCHXxTUDiwqQ==", "222b1183-8abb-484b-977f-ddefc84cc791" });
        }
    }
}
