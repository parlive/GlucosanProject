using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class userMobileTell : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InternalTelll",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Mobile",
                table: "AspNetUsers",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c0ae3e5c-9c11-4e04-9f96-eeaf2302d422", "AQAAAAEAACcQAAAAEIqQYsNqArAOtKbPKIPYWOTA8AmVeIebBzsI/8QIXLZ5jNjyS6tzEkk0RrVbydAYIg==", "ff3ea2f8-bb25-4b2b-9129-bceb4cd2d57f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "29b2e179-416e-4b66-a240-17316c99f736", "AQAAAAEAACcQAAAAEEongBpSuGeYkRqP4/3JrMm5ElMFpowW3ek8+Z3s1BPfO80GIQ3fGG8vwXF3IlCkuA==", "51bc1e36-af06-4179-8e32-a8ab88cb98e0" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternalTelll",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Mobile",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "dcffbb4c-fb43-46f1-b8d5-d9326faa9665", "AQAAAAEAACcQAAAAEH/1BH9Bdoi1EjKSjrfixbnBbKNte3nuUE424YgpaJ2Fel+z8Y1Sjt/pDxUDdoo6EA==", "a6bca08d-2adb-4ebf-9245-cb3cfeca83fe" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "82939630-eb89-4805-956d-f3609546704b", "AQAAAAEAACcQAAAAEK9LHGbcfadoB15Z5V3c2DV8lqf1Al96P3o6XQG5PTVv/ZJMj9GS5bbDbhnZk00CsQ==", "4f9f6520-d1a6-44b9-884f-1e8792368400" });
        }
    }
}
