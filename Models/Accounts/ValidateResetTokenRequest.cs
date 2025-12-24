using System.ComponentModel.DataAnnotations;

namespace BackTemplate.Net10.Models.Accounts
{
    public class ValidateResetTokenRequest
    {
        [Required]
        public string Token { get; set; }
    }
}
