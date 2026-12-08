using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForumApp.Controllers
{
    [Authorize] 
    public class BaseController : Controller
    {
        
    }
}
