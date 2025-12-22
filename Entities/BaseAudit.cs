namespace BackTemplate.Net10.Entities
{
    public class BaseAudit
    {
        public long Id { get; set; }
        public long EntityId { get; set; }
        public string EntityName { get; set; }
        public string JsonData { get; set; }
    }
}
