using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.Validators;
using TrainingManagement.DAL.Enums;

namespace TrainingManagement.BLL.VM.Course
{
    public class BaseCourseVM
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be 3–50 characters")]
        [Remote(action: "IsCourseNameUnique", controller: "Course", AdditionalFields = "Id")]
        [NoNumber] 
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public CourseCategory Category { get; set; } 

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Instructor is required")]
        public Guid InstructorId { get; set; }
    }
}
