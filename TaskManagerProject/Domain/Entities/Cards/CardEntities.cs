
using TaskManagerProject.Domain.Common;
using TaskManagerProject.Domain.Entities.Boards;
using TaskManagerProject.Domain.Entities.Identity;
using TaskManagerProject.Domain.Entities.ProjectManagment;

namespace TaskManagerProject.Domain.Entities.Cards
{

    public class Card : AuditableEntity
    {
        public Guid BoardId { get; set; }
        public Guid ListId { get; set; }
        public int SequenceNumber { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public double Position { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsLocked { get; set; }
        public bool RestrictCommentsToMembers { get; set; }
        public int CommentsCount { get; set; }
        public int AttachmentsCount { get; set; }
        public short ChecklistTotalCount { get; set; }
        public short ChecklistCompletedCount { get; set; }
        public bool IsArchived { get; set; }

        public Board Board { get; set; } = null!;
        public BoardList List { get; set; } = null!;
        public ICollection<CardAssignee> CardAssignees { get; set; } = [];
        public ICollection<CardLabel> CardLabels { get; set; } = [];
        public ICollection<Checklist> Checklists { get; set; } = [];
        public ICollection<Comment> Comments { get; set; } = [];
        public ICollection<Attachment> Attachments { get; set; } = [];

    }

    public class CardAssignee
    {
        public Guid CardId { get; set; }
        public Guid UserId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public Guid AssignedBy { get; set; }

        public Card Card { get; set; } = null!;
        public User User { get; set; } = null!;
    }

    public class Label : BaseGuidEntity
    {
        public Guid ProjectId { get; set; }
        public required string Title { get; set; }
        public required string ColorHex { get; set; }

        public Project Project { get; set; } = null!;
        public ICollection<CardLabel> CardLabels { get; set; } = [];

    }

    public class CardLabel
    {
        public Guid CardId { get; set; }
        public Guid LabelId { get; set; }

        public Card Card { get; set; } = null!;
        public Label Label { get; set; } = null!;
    }

    public class Checklist : BaseGuidEntity
    {
        public Guid CardId { get; set; }
        public required string Title { get; set; }
        public double Position { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Card Card { get; set; } = null!;
        public ICollection<ChecklistItem> Items { get; set; } = [];
    }

    public class ChecklistItem : BaseGuidEntity
    {
        public Guid ChecklistId { get; set; }
        public required string Title { get; set; }
        public bool IsChecked { get; set; }
        public double Position { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Checklist Checklist { get; set; } = null!;
        public User? AssignedToUser { get; set; }
    }

    public class Comment : BaseGuidEntity, ISoftDeletable
    {
        public Guid CardId { get; set; }
        public Guid UserId { get; set; }
        public Guid? ParentId { get; set; }
        public required string Body { get; set; }
        public bool IsEdited { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        public Card Card { get; set; } = null!;
        public User User { get; set; } = null!;
        public Comment? Parent { get; set; }
        public ICollection<Comment> Replies { get; set; } = [];
    }

    public class Attachment : BaseGuidEntity
    {
        public Guid CardId { get; set; }
        public Guid UploadedBy { get; set; }
        public required string OriginalFileName { get; set; }
        public required string StoredFileName { get; set; }
        public required string ContentType { get; set; }
        public long FileSizeBytes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Card Card { get; set; } = null!;
        public User Uploader { get; set; } = null!;
    }
}
