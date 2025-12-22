namespace BackTemplate.Net10.Entities
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Account> Accounts { get; set; } = new();
        public List<ApiRoute> Routes { get; set; } = new();
    }
}
