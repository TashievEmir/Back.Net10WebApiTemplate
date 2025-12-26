using BackTemplate.Net10.Data;
using BackTemplate.Net10.Interfaces;
using BackTemplate.Net10.Models.Accounts;

namespace BackTemplate.Net10.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly DataContext _context;
        private readonly IAccountService _accountService;
        public PasswordService(
            DataContext context
            )
        {
            _context = context;
        }
        public void ForgotPassword(ForgotPasswordRequest model, string origin)
        {
            var account = _context.Accounts.SingleOrDefault(x => x.Pin == model.Email);

            if (account == null) return;

            // create reset token that expires after 1 day
            account.ResetToken = generateResetToken();
            account.ResetTokenExpires = DateTime.UtcNow.AddDays(1);

            _context.Accounts.Update(account);
            _context.SaveChanges();

            // send email
            sendPasswordResetEmail(account, origin);
        }

        public void ResetPassword(ResetPasswordRequest model)
        {
            var account = getAccountByResetToken(model.Token);

            account.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
            account.PasswordReset = DateTime.UtcNow;
            account.ResetToken = null;
            account.ResetTokenExpires = null;

            _context.Accounts.Update(account);
            _context.SaveChanges();
        }
    }
}
