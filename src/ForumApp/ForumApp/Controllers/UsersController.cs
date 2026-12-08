using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Models.User;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ForumApp.Controllers
{
    public class UsersController : BaseController
    {
        private readonly IDiscussionsService discussionsService; 

        public UsersController(IDiscussionsService discussionsService)
        {
            this.discussionsService = discussionsService; 
        }

        public IActionResult Index()
        {
            return View();
        }

        
        public async Task<IActionResult> Dashboard()
        {
            string? loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (loggedUserId == null)
            {
                return Unauthorized();
            }
            IEnumerable<DiscussionIndexViewModel> model = await this.discussionsService.GetAllCommentedByUserIdAsync(loggedUserId); 
            return View(model); 
        }
    }
}
