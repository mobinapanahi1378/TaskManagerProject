using TaskManagerProject.Domain.Common;
using TaskManagerProject.Domain.Entities.Cards;
using TaskManagerProject.Domain.Entities.ProjectManagment;
using TaskManagerProject.Domain.Enums;


namespace TaskManagerProject.Domain.Entities.Boards
{
    public class Board : AuditableEntity
    {
        public Guid ProjectId { get; set; }
        public required string Title { get; set; }
        public BoardVisibility Visibility { get; set; } = BoardVisibility.ProjectMembers;
        public string? Background { get; set; }
        public double Position { get; set; }
        public bool IsArchived { get; set; }

        public Project Project { get; set; } = null!;
        public ICollection<BoardList> Lists { get; set; } = [];
        public ICollection<Card> Cards { get; set; } = [];
    }

    public class BoardList : AuditableEntity
    {
        public Guid BoardId { get; set; }
        public required string Title { get; set; }
        public double Position { get; set; }
        public short? MaxCardsLimit { get; set; }
        public bool IsDoneColumn { get; set; }
        public bool IsArchived { get; set; }

        public Board Board { get; set; } = null!;
        public ICollection<Card> Cards { get; set; } = [];
    }
}

