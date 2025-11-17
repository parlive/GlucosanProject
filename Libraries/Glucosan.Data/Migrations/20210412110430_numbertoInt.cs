using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class numbertoInt : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Number",
                table: "Remittances",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "682851ab-9eff-44aa-8c73-54d033690cc6", "AQAAAAEAACcQAAAAEAvAJyFbr76AUCl799AbqUkv+kRmV2NXFYDWq0pCdAY12/JZNje83aVAwJ2A2LOjdQ==", "1482a0b1-b513-4faa-b493-afa0f8329654" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3041fca8-298e-4733-bddf-07858087d41e", "AQAAAAEAACcQAAAAEGXJxa7L8vQxzz83ABWSiZr3ukfzclzj1VJp1WoJAAZKFJGy//OU23OdFQH8tdl3mg==", "61cead81-f435-4068-91ee-ee57868a730d" });
        }
    }
}
