using Day02.Data.DbContexts;
using Day02.Models;
using Microsoft.EntityFrameworkCore;

namespace Day02.Repository
{
    public class DepartmentRepository:IDepartmentRepository
    {
        SchoolManagmentDbContext _context;
        public DepartmentRepository(SchoolManagmentDbContext schoolManagmentDbContext)
        {
            _context = schoolManagmentDbContext;
        }
        public List<Department> GetAll()
        {
            return _context.Departments.ToList();
        }
        public Department GetById(int id)
        {
            return _context.Departments.FirstOrDefault(D => D.Id == id);
        }
        public Department GetByIdWithLoading(int id)
        {
            return _context.Departments.Include(D => D.Students).FirstOrDefault(D => D.Id == id);
        }
        public void AddDept(Department department)
        {
            _context.Departments.Add(department);
        }
        public void UpdateDept(int id, Department updatedDept)
        {
            Department existingDept = _context.Departments.FirstOrDefault(d => d.Id == id);

            if (existingDept != null)
            {
                existingDept.Name = updatedDept.Name;
                existingDept.MgrName = updatedDept.MgrName;
            }
        }
        public void DeleteDept(int id)
        {
            Department dept = _context.Departments.FirstOrDefault(d => d.Id == id);
            if (dept != null)
            {
                _context.Departments.Remove(dept);
            }
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
