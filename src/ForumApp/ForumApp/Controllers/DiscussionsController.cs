using ForumApp.Core.Models.Category;
using ForumApp.Core.Models.Comment;
using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ForumApp.Controllers
{
    public class DiscussionsController : BaseController
    {
        private readonly ForumAppContext context;
        private readonly IDiscussionsService discussionsService; 
        private readonly ICommentsService commentsService; 

        public DiscussionsController(
            ForumAppContext context, 
            IDiscussionsService discussionsService, 
            ICommentsService commentsService) 
        {
            this.context = context;
            this.discussionsService = discussionsService;
            this.commentsService = commentsService; 
        } 

        [HttpGet]
        [AllowAnonymous] 
        public async Task<IActionResult> Index()
        {
            try
            {
                IEnumerable<DiscussionIndexViewModel> model = await this.discussionsService.GetAllAsync(); 
                return View(model); 
            }
            catch
            {
                return BadRequest(); 
            } 
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            IEnumerable<CategoryViewModel> categories = await this.context 
                .Categories
                .Select(c => new CategoryViewModel()
                { 
                    Id = c.Id, 
                    Name = c.Name 
                })
                .ToListAsync();
            DiscussionCreateFormModel model = new DiscussionCreateFormModel(); 
            model.Categories = categories; 
            
            return View(model); 
        }

        [HttpPost]
        public async Task<IActionResult> Add(DiscussionCreateFormModel model) 
        {
            if (ModelState.IsValid == false)
            {
                IEnumerable<CategoryViewModel> categories = await this.context
                    .Categories
                    .Select(c => new CategoryViewModel()
                    {
                        Id = c.Id,
                        Name = c.Name
                    })
                    .ToListAsync();
                model.Categories = categories;
                return View(model); 
            }
            
            try
            {
                string loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier)
                    // No user 
                    ?? throw new ArgumentNullException();
                var category = await this.context.Categories.FirstOrDefaultAsync(c => c.Id == model.CategoryId)
                    // No category 
                    ?? throw new ArgumentOutOfRangeException(); 
                await this.discussionsService.CreateAsync(model, loggedUserId); 
                return RedirectToAction(nameof(Index)); 
            }
            catch (ArgumentOutOfRangeException ae)
            {
                return BadRequest(); 
            }
            catch (ArgumentNullException ae)
            {
                return Unauthorized(); 
            } 
            catch
            {
                return BadRequest(); 
            } 
        }

        [AllowAnonymous] 
        [HttpGet]
        public async Task<IActionResult> Discussion(int id)
        {
            try
            {
                DiscussionViewModel model = await this.discussionsService.GetByIdAsync(id); 

                string? loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier); 
                // When user is logged in the user id is sent to the view 
                model.LoggedUserId = loggedUserId ?? string.Empty; 

                return View(model);
            } 
            catch (InvalidOperationException ex)
            {
                // No discussion 
                return NotFound(); 
            }
        }

        [HttpPost]
        public async Task<IActionResult> Discussion(DiscussionViewModel model)
        {
            bool discussionExists = await this.discussionsService.ExistsByIdAsync(model.Id);
            if (discussionExists == false)
            {
                return BadRequest();
            }
            if (ModelState.IsValid == false)
            {
                model.OpenerUser = await this.discussionsService.GetOpenerUserByDiscussionIdAsync(model.Id);
                model.Comments = await this.commentsService.GetAllByDiscussionIdAsync(model.Id);
                return View(model);
            }
            string? loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (loggedUserId == null)
            {
                return Unauthorized();
            }
            try
            {
                await this.commentsService.AddAsync(
                    model.CommentFormModel.CommentText, 
                    loggedUserId, 
                    model.CommentFormModel.DiscussionId); 
                return RedirectToAction(nameof(Discussion), new { Id = model.Id }); 
            }
            catch (Exception ex)
            {
                return View(model); 
            }
        }
    }
}
