using CourseService.Models;

namespace CourseService.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Instructor { get; set; } = string.Empty;
        public int Credits { get; set; }
    }
}

public static class CourseStore
{
    public static List<Course> Courses { get; set; } = new List<Course>
    {
        new() { Id = 1, Title = "Microservices Architecture", Instructor = "Dr. Allen", Credits = 4 },
        new() { Id = 2, Title = "Cloud Computing", Instructor = "Prof. Smith", Credits = 3 },
        new() { Id = 3, Title = "Data Structures", Instructor = "Dr. Lee", Credits = 4 }
    };
}