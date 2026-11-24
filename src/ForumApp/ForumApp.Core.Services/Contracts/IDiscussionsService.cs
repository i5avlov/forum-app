using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Models.User;

namespace ForumApp.Core.Services.Contracts
{
    public interface IDiscussionsService 
    {
        Task CreateAsync(DiscussionCreateFormModel model, string openerUserId);

        Task<IEnumerable<DiscussionIndexViewModel>> GetAllAsync(); 

        Task<DiscussionViewModel> GetByIdAsync(int id);

        Task<UserViewModel?> GetOpenerUserByDiscussionIdAsync(int discussionId); 

        Task<bool> ExistsByIdAsync(int id); 
    }
}
