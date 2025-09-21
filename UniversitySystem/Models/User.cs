using System.Collections.Generic;
using System.Diagnostics;

namespace UniversitySystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string Role { get; set; } = null!; // Student or Teacher

        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}

