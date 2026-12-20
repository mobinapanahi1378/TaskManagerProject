using TaskManagerProject.Domain.Common;
using TaskManagerProject.Domain.Entities.Boards;
using TaskManagerProject.Domain.Entities.Cards;
using TaskManagerProject.Domain.Entities.Identity;
using TaskManagerProject.Domain.Entities.Security;

namespace TaskManagerProject.Domain.Entities.ProjectManagment
{
    public class Project : AuditableEntity
    {
        public required string Title { get; set; }
        public required string ProjectKey { get; set; }
        public string? Description { get; set; }
        public Guid OwnerId { get; set; }
        public int LastCardNumber { get; set; } = 0;
        public bool IsArchived { get; set; }

        public User Owner { get; set; } = null!;
        public ICollection<ProjectMember> ProjectMembers { get; set; } = [];
        public ICollection<ProjectRole> ProjectRoles { get; set; } = [];
        public ICollection<Board> Boards { get; set; } = [];
        public ICollection<Label> Labels { get; set; } = [];
    }

    public class ProjectMember
    {
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; }
        public Guid ProjectRoleId { get; set; }
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public Project Project { get; set; } = null!;
        public User User { get; set; } = null!;
        public ProjectRole ProjectRole { get; set; } = null!;
    }

}


