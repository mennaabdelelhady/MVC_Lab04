using System.ComponentModel.DataAnnotations;

namespace MVC_Lab04.Models
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(
            object value,
            ValidationContext validationContext)
        {
            DateTime date = Convert.ToDateTime(value);

            if (date > DateTime.Now)
            {
                return new ValidationResult(
                    "Expiry date cannot be in the future");
            }

            return ValidationResult.Success;
        }
    }
}