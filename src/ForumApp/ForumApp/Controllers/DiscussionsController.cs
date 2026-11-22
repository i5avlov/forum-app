using ForumApp.Core.Models.Category;
using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ForumApp.Controllers
{
    public class DiscussionsController : Controller
    {
        private readonly ForumAppContext context;
        private readonly IDiscussionsService discussionsService; 

        public DiscussionsController(
            ForumAppContext context, 
            IDiscussionsService discussionsService) 
        {
            this.context = context;
            this.discussionsService = discussionsService; 
        } 

        [HttpGet]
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
                //string loggedUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier)
                //    // No user 
                //    ?? throw new ArgumentNullException(); 
                var category = await this.context.Categories.FirstOrDefaultAsync(c => c.Id == model.CategoryId)
                    // No category 
                    ?? throw new ArgumentOutOfRangeException(); 
                await this.discussionsService.CreateAsync(model, "60d9f8d2-60be-4022-a21c-9cb348e2df32"); 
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

        public async Task<IActionResult> Discussion(int id)
        {
            try
            {
                DiscussionViewModel model = await this.discussionsService.GetByIdAsync(id);
                return View(model);
            } 
            catch (InvalidOperationException ex)
            {
                // No discussion 
                return NotFound(); 
            }
        }
    }
}
