using System.ComponentModel.DataAnnotations;

namespace Day02.ViewModels
{
    public class TeacherViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المدرس مطلوب")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "الاسم لازم يكون بين 3 و 50 حرف")]
        [Display(Name = "Teacher Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "المرتب مطلوب")]
        [Range(1000, 50000, ErrorMessage = "المرتب لازم يكون بين 1000 و 50000")]
        [Display(Name = "Salary")]
        public int Salary { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(100, ErrorMessage = "العنوان لا يمكن أن يتعدى 100 حرف")]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "اختيار القسم مطلوب")]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        [Required(ErrorMessage = "اختيار المادة مطلوب")]
        [Display(Name = "Course")]
        public int CourseId { get; set; }
        public string? CourseName { get; set; }
    }
}
