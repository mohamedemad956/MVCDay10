using Day02.Data.DbContexts;
using Day02.Models;
using Microsoft.EntityFrameworkCore;

namespace Day02.Repository
{
    public class StuCrsResRepository:IStuCrsResRepository
    {
        SchoolManagmentDbContext _context;
        public StuCrsResRepository(SchoolManagmentDbContext schoolManagmentDbContext)
        {
            _context = schoolManagmentDbContext;
        }
        public StuCrsRes? GetStudentCourseResult(int studentId, int courseId)
        {
            return _context.StuCrsRes
                .Include(s => s.Student)
                .Include(c => c.Course)
                .FirstOrDefault(x => x.StudentId == studentId && x.CourseId == courseId);
        }
    }
}
