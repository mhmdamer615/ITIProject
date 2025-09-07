using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainingManagement.BLL.VM.Grade
{
    public class GradeVM
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Session is required")]
        public Guid SessionId { get; set; }

        [Required(ErrorMessage = "Trainee is required")]
        public Guid TraineeId { get; set; }

        [Required(ErrorMessage = "Value is required")]
        [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100")]
        public int Value { get; set; }

        public string? CourseName { get; set; }
        public string? TraineeName { get; set; }
        public string? SessionName { get; set; }
    }
}
