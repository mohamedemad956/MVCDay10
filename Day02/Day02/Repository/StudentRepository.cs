using Day02.Data.DbContexts;
using Day02.Models;

namespace Day02.Repository
{
    public class StudentRepository:IStudentRepository
    {
        SchoolManagmentDbContext Context;
        public StudentRepository(SchoolManagmentDbContext SchoolManagmentDbContext)
        {
            Context = SchoolManagmentDbContext;
        }
        public List<Student> GetAll()
        {
            return Context.Students.ToList();
        }
        public Student GetById(int id)
        {
            return Context.Students.FirstOrDefault(S => S.Id == id);
        }
        public void AddStud(Student student)
        {
            Context.Students.Add(student);
        }
        public void Delete(Student student)
        {
            Context.Remove(student); 
        }
        public void Save()
        {
            Context.SaveChanges();
        }
       
    }
}
