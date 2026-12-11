using ForumApp.Core.Models.Category;
using ForumApp.Core.Models.Comment;
using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Models.User;
using ForumApp.Core.Models.Vote;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using ForumApp.Data.Models;
using ForumApp.Data.Models.Enums;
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
                    OpenerUser = MapUser(d.OpenerUser), 
                    Category = new CategoryViewModel()
                    { 
                        Id = d.CategoryId, 
                        Name = d.Category.Name 
                    } 
                })
                .ToListAsync(); 
        }

        public async Task<IEnumerable<DiscussionIndexViewModel>> GetAllByCategoryIdAsync(int categoryId)
        {
            return await this.context
                .Discussions
                .Where(d => d.CategoryId == categoryId)
                .Select(d => new DiscussionIndexViewModel()
                { 
                    Id = d.Id, 
                    Title = d.Title, 
                    CommentsCount = d.Comments.Count(), 
                    OpenerUser = MapUser(d.OpenerUser)
                })
                .ToListAsync(); 
        }

        public async Task<IEnumerable<DiscussionIndexViewModel>> GetAllCommentedByUserIdAsync(string userId)
        {
            return await this.context
                .Discussions
                .Where(d => d.Comments.Any(c => c.AuthorUserId == userId))
                .Select(d => new DiscussionIndexViewModel()
                {
                    Id = d.Id,
                    Title = d.Title,
                    OpenerUser = MapUser(d.OpenerUser) 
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
                    OpenerUser = new UserViewModel()
                    {
                        Id = d.OpenerUser.Id, 
                        Name = $"{d.OpenerUser.FirstName} {d.OpenerUser.LastName}"
                    }, 
                    Comments = d.Comments
                        .Select(c => new CommentViewModel()
                        {
                            Id = c.Id,
                            Text = c.Text, 
                            Votes = new VoteViewModel()
                            { 
                                PositiveCount = c.Votes
                                    .Where(v => v.VoteType == VoteType.Positive)
                                    .Count(), 
                                NegativeCount = c.Votes
                                    .Where(v => v.VoteType == VoteType.Negative)
                                    .Count() 
                            }, 
                            AuthorUser = new UserViewModel()
                            {
                                Id = c.AuthorUser.Id,
                                Name = $"{c.AuthorUser.FirstName} {c.AuthorUser.LastName}"
                            }
                        })
                        .ToList(), 
                    CommentFormModel = new CommentFormModel()
                    { 
                        DiscussionId = d.Id 
                    }
                })
                .FirstAsync(); 
        }

        public async Task<UserViewModel?> GetOpenerUserByDiscussionIdAsync(int discussionId)
        {
            return await this.context.Discussions
                .Where(d => d.Id == discussionId)
                .Select(d => new UserViewModel()
                {
                    Id = d.OpenerUser.Id,
                    Name = d.OpenerUser.FirstName + " " + d.OpenerUser.LastName
                })
                .FirstOrDefaultAsync(); 
        }

        private static UserViewModel MapUser(ApplicationUser openerUser)
        {
            return new UserViewModel()
            {
                Id = openerUser.Id,
                Name = $"{openerUser.FirstName} {openerUser.LastName}"
            };
        }
    }
}
