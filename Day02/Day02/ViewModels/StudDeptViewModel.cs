using Day02.Models;

namespace Day02.ViewModels
{
    public class StudDeptViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int DepartmentId { get; set; }
        public List<Department>  DeptList { get; set; }
    }
}
