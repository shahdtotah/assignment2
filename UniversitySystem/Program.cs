using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Data;
using UniversitySystem.Models;

namespace UniversitySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            using var context = new UniversityDbContext();
            context.Database.EnsureCreated();
            var random = new Random();

          //users
            if (!context.Users.Any())
            {
                var students = new List<User>();
                for (int i = 1; i <= 10; i++)
                {
                    students.Add(new User
                    {
                        UserName = $"student{i:00}",
                        FirstName = $"Student{i}",
                        LastName = $"Last{i}",
                        EmailAddress = $"student{i}@test.com",
                        Role = "Student"
                    });
                }

                var teachers = new List<User>
                {
                    new User { UserName="sami", FirstName="Sami", LastName="Öztürk", EmailAddress="sami@test.com", Role="Teacher" },
                    new User { UserName="feryal", FirstName="Feryal", LastName="Demir", EmailAddress="feryal@test.com", Role="Teacher" }
                };

                context.Users.AddRange(students);
                context.Users.AddRange(teachers);
                context.SaveChanges();
                Console.WriteLine("Öğrenciler ve öğretmenler eklendi.");
            }

            //  Courses 
            if (!context.Courses.Any())
            {
                var sami = context.Users.First(u => u.UserName == "sami");
                var feryal = context.Users.First(u => u.UserName == "feryal");

                var courses = new List<Course>
                {
                    new Course { Title="SQL", TeacherId=sami.UserId },
                    new Course { Title="C#", TeacherId=sami.UserId },
                    new Course { Title="Entity Framework", TeacherId=sami.UserId },
                    new Course { Title="Web API", TeacherId=feryal.UserId },
                    new Course { Title="React", TeacherId=feryal.UserId }
                };

                context.Courses.AddRange(courses);
                context.SaveChanges();
                Console.WriteLine("Kurslar eklendi ve öğretmenlere bağlandı.");

                // Assignments 
                foreach (var course in courses)
                {
                    var assignments = new List<Assignment>();
                    for (int i = 1; i <= 5; i++)
                    {
                        assignments.Add(new Assignment
                        {
                            Title = $"{course.Title} Ödevi {i}",
                            CourseId = course.CourseId,
                            DueDate = DateTime.Now.AddDays(random.Next(-10, 10))
                        });
                    }
                    context.Assignments.AddRange(assignments);
                }
                context.SaveChanges();
                Console.WriteLine("Ödevler eklendi.");
            }

            //  Comments 
            if (!context.Comments.Any())
            {
                var students = context.Users.Where(u => u.Role == "Student").ToList();
                var assignments = context.Assignments.ToList();
                var comments = new List<Comment>();

                for (int i = 0; i < 10; i++)
                {
                    var student = students[random.Next(students.Count)];
                    var assignment = assignments[random.Next(assignments.Count)];
                    comments.Add(new Comment
                    {
                        Content = $"Yorum {i + 1} - {student.UserName}",
                        AssignmentId = assignment.AssignmentId,
                        UserId = student.UserId
                    });
                }
                context.Comments.AddRange(comments);
                context.SaveChanges();
                Console.WriteLine("Yorumlar eklendi.");
            }

            //  Grades 
            if (!context.Grades.Any())
            {
                var students = context.Users.Where(u => u.Role == "Student").ToList();
                var assignments = context.Assignments.ToList();
                var grades = new List<Grade>();

                foreach (var assignment in assignments)
                {
                    foreach (var student in students)
                    {
                        grades.Add(new Grade
                        {
                            AssignmentId = assignment.AssignmentId,
                            StudentId = student.UserId,
                            Score = random.Next(50, 101)
                        });
                    }
                }
                context.Grades.AddRange(grades);
                context.SaveChanges();
                Console.WriteLine("Notlar eklendi.");
            }

            // Syllabi 
            if (!context.Syllabi.Any())
            {
                foreach (var course in context.Courses.ToList())
                {
                    context.Syllabi.Add(new Syllabus
                    {
                        CourseId = course.CourseId,
                        Description = $"{course.Title} ders içerik metni..."
                    });
                }
                context.SaveChanges();
                Console.WriteLine("Ders içerikleri eklendi.");
            }

            
            string GetLetterGrade(decimal score)
            {
                if (score >= 90) return "A";
                if (score >= 80) return "B";
                if (score >= 70) return "C";
                if (score >= 60) return "D";
                return "F";
            }

            double CalculateGPA(int studentId)
            {
                var studentGrades = context.Grades
                                           .Where(g => g.StudentId == studentId)
                                           .Select(g => g.Score)
                                           .ToList();
                if (!studentGrades.Any()) return 0;

                double totalPoints = studentGrades.Sum(s =>
                {
                    if (s >= 90) return 4;
                    if (s >= 80) return 3;
                    if (s >= 70) return 2;
                    if (s >= 60) return 1;
                    return 0;
                });

                return totalPoints / studentGrades.Count;
            }

            // sorgular

            // 1. Tüm kurslar
            Console.WriteLine("\n--- 1. Tüm Kurslar ---");
            foreach (var c in context.Courses.Include(c => c.Teacher))
            {
                Console.WriteLine($"{c.Title}, Öğretmen: {c.Teacher.FirstName} {c.Teacher.LastName}");
            }

            // 2. Belirli kursun ödevleri
            string courseName = "SQL";
            var selectedCourse = context.Courses.FirstOrDefault(c => c.Title == courseName);
            if (selectedCourse != null)
            {
                Console.WriteLine($"\n--- 2. '{courseName}' Kursunun Ödevleri ---");
                foreach (var a in context.Assignments.Where(a => a.CourseId == selectedCourse.CourseId))
                {
                    Console.WriteLine($"{a.Title}, Son Tarih: {a.DueDate.ToShortDateString()}");
                }
            }

            // 3. Tüm öğrenciler
            Console.WriteLine("\n--- 3. Tüm Öğrenciler ---");
            foreach (var s in context.Users.Where(u => u.Role == "Student"))
            {
                Console.WriteLine($"{s.UserName}: {s.FirstName} {s.LastName}");
            }

            // 4. Bir ödevin tüm yorumları
            var firstAssignment = context.Assignments.Include(a => a.Comments).ThenInclude(c => c.User).FirstOrDefault();
            if (firstAssignment != null)
            {
                Console.WriteLine($"\n--- 4. '{firstAssignment.Title}' Ödevine Ait Yorumlar ---");
                foreach (var c in firstAssignment.Comments)
                {
                    Console.WriteLine($"{c.User.UserName}: {c.Content}");
                }
            }

            // 5. Bir öğrencinin tüm notları ve GPA
            var student1 = context.Users.FirstOrDefault(u => u.Role == "Student");
            if (student1 != null)
            {
                Console.WriteLine($"\n--- 5. {student1.UserName} ({student1.FirstName} {student1.LastName}) Tüm Notları ---");
                foreach (var g in context.Grades.Include(g => g.Assignment).Where(g => g.StudentId == student1.UserId))
                {
                    Console.WriteLine($"{g.Assignment.Title}: {g.Score:F2} → Harf Notu: {GetLetterGrade(g.Score)}");
                }
                Console.WriteLine($"GPA: {CalculateGPA(student1.UserId):F2}");
            }

            // 6. Her ödev, kurs ve öğretmen
            Console.WriteLine("\n--- 6. Ödevler, Kurs ve Öğretmen ---");
            var assignmentsWithCourses = context.Assignments
                                                .Include(a => a.Course)
                                                .ThenInclude(c => c.Teacher)
                                                .ToList();
            foreach (var a in assignmentsWithCourses)
            {
                Console.WriteLine($"{a.Title}, Kurs: {a.Course.Title}, Öğretmen: {a.Course.Teacher.FirstName} {a.Course.Teacher.LastName}");
            }

            // 7. Kurs bazında ortalama notlar
            Console.WriteLine("\n--- 7. Kurs Bazında Ortalama Notlar ---");
            foreach (var course in context.Courses.ToList())
            {
                var courseGrades = context.Grades.Include(g => g.Assignment)
                                                 .Where(g => g.Assignment.CourseId == course.CourseId)
                                                 .Select(g => g.Score)
                                                 .ToList();
                if (courseGrades.Any())
                    Console.WriteLine($"{course.Title}: {courseGrades.Average():F2}");
            }

           

            // Update: Bir öğrencinin rolünü "Teacher" yap
            var studentToPromote = context.Users.FirstOrDefault(u => u.Role == "Student");
            if (studentToPromote != null)
            {
                studentToPromote.Role = "Teacher";
                context.SaveChanges();
                Console.WriteLine($"\n--- 8. Update İşlemi ---");
                Console.WriteLine($"{studentToPromote.UserName} artık {studentToPromote.Role} rolünde.");
            }

            // Delete: Belirli bir yorumu sil (örnek CommentId = 5)
            var commentToDelete = context.Comments.FirstOrDefault(c => c.CommentId == 5);
            Console.WriteLine("\n--- 9. Delete İşlemi ---");
            if (commentToDelete != null)
            {
                context.Comments.Remove(commentToDelete);
                context.SaveChanges();
                Console.WriteLine($"CommentId = {commentToDelete.CommentId} silindi.");
            }
            else
            {
                Console.WriteLine("CommentId = 5 bulunamadı, silinecek yorum yok.");
            }
        }
    }
}
