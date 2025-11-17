using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class EnableReceiveTicket : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EnableReceiveTicket",
                table: "Units",
                type: "bit",
                nullable: false,
                defaultValue: false);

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnableReceiveTicket",
                table: "Units");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "35cac77c-17df-4327-a578-f0c874168bf7", "AQAAAAEAACcQAAAAEPKqFv//5s9BGkkzVfQZHbSFjPhQ5Mal6fHwuMgS/tMEMCK9J1AadPmIVM0/no4gVQ==", "7ea25d50-3c2a-4c28-a791-b88a4a6c861e" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "178574bd-1fc7-464e-a5e9-0c38b8e38aa2", "AQAAAAEAACcQAAAAEN2TjdaFvhd+vO1n+seIf2es/cFVRUqOQEJTYvCnmNuUOws5dUsyIAoR8HIIQKx9Vw==", "29867d60-91a4-4c71-8204-95abe748c1de" });
        }
    }
}
