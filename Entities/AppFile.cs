namespace BackTemplate.Net10.Entities
{
    public class AppFile : BaseEntity
    {
        public string BaseUrl { get; set; }
        public string CompressType { get; set; }
        public string FileName { get; set; }
        public bool IsDeleted { get; set; }
    }
}
