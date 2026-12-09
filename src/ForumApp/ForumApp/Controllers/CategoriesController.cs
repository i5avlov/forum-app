using ForumApp.Core.Models.Category;
using ForumApp.Core.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ForumApp.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoriesService categoriesService;

        public CategoriesController(ICategoriesService categoriesService)
        {
            this.categoriesService = categoriesService;
        } 

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<CategoryViewModel> model = await this.categoriesService.GetAllAsync(); 
            return View(model); 
        }
    }
}