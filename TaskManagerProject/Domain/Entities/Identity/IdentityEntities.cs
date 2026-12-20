using TaskManagerProject.Domain.Common;
using TaskManagerProject.Domain.Entities.ProjectManagment;

namespace TaskManagerProject.Domain.Entities.Identity
{
    public class User : BaseGuidEntity
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public string? AvatarUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<UserRefreshToken> RefreshTokens { get; set; } = [];
        public ICollection<ProjectMember> ProjectMembers { get; set; } = [];
        public ICollection<Project> OwnedProjects { get; set; } = [];
    }

    public class UserRefreshToken : BaseEntity<long>
    {
        public Guid UserId { get; set; }
        public required string TokenHash { get; set; }
        public string? DeviceInfo { get; set; }
        public string? IpAddress { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? RevokedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
    }
}
