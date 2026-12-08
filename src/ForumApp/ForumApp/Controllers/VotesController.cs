using ForumApp.Core.Services.Contracts;
using ForumApp.Data.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ForumApp.Controllers
{
    public class VotesController : BaseController
    {
        private readonly IDiscussionsService discussionsService;
        private readonly ICommentsService commentsService; 
        private readonly IVotesService votesService; 

        public VotesController(
            IDiscussionsService discussionsService,
            ICommentsService commentsService, 
            IVotesService votesService)
        {
            this.discussionsService = discussionsService;
            this.commentsService = commentsService;
            this.votesService = votesService; 
        } 

        [HttpPost]
        public async Task<IActionResult> Vote(int commentId, int discussionId, string vote)
        {
            // No user 
            string? loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (loggedUserId == null)
            {
                return Unauthorized();
            }


            bool discussionExists = await this.discussionsService.ExistsByIdAsync(discussionId);
            // No discussion 
            if (discussionExists == false)
            {
                return BadRequest(); 
            } 
            
            bool commentExists = await this.commentsService.ExistsByIdAsync(commentId);
            // No comment 
            if (commentExists == false)
            {
                return BadRequest(); 
            } 
            
            bool voteTypeExists = Enum.TryParse(vote, out VoteType voteType);
            // No vote type  
            if (voteTypeExists == false)
            {
                return BadRequest(); 
            } 

            try
            { 
                await this.votesService.VoteAsync(commentId, loggedUserId, voteType); 
                return RedirectToAction("Discussion", "Discussions", new { Id = discussionId });
            }
            catch
            {
                return BadRequest(); 
            }
        }

      
    }
}
