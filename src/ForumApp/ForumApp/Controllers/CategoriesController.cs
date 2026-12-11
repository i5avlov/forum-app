using ForumApp.Core.Models.Category;
using ForumApp.Core.Models.Discussion;
using ForumApp.Core.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ForumApp.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoriesService categoriesService;
        private readonly IDiscussionsService discussionsService; 

        public CategoriesController(
            ICategoriesService categoriesService, 
            IDiscussionsService discussionsService)
        {
            this.categoriesService = categoriesService;
            this.discussionsService = discussionsService; 
        } 

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<CategoryViewModel> model = await this.categoriesService.GetAllAsync(); 
            return View(model); 
        }

        [HttpGet]
        public async Task<IActionResult> Category(int id) 
        {
            CategoryDetailsViewModel model = await this.categoriesService.GetDetailsByIdAsync(id); 
            model.Discussions = await this.discussionsService.GetAllByCategoryIdAsync(id); 
            return View(model); 
        }
    }
}