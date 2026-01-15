namespace BackTemplate.Net10.Models.Routes
{
    public class UpdateRoutesRequest
    {
        public int Id { get; set; }
        public string Path { get; set; }
        public long? Ref1Id { get; set; }
    }
}
