using Day02.Data.DbContexts;
using Day02.Models;
using Microsoft.EntityFrameworkCore;

namespace Day02.Repository
{
    public class TeacherRepository:ITeacherRepository
    {
        private readonly SchoolManagmentDbContext _context;

        public TeacherRepository(SchoolManagmentDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Teacher> GetAll()
        {
            return _context.Teachers
                           .Include(t => t.Department)
                           .Include(t => t.Course)
                           .ToList();
        }

        public Teacher GetById(int id)
        {
            return _context.Teachers
                           .Include(t => t.Department)
                           .Include(t => t.Course)
                           .FirstOrDefault(t => t.Id == id);
        }

        public void Add(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
        }

        public void Update(Teacher teacher)
        {
            _context.Teachers.Update(teacher);
        }

        public void Delete(int id)
        {
            var teacher = GetById(id);
            if (teacher != null)
                _context.Teachers.Remove(teacher);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
