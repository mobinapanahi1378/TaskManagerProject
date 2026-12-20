using TaskManagerProject.Domain.Common;
using TaskManagerProject.Domain.Entities.ProjectManagment;

namespace TaskManagerProject.Domain.Entities.Security
{
    public class ProjectRole : BaseGuidEntity
    {
        public Guid? ProjectId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public Project? Project { get; set; }

        public ICollection<ProjectMember> ProjectMembers { get; set; } = [];
    }
}
