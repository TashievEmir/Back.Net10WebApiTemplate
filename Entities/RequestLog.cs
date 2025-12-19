using System.ComponentModel.DataAnnotations.Schema;

namespace BackTemplate.Net10.Entities
{
    public class RequestLog
    {
        public long Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
        public string Ip { get; set; }
        public string DeviceDescription { get; set; }

        public long? CreatedById { get; set; }
        public Account? CreatedBy { get; set; }
    }
}
