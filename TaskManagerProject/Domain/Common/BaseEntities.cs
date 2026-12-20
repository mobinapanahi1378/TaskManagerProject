
namespace TaskManagerProject.Domain.Common
{

    public interface ISoftDeletable
    {
        bool IsDeleted { get; set; }
        DateTime? DeletedAt { get; set; }
    }

    public interface IAuditable
    {
        DateTime CreatedAt { get; set; }
        Guid CreatedBy { get; set; }
        DateTime? ModifiedAt { get; set; }
        Guid? ModifiedBy { get; set; }
    }

    public abstract class BaseEntity<TKey>
    {
        public TKey Id { get; protected set; } = default!;
    }

    public abstract class BaseGuidEntity : BaseEntity<Guid>
    {
        protected BaseGuidEntity()
        {
            Id = Guid.CreateVersion7();
        }

    }

    public abstract class AuditableEntity : BaseGuidEntity, IAuditable, ISoftDeletable
    {
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public Guid? ModifiedBy { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }

}


