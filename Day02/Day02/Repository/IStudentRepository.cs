using Day02.Models;

namespace Day02.Repository
{
    public interface IStudentRepository
    {
        public List<Student> GetAll();


        public Student GetById(int id);


        public void AddStud(Student student);


        public void Delete(Student student);


        public void Save();
        
    }
}
