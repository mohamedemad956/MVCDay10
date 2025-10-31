using Day02.Data.DbContexts;
using Day02.Models;
using Microsoft.EntityFrameworkCore;

namespace Day02.Repository
{
    public class CourseRepository:ICourseRepository
    {
        SchoolManagmentDbContext _context;
        public CourseRepository(SchoolManagmentDbContext schoolManagmentDbContext)
        {
            _context= schoolManagmentDbContext;
        }
        public List<Course> GetAll()
        {
            // Include = يجيب البيانات المرتبطة (Department)
            return _context.Courses
                           .ToList();
        }

        // 🟡 Get Course By Id
        public Course GetById(int id)
        {
            return _context.Courses
                           .Include(c => c.Department)
                           .FirstOrDefault(c => c.Id == id);
        }
        public Course GetByIdWithLoading(int id)
        {
            return _context.Courses
                           .Include(c => c.Department)
                           .FirstOrDefault(c => c.Id == id);
        }

        // 🟢 Add Course
        public void Add(Course course)
        {
            _context.Courses.Add(course);
        }

        // 🟡 Update Course
        public void Update(Course course)
        {
            _context.Courses.Update(course);
        }

        // 🔴 Delete Course
        public void Delete(int id)
        {
            var course = GetById(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
