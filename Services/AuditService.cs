using BackTemplate.Net10.Data;
using BackTemplate.Net10.Entities;
using BackTemplate.Net10.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Wangkanai.Detection.Services;

namespace BackTemplate.Net10.Services
{
    public class AuditService<TEntity> where TEntity : class
    {
        private readonly DataContext _context;
        DbSet<TEntity> dbSet;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDetectionService _detectionService;

        public AuditService(
            DataContext context, 
            IHttpContextAccessor httpContextAccessor, 
            IDetectionService detectionService)
        {
            _context = context;
            dbSet = context.Set<TEntity>();
            _httpContextAccessor = httpContextAccessor;
            _detectionService = detectionService;
        }
        public TEntity GetByID(object id)
        {
            TEntity entityPrev = dbSet.Find(id);
            if (entityPrev == null) throw new KeyNotFoundException("Not found");

            var jsonPrev = JsonSerializeCustom(entityPrev);
            _httpContextAccessor.HttpContext.Items["EntityPrev"] = jsonPrev;
            return entityPrev;
        }
        public void AuditUpdate(BaseEntity entity)
        {
            string jsonPrev = (string)_httpContextAccessor.HttpContext.Items["EntityPrev"];
            var account = (Account)_httpContextAccessor.HttpContext.Items["Account"];
            entity.UpdatedAt = DateTime.Now;
            entity.UpdatedById = account.Id;
            _context.Update(entity);
            long Id = entity.Id;
            var entityName = entity.GetType().Name;

            BaseAudit baseAudit = new BaseAudit
            {
                EntityId = Id,
                EntityName = entityName,
                JsonData = jsonPrev
            };
            _context.BaseAudits.Add(baseAudit);
            _context.SaveChanges();
        }
        public void AuditCreate(BaseEntity entity)
        {
            var account = (Account)_httpContextAccessor.HttpContext.Items["Account"];
            entity.CreatedAt = DateTime.Now;
            entity.CreatedById = account.Id;
            _context.Add(entity);
            _context.SaveChanges();
        }
        public void AuditDelete(BaseEntity entity)
        {
            string jsonPrev = (string)_httpContextAccessor.HttpContext.Items["EntityPrev"];
            _context.Remove(entity);
            long Id = entity.Id;
            var entityName = entity.GetType().Name;
            BaseAudit baseAudit = new BaseAudit
            {
                EntityId = Id,
                EntityName = entityName,
                JsonData = jsonPrev
            };
            _context.BaseAudits.Add(baseAudit);
            _context.SaveChanges();
        }
        public void RequestLog(string jsonreq, string jsonres)
        {
            var account = (Account)_httpContextAccessor.HttpContext.Items["Account"];
            var reqLog = new RequestLog
            {
                CreatedAt = DateTime.Now,
                CreatedBy = account,
                Request = jsonreq,
                Response = jsonres,
                Ip = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString(),
                DeviceDescription = _detectionService.UserAgent.ToString(),
            };
            _context.RequestLogs.Add(reqLog);
            _context.SaveChanges();
        }
        
        public string JsonSerializeCustom(object req)
        {
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
            };
            string jsonvalue = JsonSerializer.Serialize(req, options);
            return jsonvalue;
        }
    }
}
