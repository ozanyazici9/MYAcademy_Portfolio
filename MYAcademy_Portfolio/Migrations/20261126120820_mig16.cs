using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MYAcademy_Portfolio.Migrations
{
    /// <inheritdoc />
    public partial class mig16 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "Email", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "UserName" },
                values: new object[] { "ozanyazici9@gmail.com", "OZANYAZICI9@GMAIL.COM", "OZANYAZICI9@GMAIL.COM", "AQAAAAIAAYagAAAAEFqv9/n7ybw0e6yWGDN7f7baP8tPqpqM7P/AhqSmO2zUFVmN4wSMfkAIR0e2qT/URA==", "ozanyazici9@gmail.com" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "Email", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "UserName" },
                values: new object[] { "systemAdmin@example.com", "SYSTEMADMIN@EXAMPLE.COM", "SYSTEMADMIN@EXAMPLE.COM", "AQAAAAIAAYagAAAAEGLjnwxdOjZoUf/P77ti+kRcp5qSqgr9nY76IGxpjcKA5pQaQvpkyyYlvbYI5Che5Q==", "systemAdmin@example.com" });
        }
    }
}
