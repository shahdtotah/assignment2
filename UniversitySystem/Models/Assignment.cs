using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace UniversitySystem.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        public string Title { get; set; } = null!;
        public DateTime DueDate { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}

