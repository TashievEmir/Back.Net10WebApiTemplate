using BackTemplate.Net10.Data;
using BackTemplate.Net10.Entities;
using BackTemplate.Net10.Models.Roles;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackTemplate.Net10.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RolesController : BaseController
    {
        private readonly DataContext _context;
        public RolesController(DataContext context)
        {
            _context = context;
        }
        [HttpGet]
        public ActionResult GetAll()
        {
            var roles = _context.Roles.Select(s => new { s.Id, s.Name, s.Description });
            return Ok(roles);
        }
        [HttpPost("/api/v1/Roles/Create")]
        public ActionResult Create(CreateRolesRequest model)
        {
            var entity = new Entities.Role
            {
                Name = model.Name.ToLower(),
                Description = model.Description
            };
            _context.Roles.Add(entity);
            _context.SaveChanges();
            return Ok(entity);
        }
        [HttpPut("/api/v1/RoleToRoutes")]
        public ActionResult Update(long roleId, List<long> routes)
        {

            var role = _context.Roles.Include(a => a.Routes).FirstOrDefault(s => s.Id == roleId);
            if (role == null) return BadRequest();
            if (routes == null) return BadRequest();

            List<ApiRoute> roleRoutes = new List<ApiRoute>();
            foreach (var routeId in routes)
            {
                var route = _context.Routes.FirstOrDefault(s => s.Id == routeId);
                if (route != null)
                {
                    roleRoutes.Add(route);
                }
            }
            role.Routes = roleRoutes;
            _context.SaveChanges();
            return Ok(new
            {
                Id = role.Id,
                Name = role.Name,
                Routes = roleRoutes.Select(r => new { r.Id, r.Path })
            });
        }
        [HttpPut("/api/v1/RoleToModules")]
        public ActionResult UpdateRoleToModules(long roleId, List<long> ref1s)
        {

            var role = _context.Roles.Include(a => a.Routes).FirstOrDefault(s => s.Id == roleId);
            if (role == null) return BadRequest();
            if (ref1s == null) return BadRequest();

            var routes = _context.Routes.Where(a => ref1s.Contains(a.Ref1Id.Value)).ToList();

            List<ApiRoute> roleRoutes = new List<ApiRoute>();
            foreach (var routeId in routes)
            {
                var route = _context.Routes.FirstOrDefault(s => s.Id == routeId.Id);
                if (route != null)
                {
                    roleRoutes.Add(route);
                }
            }
            role.Routes = roleRoutes;
            _context.SaveChanges();
            return Ok(new
            {
                Id = role.Id,
                Name = role.Name,
                Routes = roleRoutes.Select(r => new { r.Id, r.Path })
            });
        }

        [HttpPut("/api/v1/RoleDescription")]
        public ActionResult UpdateRoleDescription(UpdateRoleDescriptionRequest roleDescriptionRequest)
        {

            var role = _context.Roles.Include(a => a.Routes).FirstOrDefault(s => s.Id == roleDescriptionRequest.RoleId);
            if (role == null) return BadRequest();

            role.Description = roleDescriptionRequest.Description;
            _context.SaveChanges();
            return Ok(new
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            });
        }

        [HttpDelete("/api/v1/Roles/Delete")]
        public ActionResult DeleteRole(int roleId)
        {

            var role = _context.Roles.Include(a => a.Routes).FirstOrDefault(s => s.Id == roleId);
            if (role == null) return BadRequest();

            _context.Roles.Remove(role);
            _context.SaveChanges();
            return Ok(new
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description
            });
        }
    }
}
