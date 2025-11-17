using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class remitfix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NationalCode",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "NationalCode",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Remittances",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "40f25995-afcf-4357-b7d5-2a7d45e6cc32", "AQAAAAEAACcQAAAAEK64LQ9f4N6s5UqlAu3qlRHII6oOK5nld+gzqpZlr3O2nbvvMGNU0wcRyNI4Vk4kXw==", "2a6a6421-51da-4eef-bad3-1ef6a7c08b18" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "650466fd-58f0-455b-8f8b-02725e497a93", "AQAAAAEAACcQAAAAEB0w5VjLOMQ/swJjtUQd7gg4d9jAuJLbx4mWbiHlBa4UjDiSlIV+7DSGQsWMsmqUaw==", "2a00f348-bc83-4f82-afce-2f95d14b1203" });
        }
    }
}
