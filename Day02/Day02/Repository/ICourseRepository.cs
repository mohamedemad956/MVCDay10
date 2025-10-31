using Day02.Models;
using Microsoft.EntityFrameworkCore;

namespace Day02.Repository
{
    public interface ICourseRepository
    {
        public List<Course> GetAll();

        public Course GetById(int id);
        public Course GetByIdWithLoading(int id);

        public void Add(Course course);

        public void Update(Course course);

        public void Delete(int id);


        public void Save();
        
    }
}
