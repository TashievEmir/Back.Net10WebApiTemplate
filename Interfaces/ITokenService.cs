using BackTemplate.Net10.Entities;
using BackTemplate.Net10.Models.Accounts;

namespace BackTemplate.Net10.Interfaces
{
    public interface ITokenService
    {
        void RevokeToken(string token, string ipAddress);
        AuthenticateResponse RefreshToken(string token, string ipAddress);
        void ValidateResetToken(ValidateResetTokenRequest model);
        Account GetAccountByResetToken(string token);
    }
}
