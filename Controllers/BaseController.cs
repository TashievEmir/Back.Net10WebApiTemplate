using BackTemplate.Net10.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BackTemplate.Net10.Controllers
{
    [Controller]
    public class BaseController : ControllerBase
    {
        public Account Account => (Account)HttpContext.Items["Account"];
    }
}
