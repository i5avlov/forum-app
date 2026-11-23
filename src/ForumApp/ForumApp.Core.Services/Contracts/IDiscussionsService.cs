using ForumApp.Core.Models.Discussion;

namespace ForumApp.Core.Services.Contracts
{
    public interface IDiscussionsService 
    {
        Task CreateAsync(DiscussionCreateFormModel model, string openerUserId);

        Task<IEnumerable<DiscussionIndexViewModel>> GetAllAsync(); 

        Task<DiscussionViewModel> GetByIdAsync(int id);

        Task<bool> ExistsByIdAsync(int id); 
    }
}
