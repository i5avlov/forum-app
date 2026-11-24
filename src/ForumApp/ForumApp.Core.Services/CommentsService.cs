using ForumApp.Core.Models.Comment;
using ForumApp.Core.Models.User;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using ForumApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Core.Services
{
    public class CommentsService : ICommentsService
    {
        private readonly ForumAppContext context;

        public CommentsService(ForumAppContext context) 
        {
            this.context = context; 
        }

        public async Task AddAsync(string text, string authorUserId, int discussionId)
        {
            Comment entity = new Comment()
            {
                Text = text, 
                AuthorUserId = authorUserId, 
                DiscussionId = discussionId 
            };

            await this.context.Comments.AddAsync(entity);
            await this.context.SaveChangesAsync(); 
        }

        public async Task<IEnumerable<CommentViewModel>> GetAllByDiscussionIdAsync(int discussionId)
        {
            return await this.context.Comments
                .Where(c => c.DiscussionId == discussionId)
                .OrderBy(c => c.CreatedAt) 
                .Select(c => new CommentViewModel()
                { 
                    Id = c.Id, 
                    Text = c.Text, 
                    AuthorUser = new UserViewModel()
                    { 
                        Id = c.AuthorUser.Id, 
                        Name= c.AuthorUser.FirstName + " " + c.AuthorUser.LastName 
                    }
                }) 
                .ToListAsync(); 
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await this.context.Comments.AnyAsync(c => c.Id == id);
        } 
    }
}
