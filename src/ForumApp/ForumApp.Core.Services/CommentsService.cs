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

        public async Task<CommentUpdateModel> GetUpdateAsync(int id)
        {
            return await this.context
                .Comments
                .Where(c => c.Id == id)
                .Select(c => new CommentUpdateModel()
                {
                    Id = c.Id, 
                    Text = c.Text, 
                    DiscussionTitle = c.Discussion.Title 
                })
                .FirstAsync(); 
        }

        public async Task<bool> UpdateAsync(CommentUpdateModel model)
        {
            Comment? entity = await this.context
                .Comments
                .FindAsync(model.Id);
            if (entity == null)
            {
                return false; 
            }
            entity.Text = model.Text;
            return await this.context.SaveChangesAsync() == 1; 
        }

        public async Task<bool> IsUserAuthorAsync(string userId, int commentId)
        {
            Comment? entity = await this.context
                .Comments
                .FindAsync(commentId);
            if (entity == null)
            {
                return false;
            }
            return entity.AuthorUserId == userId; 
        }

        public async Task<int?> GetDiscussionIdAsync(int commentId)
        {
            Comment? entity = await this.context
                .Comments
                .FindAsync(commentId);
            return entity?.DiscussionId; 
        }
    }
}
