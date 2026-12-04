using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ForumApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class DiscussionsSeeded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Discussions",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "OpenerUserId", "Title" },
                values: new object[,]
                {
                    { 1, 5, new DateTime(2026, 12, 1, 10, 26, 0, 0, DateTimeKind.Utc), "Digital marketing agency here, we systematically tested 12 different ai tools for content creation over 6 months for actual client work. Here's brutally honest assessment with real data not promises. AI writing tools like jasper, copy.ai and chatgpt are good for brainstorming and overcoming blank page, creating quick variations of existing content. Bad for maintaining brand voice, strategic messaging that connects, emotional connection with audience. Verdict is useful starting point only not finished product. Time savings maybe 20% if you count all the editing time required. AI image tools like midjourney and dall-e are good for concept exploration and mood boards for creative direction. Bad for client-ready final assets and consistent branding across pieces. Verdict is creative exploration tool not production tool at all. Time savings minimal since still need actual designer. AI video tools like synthesia and pictory are good for quick educational content and internal communications. Bad for emotional storytelling and sales content that converts. Verdict is very limited specific use cases only. Time savings 40% but only for appropriate content types. What actually saved most time across everything was blotato for content distribution automation with 60% time savings on all distribution mechanics. Way more impactful than any ai content generation tools we tested. Bottom line after 6 months is ai tools are genuinely useful for specific narrow tasks but absolutely won't replace human strategic thinking and creativity anytime soon. Use them selectively and intelligently not universally for everything.", "60d9f8d2-60be-4022-a21c-9cb348e2df32", "Ai tools for content creation tested by digital marketing agency, brutally honest review" },
                    { 2, 6, new DateTime(2026, 12, 3, 15, 2, 0, 0, DateTimeKind.Utc), "Hey, I have a PSP, and I seem to be much more interested in trying a lot of game libraries from different eras. I'm thinking about getting more handheld consoles. I'm thinking of getting a PS Vita on Buyee. Is it worth it, since I already have a PSP? The 3DS seems kind of expensive right now.", "707e60ab-9fb8-4216-af05-fdc9ba46f12f", "What console can you buy for 100 dollars??" },
                    { 3, 4, new DateTime(2026, 10, 1, 4, 6, 0, 0, DateTimeKind.Utc), "I can’t see the hype here. It’s good it’s free on Netflix. There doesn’t seem to be much build up to this fight. I’ve always been a Fury fan and been into boxing for years but I don’t really feel that bothered about this fight. Genuinely think they’re both past their best by a long shot. Fury had a good run up until the Usyk fights and I feel Joshua is a broken man he’s been like that for a while, he looked piss poor in the recent Prenga fight. I think Fury wins the fight what are your predictions?", "60d9f8d2-60be-4022-a21c-9cb348e2df32", "How big is Fury vs Joshua?" },
                    { 4, 6, new DateTime(2026, 11, 11, 20, 12, 0, 0, DateTimeKind.Utc), "I am a college student on what we'll call a seriously tight budget, but I love listening to music and have been wanting to get a set of nice bookshelf speakers for a long time now. I've done my fair bit of research (and a lot of drooling over the stuff on here), and from what I've heard they are great speakers for the price point. All the speakers I've been able to find by them have rave reviews on Amazon and everywhere else, but I've never seen them in this sub.Edit: Just clarifying, I'm not looking for purchase help here, I plan on getting the speakers based off my research and budget, I'm just wondering if there's a reason I've never seen them turn up around here.", "60d9f8d2-60be-4022-a21c-9cb348e2df32", "What are your opinions on Edifier speakers?" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Discussions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Discussions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Discussions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Discussions",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
