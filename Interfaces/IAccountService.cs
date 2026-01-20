using BackTemplate.Net10.Models.Accounts;

namespace BackTemplate.Net10.Interfaces
{
    public interface IAccountService
    {
        Task<AuthenticateResponse> Authenticate(AuthenticateRequest model, string ipAddress);
        Task<IEnumerable<AccountResponse>> GetAll();
        Task<AccountResponse> Get(long id);
        Task<AccountResponse> Create(CreateAccountRequest model);
        Task<AccountResponse> Update(long id, UpdateAccountRequest model);
        Task Delete(int id);
        Task<string> ToggleActivation(long id);
        Task<AccountResponse> GetById(int id);
        Task<string> Migrate();
    }
}
