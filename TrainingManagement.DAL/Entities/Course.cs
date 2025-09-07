using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.DAL.Enums;

namespace TrainingManagement.DAL.Entities
{
    public class Course
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public CourseCategory Category { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        public Guid? InstructorId { get; set; }
        public User? Instructor { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
