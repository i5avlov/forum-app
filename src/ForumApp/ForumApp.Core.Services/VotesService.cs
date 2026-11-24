using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using ForumApp.Data.Models;
using ForumApp.Data.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Core.Services
{
    public class VotesService : IVotesService
    {

        private readonly ForumAppContext context;

        public VotesService(ForumAppContext context)
        {
            this.context = context;
        } 

        public async Task VoteAsync(int commentId, string voterUserId, VoteType voteType) 
        {
            bool entityExists = await this.context.Votes
                .AnyAsync(v => v.CommentId == commentId && v.VoterUserId == voterUserId);
            if (entityExists == true) 
            {
                return; 
            }
            Vote entity = new Vote()
            {
                CommentId = commentId,
                VoterUserId = voterUserId,
                VoteType = voteType, 
                CreatedAt = DateTime.Now 
            };

            await this.context.Votes.AddAsync(entity);
            await this.context.SaveChangesAsync(); 
        }
    }
}
