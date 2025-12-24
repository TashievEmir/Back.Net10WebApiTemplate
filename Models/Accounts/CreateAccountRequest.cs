using System.ComponentModel.DataAnnotations;

namespace BackTemplate.Net10.Models.Accounts
{
    public class CreateAccountRequest
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }
        public string MiddleName { get; set; }

        [Required]
        public string Pin { get; set; }

        [Required]
        public int RoleId { get; set; }

        public long? Ref1Id { get; set; }
        public long? Ref2Id { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
