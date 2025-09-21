namespace UniversitySystem.Models
{
    public class Grade
    {
        public int GradeId { get; set; }
        public decimal Score { get; set; } 
        public DateTime GradedDate { get; set; } = DateTime.Now;
        public string Feedback { get; set; } = string.Empty;

        public int AssignmentId { get; set; }
        public virtual Assignment Assignment { get; set; } = null!;

        public int StudentId { get; set; } 
        public virtual User Student { get; set; } = null!;  
    }
}



