using BackTemplate.Net10.Models.Accounts;

namespace BackTemplate.Net10.Interfaces
{
    public interface IPasswordService
    {
        void ForgotPassword(ForgotPasswordRequest model, string origin);
        void ResetPassword(ResetPasswordRequest model);
    }
}
