using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using ForumApp.Data.Models;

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
    }
}
