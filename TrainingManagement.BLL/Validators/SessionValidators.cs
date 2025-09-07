using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.VM.Session;

namespace TrainingManagement.BLL.Validators
{
    public static class SessionValidators
    {
        public static ValidationResult ValidateStartDate(DateTime startDate, ValidationContext context)
        {
            if (startDate < DateTime.Today)
                return new ValidationResult("Start date cannot be in the past.");
            return ValidationResult.Success;
        }

        public static ValidationResult ValidateEndDate(DateTime endDate, ValidationContext context)
        {
            var instance = (BaseSessionVM)context.ObjectInstance;
            if (endDate <= instance.StartDate)
                return new ValidationResult("End date must be after start date.");
            return ValidationResult.Success;
        }
    }
}
