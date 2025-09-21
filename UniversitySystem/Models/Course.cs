
using System.Collections.Generic;

namespace UniversitySystem.Models
{
    public class Course
    {
        public int CourseId { get; set; }
     
        public string Title { get; set; } = null!;
        public int TeacherId { get; set; }
        public User Teacher { get; set; } = null!;

        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        public Syllabus Syllabus { get; set; } = null!;
    }
}
