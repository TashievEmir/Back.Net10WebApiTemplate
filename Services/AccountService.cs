using BackTemplate.Net10.Data;
using BackTemplate.Net10.Interfaces;
using BackTemplate.Net10.Models.Accounts;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace BackTemplate.Net10.Services
{
    public class AccountService : IAccountService
    {
        private readonly DataContext _context;
        private readonly IJwtUtils _jwtUtils;

        public AccountService(
            DataContext context,
            IJwtUtils jwtUtils
        )
        {
            _context = context;
            _jwtUtils = jwtUtils;
        }

        public AuthenticateResponse Authenticate(AuthenticateRequest model, string ipAddress)
        {
            var account = _context.Accounts.Include(r => r.Roles).SingleOrDefault(x => x.Pin == model.Pin);

            // validate
            if (account == null || !BCrypt.Verify(model.Password, account.PasswordHash))
                throw new AppException("Email or password is incorrect");

            if (!account.IsActivate)
                throw new AppException("Account is inactive");
            // authentication successful so generate jwt and refresh tokens
            var jwtToken = _jwtUtils.GenerateJwtToken(account);
            var refreshToken = _jwtUtils.GenerateRefreshToken(ipAddress);
            account.RefreshTokens.Add(refreshToken);

            // remove old refresh tokens from account
            removeOldRefreshTokens(account);

            // save changes to db
            _context.Update(account);
            _context.SaveChanges();
            var response = _mapper.Map<AuthenticateResponse>(account);
            response.JwtToken = jwtToken;
            response.RefreshToken = refreshToken.Token;
            response.Role = account.Roles.FirstOrDefault().Name;
            return response;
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
            throw new NotImplementedException();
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
