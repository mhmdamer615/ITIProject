using TrainingManagement.BLL.VM.Course;
using TrainingManagement.BLL.VM.Grade;
using TrainingManagement.BLL.VM.Session;

namespace TrainingManagement.BLL.VM.DashBord
{
    public class DashboardVM
    {
        public int TotalCourses { get; set; }
        public int TotalSessions { get; set; }
        public int TotalUsers { get; set; }
        public int TotalInstructors { get; set; }
        public int TotalTrainees { get; set; }
        public int TotalGrades { get; set; }

        public List<CourseDetailsVM> RecentCourses { get; set; } = new();
        public List<SessionDetailsVM> RecentSessions { get; set; } = new();
        public List<GradeDetailsVM> RecentGrades { get; set; } = new();

        public Dictionary<string, int> UserDistribution { get; set; } = new();
        public Dictionary<string, double> AvgGradesPerCourse { get; set; } = new();
    }
}
