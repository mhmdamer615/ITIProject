using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.VM.Course;
using TrainingManagement.DAL.Enums;

namespace TrainingManagement.BLL.VM.User
{
    public class UserVM
    {
        public Guid Id { get; set; }

        [Required, StringLength(50, MinimumLength = 3)]
        public string FirstName { get; set; }

        [Required, StringLength(50, MinimumLength = 3)]
        public string LastName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public UserRole Role { get; set; } 
        public List<BaseCourseVM> Courses { get; set; } = new();
        public string FullName => $"{FirstName} {LastName}";
    }
}
