using ForumApp.Core.Models.Comment;
using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Models.User;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using ForumApp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Core.Services
{
    public class DiscussionsService : IDiscussionsService
    {
        private readonly ForumAppContext context;

        public DiscussionsService(ForumAppContext context)
        {
            this.context = context; 
        } 

        public async Task CreateAsync(DiscussionCreateFormModel model, string openerUserId)
        {
            Discussion entity = new Discussion()
            {
                Title = model.Title, 
                Description = model.Description, 
                CategoryId = model.CategoryId, 
                OpenerUserId = openerUserId 
            };

            await this.context.Discussions.AddAsync(entity);
            await this.context.SaveChangesAsync(); 
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await this.context.Discussions.AnyAsync(d => d.Id == id); 
        }

        public async Task<IEnumerable<DiscussionIndexViewModel>> GetAllAsync()
        {
            return await this.context.Discussions
                .Select(d => new DiscussionIndexViewModel()
                { 
                    Id = d.Id, 
                    Title = d.Title, 
                    CommentsCount = d.Comments.Count(), 
                    OpenerUser = new UserViewModel()
                    { 
                        Id = d.OpenerUser.Id, 
                        Name = $"{d.OpenerUser.FirstName} {d.OpenerUser.LastName}" 
                    }
                })
                .ToListAsync(); 
        }

        public async Task<DiscussionViewModel> GetByIdAsync(int id)
        {
            return await this.context.Discussions
                .Where(d => d.Id == id)
                .Select(d => new DiscussionViewModel()
                {
                    Id = d.Id,
                    Title = d.Title, 
                    Description = d.Description, 
                    Comments = d.Comments
                        .Select(c => new CommentViewModel()
                        {
                            Id = c.Id,
                            Text = c.Text, 
                            AuthorUser = new UserViewModel()
                            {
                                Id = c.AuthorUser.Id,
                                Name = $"{c.AuthorUser.FirstName} {c.AuthorUser.LastName}"
                            }
                        })
                        .ToList()
                })
                .FirstAsync(); 
        }
    }
}
