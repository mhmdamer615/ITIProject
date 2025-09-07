using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TrainingManagement.BLL.Validators
{
    public class NoNumberAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null)
            {
                var strValue = value.ToString();
                if (Regex.IsMatch(strValue, @"\d"))
                {
                    return new ValidationResult("Name must not contain numbers.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
