using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ForumApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class UsersReseeded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "60d9f8d2-60be-4022-a21c-9cb348e2df32",
                columns: new[] { "Birthdate", "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { new DateOnly(1989, 10, 2), "441cdb1e-37a5-4501-b5ab-1df31502cbd6", "AQAAAAIAAYagAAAAEHKTh6ANDtJrpTqC62VYq4yj36YTxIeJfoTkq2GJWkm/z5bSm7ZJBhTINqTG34h6Zg==", "7f6c54a4-ac56-43e1-aa1d-50e079841a7b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "707e60ab-9fb8-4216-af05-fdc9ba46f12f",
                columns: new[] { "Birthdate", "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { new DateOnly(2008, 3, 21), "2007fa3b-752e-4a35-82a6-ff6d60af3fcb", "AQAAAAIAAYagAAAAEDoeudc5H81ZRjaaRKmYTo4sPpNg1Ok+U43uizvcgYretwzN49ateDW52ohBLiECMw==", "b915b8ec-245b-49e8-86d9-b0e63149af7b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "cf537215-9b9d-4190-aa15-47b12e0f2f19",
                columns: new[] { "Birthdate", "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { new DateOnly(1963, 12, 10), "8cc7a4fe-9be2-41df-a86c-874d9bff1008", "AQAAAAIAAYagAAAAECw8g9hoYo/uxYBOqE6xWRdYuWdTOTXOCghw2N4YbZ9e+Zetda1+fOI9ZMxLtaQJNA==", "0fb547e5-bd54-4cc1-86e1-9c87cdc784cd" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "60d9f8d2-60be-4022-a21c-9cb348e2df32",
                columns: new[] { "Birthdate", "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { new DateOnly(1989, 12, 7), "1ac5b666-3b83-45f2-9e00-b6acb75ae5d5", "AQAAAAIAAYagAAAAEGIE25a4FOeVimmAUpWmuDqAk7SxzVd/DHBpCdhqt3Au0brIqo4g2jxDxyCE1iixAA==", "f0d57bb1-3f5a-4719-899d-99459680ee63" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "707e60ab-9fb8-4216-af05-fdc9ba46f12f",
                columns: new[] { "Birthdate", "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { new DateOnly(2008, 11, 17), "2f1f954e-7126-4719-bc57-4efca30d1fe7", "AQAAAAIAAYagAAAAEKab0X8sFjhQw6cHbGAxAxyoUawFDpKjpPt4t827k4xjliGhm9JJdpZCZIGmexuB1g==", "f83a5a86-cac2-4546-80ab-c8eb32fddf57" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "cf537215-9b9d-4190-aa15-47b12e0f2f19",
                columns: new[] { "Birthdate", "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { new DateOnly(1963, 11, 27), "73c33512-1727-4e98-b11a-b29aaab9d764", "AQAAAAIAAYagAAAAEGGc8DzXrB34ihkeOQrQjXBNbURI0b1KA2CU3U4eH9CZMz7qXrixfCGttYKZSQl4Sw==", "e1a294f7-3c17-4129-9b8c-b39c52bbf91f" });
        }
    }
}
