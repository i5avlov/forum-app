using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Models.User;
using ForumApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ForumApp.Controllers
{
    public class UsersController : BaseController
    {
        private readonly ForumAppContext context;

        public UsersController(ForumAppContext context)
        {
            this.context = context; 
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
            IEnumerable<DiscussionIndexViewModel> model = await this.context
                .Discussions 
                .Where(d => d.Comments.Any(c => c.AuthorUserId == loggedUserId)) 
                .Select(d => new DiscussionIndexViewModel()
                {
                    Id = d.Id,
                    Title = d.Title, 
                    OpenerUser = new UserViewModel()
                    { 
                        Id = d.OpenerUserId, 
                        Name = $"{d.OpenerUser.FirstName} {d.OpenerUser.LastName}" 
                    }
                })
                .ToListAsync(); 
            return View(model); 
        }
    }
}
