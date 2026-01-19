using BackTemplate.Net10.Data;
using BackTemplate.Net10.Entities;
using BackTemplate.Net10.Models.Routes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackTemplate.Net10.Controllers
{
    [Route("api/v1/[controller]/[action]")]
    [ApiController]
    public class RoutesController : BaseController
    {
        private readonly DataContext _context;
        public RoutesController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult GetAll()
        {
            var routes = _context.Routes.Include(r => r.Roles).Select(s => new { s.Id, s.Path, Roles = s.Roles.Select(sr => new { sr.Id, sr.Name }) });
            return Ok(routes);
        }

        [HttpPost]
        public ActionResult Create(CreateRouteRequest model)
        {
            var account = new ApiRoute
            {
                Path = model.Path
            };
            _context.Routes.Add(account);
            _context.SaveChanges();
            return Ok(account);
        }

        [HttpPut]
        public ActionResult Update(UpdateRoutesRequest updatedRoute)
        {
            var route = _context.Routes.FirstOrDefault(r => r.Id == updatedRoute.Id);
            if (route == null) return BadRequest();

            route.Path = updatedRoute.Path;
            route.Ref1Id = updatedRoute.Ref1Id;
            _context.SaveChanges();
            return Ok(route);
        }

        [HttpDelete]
        public ActionResult Delete(int routeId)
        {
            var route = _context.Routes.FirstOrDefault(r => r.Id == routeId);
            if (route == null) return BadRequest();

            _context.Routes.Remove(route);
            _context.SaveChanges();
            return Ok(route);
        }
    }
}
