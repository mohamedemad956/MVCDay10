//using Day02.Data.DbContexts;
//using Microsoft.EntityFrameworkCore;

//namespace Day02.Models
//{
//    public class StudentBL
//    {
//        SchoolManagmentDbContext Context=new SchoolManagmentDbContext();
//        public List<Student> GetAll()
//        {
//           return Context.Students.ToList();
//        }
//        public Student GetById(int id)
//        {
//            return Context.Students.FirstOrDefault(S => S.Id == id);
//        }
//        public void AddStud(Student student)
//        {
//            Context.Students.Add(student);
//            Context.SaveChanges();
//        }
//        public void SaveInDB()
//        {
//            Context.SaveChanges();
//        }
//        public void Delete(Student student)
//        {
//            Context.Remove(student);
//            Context.SaveChanges();
//        }
//    }
//}
