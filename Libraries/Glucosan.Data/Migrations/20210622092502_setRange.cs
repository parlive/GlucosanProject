using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class setRange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
