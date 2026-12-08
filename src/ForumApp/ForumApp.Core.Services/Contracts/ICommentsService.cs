using ForumApp.Core.Models.Comment;

namespace ForumApp.Core.Services.Contracts
{
    public interface ICommentsService 
    {
        Task AddAsync(string text, string authorUserId, int discussionId);

        Task<IEnumerable<CommentViewModel>> GetAllByDiscussionIdAsync(int discussionId);

        Task<bool> ExistsByIdAsync(int id);

        Task<bool> IsUserAuthorAsync(string userId, int commentId); 

        Task<CommentUpdateModel> GetUpdateAsync(int id);

        Task<bool> UpdateAsync(CommentUpdateModel model);

        Task<int?> GetDiscussionIdAsync(int commentId); 
    }
}
