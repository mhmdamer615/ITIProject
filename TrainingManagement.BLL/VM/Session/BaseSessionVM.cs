using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.Validators;

namespace TrainingManagement.BLL.VM.Session
{
    public class BaseSessionVM
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Course")]
        public Guid CourseId { get; set; }


        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        [CustomValidation(typeof(SessionValidators), nameof(SessionValidators.ValidateStartDate))]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        [CustomValidation(typeof(SessionValidators), nameof(SessionValidators.ValidateEndDate))]
        public DateTime EndDate { get; set; }
    }
}
