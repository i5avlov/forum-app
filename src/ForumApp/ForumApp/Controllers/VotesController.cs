using ForumApp.Core.Services.Contracts;
using ForumApp.Data.Models.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ForumApp.Controllers
{
    public class VotesController : Controller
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
            //string? loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            //if (loggedUserId == null)
            //{
            //    return Unauthorized();
            //}

            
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
                await this.votesService.VoteAsync(commentId, "cf537215-9b9d-4190-aa15-47b12e0f2f19", voteType); 
                return RedirectToAction("Discussion", "Discussions", new { Id = discussionId });
            }
            catch
            {
                return BadRequest(); 
            }
        }

      
    }
}
