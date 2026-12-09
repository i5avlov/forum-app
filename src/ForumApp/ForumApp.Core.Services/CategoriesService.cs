using ForumApp.Core.Models.Category;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Core.Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly ForumAppContext context;

        public CategoriesService(ForumAppContext context)
        {
            this.context = context;
        } 

        public async Task<IEnumerable<CategoryViewModel>> GetAllAsync()
        {
            return await this.context
                .Categories
                .Select(c => new CategoryViewModel()
                { 
                    Id = c.Id, 
                    Name = c.Name, 
                    DiscussionsCount = c.Discussions.Count() 
                })
                .ToListAsync(); 
        }
    }
}
