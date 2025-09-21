namespace UniversitySystem.Models
{
    public class Comment
    {
        public int CommentId { get; set; }
        public string Content { get; set; } = null!;

        public int AssignmentId { get; set; }
        public Assignment Assignment { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}


