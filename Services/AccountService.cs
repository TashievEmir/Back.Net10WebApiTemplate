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

        public AccountService(
            DataContext context,
            IJwtUtils jwtUtils,
            IConfiguration configuration
        )
        {
            _context = context;
            _jwtUtils = jwtUtils;
            _configuration = configuration;
        }

        public AuthenticateResponse Authenticate(AuthenticateRequest model, string ipAddress)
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

        private void removeOldRefreshTokens(Account account)
        {
            var convertedRefreshTokenTTL = Convert.ToInt32(_configuration["RefreshTokenTTL"]);
            account.RefreshTokens.RemoveAll(x =>
                !x.IsActive &&
                x.Created.AddDays(convertedRefreshTokenTTL) <= DateTime.UtcNow);
        }

        public AccountResponse Create(CreateAccountRequest model)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public AccountResponse Get(long id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<AccountResponse> GetAll()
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

        public string ToggleActivation(long id)
        {
            var account = _context.Accounts.FirstOrDefault(a => a.Id == id);
            if (account == null)
                throw new AppException($"Account with id {id} not found!");

            account.IsActivate = !account.IsActivate;
            _context.Accounts.Update(account);
            _context.SaveChanges();
            return account.IsActivate ? "Account has been successfully activated!" : "Account has been successfully deactivated!";
        }

        public AccountResponse Update(long id, UpdateAccountRequest model)
        {
            throw new NotImplementedException();
        }
    }
}
