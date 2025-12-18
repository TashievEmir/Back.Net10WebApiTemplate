using System.ComponentModel.DataAnnotations.Schema;

namespace BackTemplate.Net10.Entities
{
    public class BaseEntity
    {
        public long Id { get; set; }
        public long? CreatedById { get; set; }
        public DateTime CreatedAt { get; set; }
        public long? UpdatedById { get; set; }
        public DateTime? UpdatedAt { get; set; }


        [ForeignKey("CreatedById")]
        public Account? CreatedBy { get; set; }

        [ForeignKey("UpdatedById")]
        public Account? UpdatedBy { get; set; }
    }
}
