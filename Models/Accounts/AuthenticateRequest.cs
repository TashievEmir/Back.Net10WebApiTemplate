using System.ComponentModel.DataAnnotations;

namespace BackTemplate.Net10.Models.Accounts
{
    public class AuthenticateRequest
    {
        [Required]
        public string Pin { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
