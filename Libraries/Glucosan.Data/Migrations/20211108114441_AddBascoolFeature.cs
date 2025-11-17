using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class AddBascoolFeature : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bascools",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GLUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ArticleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DriverName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehicleNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Weight = table.Column<float>(type: "real", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bascools", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bascools_AspNetUsers_GLUserId",
                        column: x => x.GLUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "21767930-2f8c-4d87-9fb6-a31b8439dec3", "AQAAAAEAACcQAAAAELOxIm6TLr7dTH15KSNlxdE9kPfXNy6PSdXALiDaMQW40nOmZM6StSBNtk0/mTfrQg==", "4270096b-1675-4208-b930-c7f5bbfd7422" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "31322df5-824c-4a83-817e-1d90d87fac31", "AQAAAAEAACcQAAAAELQgs4UUoNNvTHIsIDm7YkS0Dkunme4kWgT270O8QXgArXJOf+TrXv0/GDUyRT3ZhA==", "752a90d5-7af1-41af-9ddc-ad1dae0912ef" });

            migrationBuilder.CreateIndex(
                name: "IX_Bascools_GLUserId",
                table: "Bascools",
                column: "GLUserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bascools");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "14dd4671-ea02-4790-8992-74ba900fe86e", "AQAAAAEAACcQAAAAECPtJcvlnoe+vFZ0DpdwD54ZxH1lFIXFSuEw2GzoTpm6crQPLn3CN6APQIDWtFp3nQ==", "56745f99-af08-4165-aee3-3105d8a22aed" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "0404b07e-a953-47d8-a0e1-f4af15e61604", "AQAAAAEAACcQAAAAEDtnI3JKzjViAz5OkMaD+IkWXZ7uLTBr5KowHRU0sTPBf7+7J3dXwxDEclWJ9q3Cjg==", "0819328f-2ee1-40d9-89c4-9eb0488dc406" });
        }
    }
}
