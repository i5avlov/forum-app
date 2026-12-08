using ForumApp.Core.Models.Comment;
using ForumApp.Core.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ForumApp.Controllers
{
    public class CommentsController : Controller
    {
        private readonly ICommentsService commentsService;

        public CommentsController(ICommentsService commentsService) 
        {
            this.commentsService = commentsService;
        } 

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string? loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (loggedUserId == null)
            {
                return Unauthorized();
            } 
            if (await this.commentsService.IsUserAuthorAsync(loggedUserId, id) == false)
            {
                return Unauthorized(); 
            }
            CommentUpdateModel model = await this.commentsService.GetUpdateAsync(id); 
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CommentUpdateModel model) 
        {
            if (ModelState.IsValid == false)
            {
                return View(); 
            } 

            string? loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (loggedUserId == null)
            {
                return Unauthorized();
            }
            if (await this.commentsService.IsUserAuthorAsync(loggedUserId, model.Id) == false)
            {
                return Unauthorized();
            }
            if (await this.commentsService.ExistsByIdAsync(model.Id) == false)
            {
                return BadRequest(); 
            }

            await this.commentsService.UpdateAsync(model);
            int? discussionId = await this.commentsService.GetDiscussionIdAsync(model.Id); 

            return RedirectToAction("Discussion", "Discussions", new { Id = discussionId }); 
        }
    }
}
