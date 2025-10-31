//using Day02.Data.DbContexts;
//using Microsoft.EntityFrameworkCore;

//namespace Day02.Models
//{
//    public class CourseBL
//    {
////        SchoolManagmentDbContext _context=new SchoolManagmentDbContext();
////        public List<Course> GetAll()
////        {
////            // Include = يجيب البيانات المرتبطة (Department)
////            return _context.Courses
////                           .Include(c => c.Department)
////                           .ToList();
////        }

////        // 🟡 Get Course By Id
////        public Course GetById(int id)
////        {
////            return _context.Courses
////                           .Include(c => c.Department)
////                           .FirstOrDefault(c => c.Id == id);
////        }

////        // 🟢 Add Course
////        public void Add(Course course)
////        {
////            _context.Courses.Add(course);
////            _context.SaveChanges();
////        }

////        // 🟡 Update Course
////        public void Update(Course course)
////        {
////            _context.Courses.Update(course);
////            _context.SaveChanges();
////        }

////        // 🔴 Delete Course
////        public void Delete(int id)
////        {
////            var course = GetById(id);
////            if (course != null)
////            {
////                _context.Courses.Remove(course);
////                _context.SaveChanges();
////            }
////        }

////        public void SaveInDB()
////        {
////            _context.SaveChanges();
////        }
////    }
////}
