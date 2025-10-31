using Day02.Models;
using Day02.Repository;
using Day02.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Day02.Controllers
{
    public class StudentController : Controller
    {
        IStudentRepository _studentRepository;
        IDepartmentRepository _departmentRepository;
        IStuCrsResRepository _stuCrsResRepository;
        public StudentController(IStudentRepository studentRepository,IDepartmentRepository departmentRepository, IStuCrsResRepository stuCrsResRepository)
        {
            _studentRepository=studentRepository;
            _departmentRepository=departmentRepository;
            _stuCrsResRepository = stuCrsResRepository;
        }

        public IActionResult ShowAll()
        {
            List<Student> StudList = _studentRepository.GetAll();
            return View("ShowAll",StudList);    
        }
        [HttpGet]
        public IActionResult Add()
        {

            List<Department> DeptList = _departmentRepository.GetAll();
            StudDeptViewModel SDVM = new StudDeptViewModel()
            {
                DeptList = DeptList
            };
            return View("Add", SDVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(Student student)
        {
            if(student.Name!=null&&student.DepartmentId!=0)
            {
                _studentRepository.AddStud(student);
                _studentRepository.Save();
                return RedirectToAction(nameof(ShowAll));
               
                var vm = new StudDeptViewModel
                {
                    Id = student.Id,
                    Name = student.Name,
                    Age=student.Age,
                    DepartmentId = student.DepartmentId,
                    DeptList = _departmentRepository.GetAll()
                };
            }
            return View("Add",student);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student student=_studentRepository.GetById(id);
            List<Department> DeptList = _departmentRepository.GetAll();
            StudDeptViewModel SDVM = new StudDeptViewModel()
            {
                Id=student.Id,
                Name=student.Name,
                Age=student.Age,
                DepartmentId=student.DepartmentId,
                DeptList=DeptList
                
            };
            return View("Edit",SDVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(Student student, int id)
        {
            if (student.Name != null)
            {
                Student oldstud = _studentRepository.GetById(id);
                oldstud.Name = student.Name;
                oldstud.Age = student.Age;
                oldstud.DepartmentId = student.DepartmentId;
                _studentRepository.Save();
                return RedirectToAction(nameof(ShowAll));
            }
            return View("Edit", student);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            return View("Delete",_studentRepository.GetById(id));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(Student student,int id)
        {
            Student student1 = _studentRepository.GetById(id);
            if(student1!=null)
            {
                _studentRepository.Delete(student1);
                return RedirectToAction(nameof(ShowAll));
            }
            return NotFound();
        }
        public IActionResult ShowDetails(int id)
        {
            Student student = _studentRepository.GetById(id);
            return View("ShowDetails", student);
        }
        public IActionResult ShowDegree(int studentId, int courseId)
        {
            var result = _stuCrsResRepository.GetStudentCourseResult(studentId, courseId);
            if (result == null)
                return NotFound();

            var vm = new StudentCourseDegreeViewModel
            {
                StudentName = result.Student.Name,
                CourseName = result.Course.Name,
                Degree = result.Grade,
                DegreeColor = result.Grade >= result.Course.MinDegree ? "green" : "red"
            };

            return View("ShowDegree", vm);
        }

    }
}
