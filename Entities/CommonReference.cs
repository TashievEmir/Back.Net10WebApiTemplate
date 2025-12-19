namespace BackTemplate.Net10.Entities
{
    public class CommonReference : BaseEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public long? ReferenceParentId { get; set; }
        public CommonReference ReferenceParent { get; set; }
    }
}
