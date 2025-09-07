using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.DAL.Enums;

namespace TrainingManagement.DAL.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        [Required, MaxLength(50)]
        public string FirstName { get; set; }

        [Required, MaxLength(50)]
        public string LastName { get; set; }
        public string Email { get; set; } = null!;
        public UserRole Role { get; set; }

        public ICollection<Course> CoursesTaught { get; set; } = new List<Course>();

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }

}