using BackTemplate.Net10.Helpers;
using BackTemplate.Net10.Interfaces;
using Microsoft.Extensions.Options;

namespace BackTemplate.Net10.Services
{
    public class EmailService : IEmailService
    {
        private readonly AppSettings _appSettings;

        public EmailService(IOptions<AppSettings> appSettings)
        {
            _appSettings = appSettings.Value;
        }

        public void Send(string to, string subject, string html, string from = null)
        {
            throw new NotImplementedException();
        }
    }
}
