using BackTemplate.Net10.Entities;

namespace BackTemplate.Net10.Interfaces
{
    public interface IJwtUtils
    {
        public string GenerateJwtToken(Account account);
        public long? ValidateJwtToken(string token);
        public RefreshToken GenerateRefreshToken(string ipAddress);
    }
}
