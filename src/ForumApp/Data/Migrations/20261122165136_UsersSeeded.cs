using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ForumApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class UsersSeeded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Birthdate", "ConcurrencyStamp", "CountryId", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "60d9f8d2-60be-4022-a21c-9cb348e2df32", 0, new DateOnly(1989, 12, 7), "1ac5b666-3b83-45f2-9e00-b6acb75ae5d5", 4, "marina@softuni.bg", true, "Marina", "Marinova", false, null, "MARINA@SOFTUNI.BG", "MARINA@SOFTUNI.BG", "AQAAAAIAAYagAAAAEGIE25a4FOeVimmAUpWmuDqAk7SxzVd/DHBpCdhqt3Au0brIqo4g2jxDxyCE1iixAA==", null, false, "f0d57bb1-3f5a-4719-899d-99459680ee63", false, "marina@softuni.bg" },
                    { "707e60ab-9fb8-4216-af05-fdc9ba46f12f", 0, new DateOnly(2008, 11, 17), "2f1f954e-7126-4719-bc57-4efca30d1fe7", 1, "ivan@softuni.bg", true, "Ivan", "Ivanov", false, null, "IVAN@SOFTUNI.BG", "IVAN@SOFTUNI.BG", "AQAAAAIAAYagAAAAEKab0X8sFjhQw6cHbGAxAxyoUawFDpKjpPt4t827k4xjliGhm9JJdpZCZIGmexuB1g==", null, false, "f83a5a86-cac2-4546-80ab-c8eb32fddf57", false, "ivan@softuni.bg" },
                    { "cf537215-9b9d-4190-aa15-47b12e0f2f19", 0, new DateOnly(1963, 11, 27), "73c33512-1727-4e98-b11a-b29aaab9d764", 2, "stancho@softuni.bg", true, "Stancho", "Stanchev", false, null, "STANCHO@SOFTUNI.BG", "STANCHO@SOFTUNI.BG", "AQAAAAIAAYagAAAAEGGc8DzXrB34ihkeOQrQjXBNbURI0b1KA2CU3U4eH9CZMz7qXrixfCGttYKZSQl4Sw==", null, false, "e1a294f7-3c17-4129-9b8c-b39c52bbf91f", false, "stancho@softuni.bg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "60d9f8d2-60be-4022-a21c-9cb348e2df32");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "707e60ab-9fb8-4216-af05-fdc9ba46f12f");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "cf537215-9b9d-4190-aa15-47b12e0f2f19");
        }
    }
}
