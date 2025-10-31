using Day02.Validations;
using System.ComponentModel.DataAnnotations;

namespace Day02.ViewModels
{
    public class DepartmentDetailsViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Department Name")]
        [Required(ErrorMessage = "Required")]
        [MinLength(1, ErrorMessage = "More Than 3")]
        [MaxLength(30, ErrorMessage = "Less Than 30")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only Contain Character, Space")]
        [UniqueName]
        public string Name { get; set; }

        [Display(Name = "Mgr Name")]
        [Required(ErrorMessage = "Required")]
        [MinLength(1, ErrorMessage = "More Than 3")]
        [MaxLength(30, ErrorMessage = "Less Than 30")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only Contain Character, Space")]
        
        
        public string MgrName { get; set; }
    }
}
