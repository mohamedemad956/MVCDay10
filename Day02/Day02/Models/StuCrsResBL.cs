//using Day02.Data.DbContexts;
//using Microsoft.EntityFrameworkCore;

//namespace Day02.Models
//{
//    public class StuCrsResBL
//    {
//        SchoolManagmentDbContext context=new SchoolManagmentDbContext();
//        public StuCrsRes? GetStudentCourseResult(int studentId, int courseId)
//        {
//            return context.StuCrsRes
//                .Include(s => s.Student)
//                .Include(c => c.Course)
//                .FirstOrDefault(x => x.StudentId == studentId && x.CourseId == courseId);
//        }
//    }
//}
