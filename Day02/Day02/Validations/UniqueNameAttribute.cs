using Day02.Data.DbContexts;
using Day02.Models;
using System.ComponentModel.DataAnnotations;
namespace Day02.Validations
{
    public class UniqueNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;
            string NewName = value.ToString();
            SchoolManagmentDbContext context = (SchoolManagmentDbContext)validationContext.GetService(typeof(SchoolManagmentDbContext));
            Department Dept = context.Departments.FirstOrDefault(D => D.Name == NewName);
            if (Dept != null)
                return new ValidationResult("Repeated");
            return ValidationResult.Success;

        }
    }
}
