using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class userMobileTell2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InternalTelll",
                table: "AspNetUsers",
                newName: "InternalTell");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7ded73c1-5c2e-4d8b-97fb-8b388e26cd6e", "AQAAAAEAACcQAAAAEDerwaBNUnTOpk4W2nyq1HC9+aYGYQJ27gJb1N7MCPlq08O5PjNM9Od0LP47t4Fi/Q==", "7480b598-ef1b-4ebc-b2cb-bb2edb3e45e6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "605e746f-4e9e-485f-a29e-247a76924cbd", "AQAAAAEAACcQAAAAECR1fh09L3DnB6MLNohy0KOTgqGme7/DqliA/Cq6VSysHgKuevPu8ufqZYeR/QXoWg==", "7d26ff73-02f7-4a98-8209-ba0cd257c6dc" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InternalTell",
                table: "AspNetUsers",
                newName: "InternalTelll");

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
    }
}
