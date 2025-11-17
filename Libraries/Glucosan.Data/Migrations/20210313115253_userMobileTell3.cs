using Microsoft.EntityFrameworkCore.Migrations;

namespace Glucosan.Data.Migrations
{
    public partial class userMobileTell3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "InternalTell",
                table: "AspNetUsers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "InternalTell", "PasswordHash", "SecurityStamp" },
                values: new object[] { "81d26ca5-3fda-4813-a92f-581d3a5d1196", null, "AQAAAAEAACcQAAAAEIwhDwKhI4E3krnueQ22GX8BeKo7A5u31ndjf5B+EWNCegkhyKi4uIXzaKSt1qq6iA==", "d4635278-01db-4f92-bad6-8920906f7238" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "InternalTell", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d2e9611f-7892-4911-addb-6a65b51ef22b", null, "AQAAAAEAACcQAAAAEKCGL1hV+V2eQXbV4lawtuNuiCOw4YW7Gs1S5u40vD0KpZwfEIaMWKA9oSUuJHlazw==", "53c843c0-4543-408c-ba4b-f8a92c11e7f7" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "InternalTell",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "InternalTell", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7ded73c1-5c2e-4d8b-97fb-8b388e26cd6e", 0, "AQAAAAEAACcQAAAAEDerwaBNUnTOpk4W2nyq1HC9+aYGYQJ27gJb1N7MCPlq08O5PjNM9Od0LP47t4Fi/Q==", "7480b598-ef1b-4ebc-b2cb-bb2edb3e45e6" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "InternalTell", "PasswordHash", "SecurityStamp" },
                values: new object[] { "605e746f-4e9e-485f-a29e-247a76924cbd", 0, "AQAAAAEAACcQAAAAECR1fh09L3DnB6MLNohy0KOTgqGme7/DqliA/Cq6VSysHgKuevPu8ufqZYeR/QXoWg==", "7d26ff73-02f7-4a98-8209-ba0cd257c6dc" });
        }
    }
}
