using Day02.Models;

namespace Day02.Repository
{
    public interface IDepartmentRepository
    {
        public List<Department> GetAll();


        public Department GetByIdWithLoading(int id);
        public Department GetById(int id);

        public void AddDept(Department department);

        public void UpdateDept(int id, Department updatedDept);

        public void DeleteDept(int id);
        public void Save();


    }
}
