namespace BackTemplate.Net10.Entities
{
    public class ApiRoute
    {
        public int Id { get; set; }
        public string Path { get; set; }
        public long? Ref1Id { get; set; }
        public CommonReference? Ref1 { get; set; }
        public List<Role> Roles { get; set; } = new();
    }
}
