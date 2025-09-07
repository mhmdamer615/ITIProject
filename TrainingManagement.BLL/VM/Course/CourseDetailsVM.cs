using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainingManagement.BLL.VM.Course
{
    public class CourseDetailsVM : BaseCourseVM
    {
        public Guid Id { get; set; }
        public string InstructorFullName { get; set; }

    }
}
