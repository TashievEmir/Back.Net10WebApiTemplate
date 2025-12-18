using Microsoft.AspNetCore.Mvc;

namespace BackTemplate.Net10.Controllers
{
    public class AccountsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
