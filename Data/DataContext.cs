using BackTemplate.Net10.Entities;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace BackTemplate.Net10.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<ApiRoute> Routes { get; set; }
        public DbSet<BaseAudit> BaseAudits { get; set; }
        public DbSet<CommonReference> CommonReferences { get; set; }
        public DbSet<RequestLog> RequestLogs { get; set; }
        public DbSet<AppFile> Files { get; set; }

        private readonly IConfiguration Configuration;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>().HasIndex(u => u.Pin).IsUnique();
            modelBuilder.Entity<Role>().HasIndex(u => u.Name).IsUnique();
            modelBuilder.Entity<ApiRoute>().HasIndex(u => u.Path).IsUnique();
            modelBuilder.Entity<CommonReference>().HasIndex(p => new { p.ReferenceParentId, p.Code }).IsUnique();
            modelBuilder.Entity<AppFile>().HasIndex(u => u.FileName).IsUnique();
        }

        public void InitialValues()
        {
            var hasAccount = Accounts.Any();
            if (!hasAccount)
            {
                var account = new Account
                {
                    Pin = "123",
                    PasswordHash = "",//BCrypt.HashPassword("123456"),
                    CreatedAt = DateTime.Now,
                    IsActivate = true
                };
                var role = new Role
                {
                    Name = "admin",
                    Description = "администратор"
                };
                account.Roles.Add(role);
                Accounts.Add(account);
                SaveChanges();
            }
            var hasRef = CommonReferences.Any();
            if (!hasRef)
            {
                var ref1 = new CommonReference
                {
                    Name = "Модули",
                    Code = "1",
                    CreatedAt = DateTime.Now
                };
                var ref1child1 = new CommonReference
                {
                    Name = "Сотрудники",
                    Code = "1",
                    CreatedAt = DateTime.Now,
                    ReferenceParent = ref1
                };
                CommonReferences.AddRange(new[] { ref1, ref1child1 });
                SaveChanges();
            }
        }
    }
}
