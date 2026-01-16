using BackTemplate.Net10.Data;
using BackTemplate.Net10.Entities;
using BackTemplate.Net10.Models.References;
using BackTemplate.Net10.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Xml;

namespace BackTemplate.Net10.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReferencesController : BaseController
    {
        private readonly DataContext _context;
        private readonly AuditService<Reference> _auditService;
        public ReferencesController(DataContext context, AuditService<Reference> auditService)
        {
            _context = context;
            _auditService = auditService;
        }
        [HttpGet]
        public ActionResult GetAll(long? parentId)
        {
            var references = _context.CommonReferences.Select(s => new { s.Id, s.Name, s.Code, s.ReferenceParentId, s.CreatedById, s.CreatedAt }).Where(a => a.ReferenceParentId == parentId);
            return Ok(references);
        }
        [HttpPost("/api/v1/References/Create")]
        public ActionResult Create(CreateReferencesRequest model)
        {
            var entity = new CommonReference
            {
                Name = model.Name,
                Code = model.Code,
                ReferenceParentId = model.ReferenceParentId,
                CreatedAt = DateTime.Now,
                CreatedById = Account.Id
            };
            _context.CommonReferences.Add(entity);
            _context.SaveChanges();
            return Ok(new { entity.Id, entity.Name, entity.Code, entity.ReferenceParentId });
        }

        [HttpPut("/api/v1/References/Update")]
        public ActionResult Update(UpdateReferencesRequest updateReference)
        {
            var reference = _context.CommonReferences.FirstOrDefault(a => a.Id == updateReference.Id);
            if (reference == null) return BadRequest();

            reference.Name = updateReference.Name;
            reference.Code = updateReference.Code;
            reference.ReferenceParentId = updateReference.ReferenceParentId;
            reference.UpdatedAt = DateTime.Now;
            reference.UpdatedById = Account.Id;
            _context.SaveChanges();

            return Ok(new
            {
                Id = reference.Id,
                Name = reference.Name,
                Code = reference.Code,
                ReferenceParentId = reference.ReferenceParentId
            });
        }

        [HttpDelete("/api/v1/References/Delete")]
        public ActionResult DeleteRole(int referenceId)
        {

            var reference = _context.CommonReferences.FirstOrDefault(s => s.Id == referenceId);
            if (reference == null) return BadRequest();

            _context.CommonReferences.Remove(reference);
            _context.SaveChanges();
            return Ok(new
            {
                Id = reference.Id,
                Name = reference.Name,
                Code = reference.Code,
                ReferenceParentId = reference.ReferenceParentId
            });
        }
    }
}
