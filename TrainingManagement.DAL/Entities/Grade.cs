using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainingManagement.DAL.Entities
{
    public class Grade
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Grade value is required")]
        [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100")]
        public int Value { get; set; }

        [Required(ErrorMessage = "Session is required")]
        public Guid SessionId { get; set; }

        [Required(ErrorMessage = "Trainee is required")]
        public Guid TraineeId { get; set; }

        public Session Session { get; set; } = null!;
        public User Trainee { get; set; } = null!;
    }
}
