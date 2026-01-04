using Medo;
using System.ComponentModel.DataAnnotations;

namespace BIM.SynaptaEHR.Domain
{

    public abstract class BaseEntity
    {
        [Key]
        public Guid Id { get; set; } = Uuid7.NewGuid();
        public DateTimeOffset CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTimeOffset? UpdatedDate { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool Active { get; set; } = true;
    }
}
