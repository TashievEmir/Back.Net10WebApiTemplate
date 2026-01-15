namespace BackTemplate.Net10.Models.References
{
    public class UpdateReferencesRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public long? ReferenceParentId { get; set; }
    }
}
