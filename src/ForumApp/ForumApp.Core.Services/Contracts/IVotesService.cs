using ForumApp.Data.Models.Enums;

namespace ForumApp.Core.Services.Contracts
{
    public interface IVotesService 
    {
        Task VoteAsync(int commentId, string voterUserId, VoteType voteType); 
    }
}
