using System.ComponentModel.DataAnnotations.Schema;

namespace Day02.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Degree { get; set; }
        public double MinDegree { get; set; }
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public List<StuCrsRes> StuCrsRes { get; set; }
        public List<Teacher> Teachers { get; set; }

    }
}
