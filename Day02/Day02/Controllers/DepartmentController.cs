using Day02.Models;
using Day02.Repository;
using Day02.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Day02.Controllers
{
    public class DepartmentController : Controller
    {
      IDepartmentRepository _departmentRepository;
        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository=departmentRepository;
        }
        [HttpGet]
        public IActionResult Index()
        {
            List<Department> DeptList = _departmentRepository.GetAll();
            return View("Index", DeptList);
        }
        public IActionResult ShowAll()
        {
            List<Department> DeptList=_departmentRepository.GetAll();
            return View("ShowAll", DeptList);
        }
        public IActionResult ShowDetails(int id) 
        {
            Department Dept=_departmentRepository.GetByIdWithLoading(id);
            return View("ShowDetails",Dept);
        }
        
        [HttpGet]
        
        public IActionResult Add()
        {
            return View(new DepartmentDetailsViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(DepartmentDetailsViewModel deptVM)
        {
            if (ModelState.IsValid && deptVM.Name != null)
            {
                
                Department dept = new Department
                {
                    Name = deptVM.Name,
                    MgrName = deptVM.MgrName
                };

                _departmentRepository.AddDept(dept);
                _departmentRepository.Save();
                return RedirectToAction(nameof(Index));
            }

            
            return View("Add", deptVM);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Department dept = _departmentRepository.GetByIdWithLoading(id);
            if (dept == null)
                return NotFound();

            var vm = new DepartmentDetailsViewModel
            {
                Id = dept.Id,
                Name = dept.Name,
                MgrName = dept.MgrName
            };

            return View("Edit", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(DepartmentDetailsViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var dept = new Department
                {
                    Id = vm.Id,
                    Name = vm.Name,
                    MgrName = vm.MgrName
                };

                _departmentRepository.UpdateDept(vm.Id, dept);
                _departmentRepository.Save();
                return RedirectToAction(nameof(Index));
            }

            return View("Edit", vm);
        }
        // GET: Department/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Department dept = _departmentRepository.GetByIdWithLoading(id);
            if (dept == null)
                return NotFound();

            var vm = new DepartmentDetailsViewModel
            {
                Id = dept.Id,
                Name = dept.Name,
                MgrName = dept.MgrName
            };

            return View("Delete", vm);
        }

        // POST: Department/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            Department dept = _departmentRepository.GetByIdWithLoading(id);
            if (dept == null)
                return NotFound();

            _departmentRepository.DeleteDept(id);
            return RedirectToAction(nameof(Index));
        }

        //public IActionResult DepartmentSummary(int id)
        //{
        //    Department dept = departmentBL.GetById(id);

        //    if (dept == null)
        //        return NotFound();

        //    var vm = new DepartmentDetailsViewModel
        //    {
        //        DepartmentName = dept.Name,
        //        StudentsNames = dept.Students
        //                            .Where(s => s.Age > 25)
        //                            .Select(s => s.Name)
        //                            .ToList(),
        //        DepartmentState = dept.Students.Count > 50 ? "Main" : "Branch"
        //    };

        //    return View("DepartmentSummary", vm);
        //}

    }
}
