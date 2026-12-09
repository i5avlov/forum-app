using ForumApp.Core.Models.Category;

namespace ForumApp.Core.Services.Contracts
{
    public interface ICategoriesService
    {
        Task<IEnumerable<CategoryViewModel>> GetAllAsync(); 
    }
}
