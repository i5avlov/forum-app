using ForumApp.Core.Models.Category;
using ForumApp.Core.Models.Discussion;

namespace ForumApp.Core.Services.Contracts
{
    public interface ICategoriesService
    {
        Task<IEnumerable<CategoryViewModel>> GetAllAsync();

        Task<CategoryDetailsViewModel> GetDetailsByIdAsync(int categoryId); 
    }
}
