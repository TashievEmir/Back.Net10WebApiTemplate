using BackTemplate.Net10.Models.Accounts;

namespace BackTemplate.Net10.Interfaces
{
    public interface IAccountService
    {
        AuthenticateResponse Authenticate(AuthenticateRequest model, string ipAddress);
        IEnumerable<AccountResponse> GetAll();
        AccountResponse Get(long id);
        AccountResponse Create(CreateAccountRequest model);
        AccountResponse Update(long id, UpdateAccountRequest model);
        void Delete(int id);
        string ToggleActivation(long id);
    }
}
