using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaaPinden.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAdminSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Fjern admin-rollen
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d5e8b2a1-9c74-4e0b-8d36-5c2a1f7e9b40");

            // Fjern kommentarer til velkomstopslaget
            migrationBuilder.Sql(
                "DELETE FROM [Comment] WHERE PostID = 1");

            // Fjern likes til velkomstopslaget
            migrationBuilder.Sql(
                "DELETE FROM [Like] WHERE PostID = 1");

            // Fjern selve velkomstopslaget
            migrationBuilder.DeleteData(
                table: "_posts",
                keyColumn: "PostID",
                keyValue: 1);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "d5e8b2a1-9c74-4e0b-8d36-5c2a1f7e9b40", "e6c19d42-5a70-4b83-9e21-7d04a6f8c351", "admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "_posts",
                columns: new[] { "PostID", "ApplicationUserID", "Author", "Content", "CreatedAt", "Image", "Title", "Video" },
                values: new object[] { 1, null, "Admin", "Dette er den første post på PaaPinden. Vi håber, du vil nyde at dele dine strikkeoplevelser her!", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Velkommen til PaaPinden!", null });
        }
    }
}
