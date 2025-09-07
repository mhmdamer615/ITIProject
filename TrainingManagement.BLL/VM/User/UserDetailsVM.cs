using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.VM.Course;
using TrainingManagement.DAL.Entities;

namespace TrainingManagement.BLL.VM.User
{

    public class UserDetailsVM : UserVM
    {
        public List<TrainingManagement.DAL.Entities.Course>? CoursesTaught { get; set; }
        public List<TrainingManagement.DAL.Entities.Grade>? Grades { get; set; }
    }
}
