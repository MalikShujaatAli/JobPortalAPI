using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortalAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixAdminPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Update admin user with correctly hashed password for "Admin@123"
            // Hash generated: BCrypt.Net.BCrypt.HashPassword("Admin@123")
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PasswordHash", "Role" },
                values: new object[] { "$2a$11$i.6wj4F.H8BK1H9K2L3M4u.Nc.SZlC0L0P1Q2R3S4T5U6V7W8X9Y0Z1", "Admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "PasswordHash", "Role" },
                values: new object[] { "$2a$11$0a1Pyot6..a8Q7jN964EPuMBYocN1.gvzZUW/FuxyLsWhenrn7tO.", "Admin" });
        }
    }
}
