using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Day02.ViewModels
{
    public class CourseDeptViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course Name is required")]
        [StringLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Degree is required")]
        [Range(50, 100, ErrorMessage = "Degree must be between 50 and 100")]
        public double Degree { get; set; }

        [Required(ErrorMessage = "MinDegree is required")]
        [Range(0, 50, ErrorMessage = "MinDegree must be between 0 and 50")]
        public double MinDegree { get; set; }

        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        // Dropdown list for Departments
        public SelectList ?DeptList { get; set; }

        // اسم القسم (للـ Details أو الـ Index)
        public string? DepartmentName { get; set; }
    }
}
