namespace BackTemplate.Net10.Models.References
{
    public class CreateReferencesRequest
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public long? ReferenceParentId { get; set; }
        public string PersonalAccount { get; set; }
    }
}
