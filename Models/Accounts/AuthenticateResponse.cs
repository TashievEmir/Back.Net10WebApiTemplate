namespace BackTemplate.Net10.Models.Accounts
{
    public class AuthenticateResponse
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }
        public bool IsActivate { get; set; }
        public string JwtToken { get; set; }
        public string RefreshToken { get; set; }
        //public long? Ref1Id { get; set; }
        //public long? Ref2Id { get; set; }
    }
}
