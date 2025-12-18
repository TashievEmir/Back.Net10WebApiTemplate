using System.Data;

namespace BackTemplate.Net10.Entities
{
    public class Account
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public string Pin { get; set; }
        public string PasswordHash { get; set; }
        public string VerificationToken { get; set; }
        public DateTime? Verified { get; set; }
        public bool IsVerified => Verified.HasValue || PasswordReset.HasValue;
        public string ResetToken { get; set; }
        public DateTime? ResetTokenExpires { get; set; }
        public DateTime? PasswordReset { get; set; }
        //public List<RefreshToken> RefreshTokens { get; set; }
        //public List<Role> Roles { get; set; } = new();
        //public long? Ref1Id { get; set; }
        //public CommonReference? Ref1 { get; set; }
        //public long? Ref2Id { get; set; }
        //public CommonReference? Ref2 { get; set; }
        public bool IsActivate { get; set; }
        //public bool OwnsToken(string token)
        //{
        //    return this.RefreshTokens?.Find(x => x.Token == token) != null;
        //}
    }
}
