using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class RemitMastersuserid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GLUserId",
                table: "RemitMasters",
                type: "nvarchar(450)",
                nullable: true);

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

            migrationBuilder.CreateIndex(
                name: "IX_RemitMasters_GLUserId",
                table: "RemitMasters",
                column: "GLUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RemitMasters_AspNetUsers_GLUserId",
                table: "RemitMasters",
                column: "GLUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RemitMasters_AspNetUsers_GLUserId",
                table: "RemitMasters");

            migrationBuilder.DropIndex(
                name: "IX_RemitMasters_GLUserId",
                table: "RemitMasters");

            migrationBuilder.DropColumn(
                name: "GLUserId",
                table: "RemitMasters");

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
        }
    }
}
