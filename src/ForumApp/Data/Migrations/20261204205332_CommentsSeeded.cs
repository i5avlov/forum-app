using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ForumApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class CommentsSeeded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "AuthorUserId", "CreatedAt", "DiscussionId", "Text", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "60d9f8d2-60be-4022-a21c-9cb348e2df32", new DateTime(2026, 12, 4, 10, 26, 0, 0, DateTimeKind.Utc), 2, "Well, you can afford some of the Evercade hardware. The VS-R is a bit over $100 and is really fun. Their cheapest handhelds should be under $100.", null },
                    { 2, "707e60ab-9fb8-4216-af05-fdc9ba46f12f", new DateTime(2026, 11, 11, 22, 28, 0, 0, DateTimeKind.Utc), 4, "They are seen as a bit of a PC speaker and thats possibly why they are not talked about here so much. They look really nice with the wood veneer. I doubt they are all show and no go.", null },
                    { 3, "60d9f8d2-60be-4022-a21c-9cb348e2df32", new DateTime(2026, 11, 12, 14, 46, 0, 0, DateTimeKind.Utc), 4, "The fine folks on Amazon reviews seem to think they sound pretty good I get the pc speaker thing, I guess they’re just not quite on the level as a lot of the stuff in this sub", null },
                    { 4, "cf537215-9b9d-4190-aa15-47b12e0f2f19", new DateTime(2026, 11, 12, 15, 11, 0, 0, DateTimeKind.Utc), 4, "During your research did you stumble across Digital Stereophony on youtube? They compare speakers in a seamless manner with pretty much the same songs so you get an instant feel for the differences between speakers. The newer videos have the source song as a third part of the comparison. There's a few Edifiers compared against some more popular speakers. The site does seem dedicated to the smaller, desktop market. I'm not affiliated with the site, I just admire the time and dedication involved with the project.", null },
                    { 5, "cf537215-9b9d-4190-aa15-47b12e0f2f19", new DateTime(2026, 10, 2, 9, 14, 0, 0, DateTimeKind.Utc), 3, "The lack of coverage and build up is really strange. Maybe they feel like they don't have to sell it because everyone going to watch it on netflix anyway. But I wont believe it's really happening until I see Fury do his ring walk. If Fury does pull out though, I wouldn't mind seeing Wilder AJ, so win win.", null },
                    { 6, "60d9f8d2-60be-4022-a21c-9cb348e2df32", new DateTime(2026, 10, 2, 11, 52, 0, 0, DateTimeKind.Utc), 3, "The lack of build up is baffling to me haven’t seen a fight build up this flat for ages for 2 big names.", null },
                    { 7, "707e60ab-9fb8-4216-af05-fdc9ba46f12f", new DateTime(2026, 12, 3, 16, 21, 0, 0, DateTimeKind.Utc), 3, "It’s several years too late. Should have happened in 2018/2019 before AJ lost to Ruiz I don’t see much hype on the usual YouTube channels I follow either", null },
                    { 8, "cf537215-9b9d-4190-aa15-47b12e0f2f19", new DateTime(2026, 12, 3, 22, 34, 0, 0, DateTimeKind.Utc), 3, "Yeah nothing much on YouTube at all. I think that Ruiz fight started the unravelling of AJ, he’s never looked too good since.", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
