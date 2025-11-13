namespace StudentService.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
    }

    public static class EnrollmentStore
    {
        private static int _nextId = 1;
        public static List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public static int GetNextId()
        {
            return _nextId++;
        }
    }
}
