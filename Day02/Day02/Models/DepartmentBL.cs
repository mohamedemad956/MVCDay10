//using AspNetCoreGeneratedDocument;
//using Day02.Data.DbContexts;
//using Microsoft.EntityFrameworkCore;

//namespace Day02.Models
//{
//    public class DepartmentBL
//    {
//            SchoolManagmentDbContext context = new SchoolManagmentDbContext();
//        public List<Department> GetAll()
//        {
//            return context.Departments.Include(D=>D.Students).ToList();
//        }
//        public Department GetById(int id)
//        {
//            return context.Departments.Include(D=>D.Students).FirstOrDefault(D=>D.Id==id);
//        }
//        public void AddDept(Department department)
//        {
//            context.Departments.Add(department);
//            context.SaveChanges();
//        }
//        public void UpdateDept(int id, Department updatedDept)
//        {
//            Department existingDept = context.Departments.FirstOrDefault(d => d.Id == id);

//            if (existingDept != null)
//            {
//                existingDept.Name = updatedDept.Name;
//                existingDept.MgrName = updatedDept.MgrName;

//                context.SaveChanges();
//            }
//        }
//        public void DeleteDept(int id)
//        {
//            Department dept = context.Departments.FirstOrDefault(d => d.Id == id);
//            if (dept != null)
//            {
//                context.Departments.Remove(dept);
//                context.SaveChanges();
//            }
//        }


//    }
//}
