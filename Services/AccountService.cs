using AutoMapper;
using BackTemplate.Net10.Data;
using BackTemplate.Net10.Entities;
using BackTemplate.Net10.Helpers;
using BackTemplate.Net10.Interfaces;
using BackTemplate.Net10.Models.Accounts;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace BackTemplate.Net10.Services
{
    public class AccountService : IAccountService
    {
        private readonly DataContext _context;
        private readonly IJwtUtils _jwtUtils;
        private readonly IConfiguration _configuration;
        private readonly AuditService<Account> _auditService;
        private readonly IMapper _mapper;

        public AccountService(
            DataContext context,
            IJwtUtils jwtUtils,
            IConfiguration configuration,
            AuditService<Account> auditService,
            IMapper mapper
        )
        {
            _context = context;
            _jwtUtils = jwtUtils;
            _configuration = configuration;
            _auditService = auditService;
            _mapper = mapper;
        }

        public async Task<AuthenticateResponse> Authenticate(AuthenticateRequest model, string ipAddress)
        {
            var account = _context.Accounts.Include(r => r.Roles).SingleOrDefault(x => x.Pin == model.Pin);

            if (account == null || BCrypt.Net.BCrypt.Verify(model.Password, account.PasswordHash) )
                throw new AppException("Email or password is incorrect");

            if (!account.IsActivate)
                throw new AppException("Account is inactive");

            var jwtToken = _jwtUtils.GenerateJwtToken(account);
            var refreshToken = _jwtUtils.GenerateRefreshToken(ipAddress);
            account.RefreshTokens.Add(refreshToken);

            removeOldRefreshTokens(account);

            _context.Update(account);
            _context.SaveChanges();
            var response = new AuthenticateResponse
            {
                Id = account.Id,
                FirstName = account?.FirstName,
                LastName = account?.LastName,
                Created = account.CreatedAt,
                Updated = account?.UpdatedAt,
                IsActivate = account.IsActivate
            };
            response.JwtToken = jwtToken;
            response.RefreshToken = refreshToken.Token;
            response.Role = account.Roles.FirstOrDefault().Name;
            return response;
        }

        private async Task removeOldRefreshTokens(Account account)
        {
            var convertedRefreshTokenTTL = Convert.ToInt32(_configuration["RefreshTokenTTL"]);
            account.RefreshTokens.RemoveAll(x =>
                !x.IsActive &&
                x.Created.AddDays(convertedRefreshTokenTTL) <= DateTime.UtcNow);
        }

        public async Task<AccountResponse> Create(CreateAccountRequest model)
        {
            if (_context.Accounts.Any(x => x.Pin == model.Pin))
                throw new AppException($"Pin '{model.Pin}' is already registered");

            var ref1 = _context.CommonReferences.Include(r => r.ReferenceParent).Where(a => a.Id == model.DivisionId).FirstOrDefault();
            if (ref1 != null && !ref1.ReferenceParent.Code.Equals("1"))
            {
                throw new AppException($"Ref1Id {model.DivisionId} не найден орган управления");
            }

            var ref2 = _context.CommonReferences.Include(r => r.ReferenceParent).Where(a => a.Id == model.DepartmentId).FirstOrDefault();
            if (ref2 != null && !ref2.ReferenceParent.Code.Equals("2"))
            {
                throw new AppException($"Ref2Id {model.DepartmentId} не найдена войсковая часть");
            }

            var role = _context.Roles.FirstOrDefault(a => a.Id == model.RoleId);

            var account = new Account
            {
                Pin = model.Pin,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Patronymic = model.Patronymic,
                IsActivate = true
            };
            account.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
            account.Roles.Add(role);

            //_auditService.AuditCreate(account);

            var result = new AccountResponse
            {
                Id = account.Id,
                FirstName = account.FirstName,
                LastName = account.LastName,
                Created = account.CreatedAt,
                Patronymic = account.Patronymic,
                Pin = account.Pin,
                Role = role.Name,
                IsActivate = account.IsActivate
            };
            return result;
        }

        public async Task Delete(int id)
        {
            var account = await GetAccount(id);
            _context.Accounts.Remove(account);
            _context.SaveChanges();
        }

        public async Task<AccountResponse> Get(long id)
        {
            var account = await GetAccount(id);

            var result = new AccountResponse
            {
                Id = account.Id,
                FirstName = account.FirstName,
                LastName = account.LastName,
                Created = account.CreatedAt,
                Updated = account.UpdatedAt,
                Patronymic = account.Patronymic,
                Pin = account.Pin,
                Role = account.Roles.First().Name,
                IsActivate = account.IsActivate
            };

            return result;
        }

        public async Task<IEnumerable<AccountResponse>> GetAll()
        {
            var accounts = _context.Accounts.Select(s => new AccountResponse
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Patronymic = s.Patronymic,
                Pin = s.Pin,
                Created = s.CreatedAt,
                Role = s.Roles.First().Name,
                IsActivate = s.IsActivate,
            });
            return accounts;
        }

        public async Task<string> ToggleActivation(long id)
        {
            var account = _context.Accounts.FirstOrDefault(a => a.Id == id);
            if (account == null)
                throw new AppException($"Account with id {id} not found!");

            account.IsActivate = !account.IsActivate;
            _context.Accounts.Update(account);
            _context.SaveChanges();
            return account.IsActivate ? "Account has been successfully activated!" : "Account has been successfully deactivated!";
        }

        public async Task<AccountResponse> Update(long id, UpdateAccountRequest model)
        {
            var account = _auditService.GetByID(id);

            // validate
            if (account.Pin != model.Pin && _context.Accounts.Any(x => x.Pin == model.Pin))
                throw new AppException($"Pin '{model.Pin}' is already registered");

            // hash password if it was entered
            if (!string.IsNullOrEmpty(model.Password))
                account.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

            // copy model to account and save
            account.Pin = model.Pin;
            account.LastName = model.LastName;
            account.FirstName = model.FirstName;
            account.Patronymic = model.Patronymic;
            account.UpdatedAt = DateTime.Now;
            //_auditService.AuditUpdate(account);
            //_context.Accounts.Update(account);
            //_context.SaveChanges();

            var result = new AccountResponse
            {
                Id = account.Id,
                FirstName = account.FirstName,
                LastName = account.LastName,
                Created = account.CreatedAt,
                Updated = account.UpdatedAt,
                Patronymic = account.Patronymic,
                Pin = account.Pin,
                IsActivate = account.IsActivate
            };

            return result;
        }

        private async Task<Account> GetAccount(long id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account == null) throw new KeyNotFoundException("Account not found");
            return account;
        }

        public async Task<AccountResponse> GetById(int id)
        {
            var account = GetAccount(id);
            return _mapper.Map<AccountResponse>(account);
        }

        public async Task<string> Migrate()
        {
            try
            {
                _context.InitialValues();
                return "Success";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}
