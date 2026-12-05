using ForumApp.Data.Models;

namespace ForumApp.Data.Seed
{
    public static class CommentsSeed
    {
        public static IEnumerable<Comment> Comments = new List<Comment>()
        { 
            new Comment()
            { 
                Id = 1, 
                Text = "Well, you can afford some of the Evercade hardware. The VS-R is a bit over $100 and is really fun. Their cheapest handhelds should be under $100.", 
                AuthorUserId = "60d9f8d2-60be-4022-a21c-9cb348e2df32", 
                DiscussionId = 2, 
                CreatedAt = new DateTime(2026, 12, 04, 10, 26, 00, DateTimeKind.Utc)
                
            },

            new Comment()
            {
                Id = 2,
                Text = "They are seen as a bit of a PC speaker and thats possibly why they are not talked about here so much. They look really nice with the wood veneer. I doubt they are all show and no go.",
                AuthorUserId = "707e60ab-9fb8-4216-af05-fdc9ba46f12f",
                DiscussionId = 4,
                CreatedAt = new DateTime(2026, 11, 11, 22, 28, 00, DateTimeKind.Utc)
                
            },

            new Comment()
            {
                Id = 3,
                Text = "The fine folks on Amazon reviews seem to think they sound pretty good I get the pc speaker thing, I guess they’re just not quite on the level as a lot of the stuff in this sub",
                AuthorUserId = "60d9f8d2-60be-4022-a21c-9cb348e2df32",
                DiscussionId = 4,
                CreatedAt = new DateTime(2026, 11, 12, 14, 46, 00, DateTimeKind.Utc)
                
            },

            new Comment()
            {
                Id = 4,
                Text = "During your research did you stumble across Digital Stereophony on youtube? They compare speakers in a seamless manner with pretty much the same songs so you get an instant feel for the differences between speakers. The newer videos have the source song as a third part of the comparison. There's a few Edifiers compared against some more popular speakers. The site does seem dedicated to the smaller, desktop market. I'm not affiliated with the site, I just admire the time and dedication involved with the project.",
                AuthorUserId = "cf537215-9b9d-4190-aa15-47b12e0f2f19",
                DiscussionId = 4,
                CreatedAt = new DateTime(2026, 11, 12, 15, 11, 00, DateTimeKind.Utc)
                
            },

            new Comment()
            {
                Id = 5,
                Text = "The lack of coverage and build up is really strange. Maybe they feel like they don't have to sell it because everyone going to watch it on netflix anyway. But I wont believe it's really happening until I see Fury do his ring walk. If Fury does pull out though, I wouldn't mind seeing Wilder AJ, so win win.",
                AuthorUserId = "cf537215-9b9d-4190-aa15-47b12e0f2f19",
                DiscussionId = 3,
                CreatedAt = new DateTime(2026, 10, 02, 09, 14, 00, DateTimeKind.Utc)
                
            },

            new Comment()
            {
                Id = 6,
                Text = "The lack of build up is baffling to me haven’t seen a fight build up this flat for ages for 2 big names.",
                AuthorUserId = "60d9f8d2-60be-4022-a21c-9cb348e2df32",
                DiscussionId = 3,
                CreatedAt = new DateTime(2026, 10, 02, 11, 52, 00, DateTimeKind.Utc)
                
            },

            new Comment()
            {
                Id = 7,
                Text = "It’s several years too late. Should have happened in 2018/2019 before AJ lost to Ruiz I don’t see much hype on the usual YouTube channels I follow either",
                AuthorUserId = "707e60ab-9fb8-4216-af05-fdc9ba46f12f",
                DiscussionId = 3,
                CreatedAt = new DateTime(2026, 12, 03, 16, 21, 00, DateTimeKind.Utc)
                
            },

            new Comment()
            {
                Id = 8,
                Text = "Yeah nothing much on YouTube at all. I think that Ruiz fight started the unravelling of AJ, he’s never looked too good since.",
                AuthorUserId = "cf537215-9b9d-4190-aa15-47b12e0f2f19",
                DiscussionId = 3,
                CreatedAt = new DateTime(2026, 12, 03, 22, 34, 00, DateTimeKind.Utc)
                
            } 
        }; 
    }
}
