namespace BackTemplate.Net10.Models.Accounts
{
    public class AccountResponse
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public string Role { get; set; }
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }
        public string Pin { get; set; }
        public bool IsActivate { get; set; }
    }
}
