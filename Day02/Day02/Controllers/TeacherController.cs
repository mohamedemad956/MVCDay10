using AutoMapper;
using Day02.Data.DbContexts;
using Day02.Models;
using Day02.Repository;
using Day02.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Day02.Controllers
{
    
    public class TeacherController : Controller
    {

        private readonly SchoolManagmentDbContext _context;
        private readonly IMapper _mapper;

        public TeacherController(SchoolManagmentDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // 🟢 عرض كل المدرسين
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var teachers = await _context.Teachers
                .Include(t => t.Department)
                .Include(t => t.Course)
                .ToListAsync();

            var viewModel = _mapper.Map<List<TeacherViewModel>>(teachers);
            return View(viewModel);
        }

        // 🟡 عرض تفاصيل مدرس واحد
        public async Task<IActionResult> Details(int id)
        {
            var teacher = await _context.Teachers
                .Include(t => t.Department)
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                return NotFound();

            var viewModel = _mapper.Map<TeacherViewModel>(teacher);
            return View(viewModel);
        }

        // 🟢 صفحة إنشاء مدرس جديد
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Departments = _context.Departments.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }

        // 🟢 إضافة مدرس جديد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TeacherViewModel model)
        {
            if (ModelState.IsValid)
            {
                var teacher = _mapper.Map<Teacher>(model);
                _context.Teachers.Add(teacher);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = _context.Departments.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View(model);
        }

        // 🟠 تعديل بيانات مدرس
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            var model = _mapper.Map<TeacherViewModel>(teacher);
            ViewBag.Departments = _context.Departments.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TeacherViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existingTeacher = await _context.Teachers.FindAsync(model.Id);
                if (existingTeacher == null)
                    return NotFound();

                _mapper.Map(model, existingTeacher);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = _context.Departments.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View(model);
        }

        // 🔴 حذف مدرس
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await _context.Teachers
                .Include(t => t.Department)
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                return NotFound();

            var viewModel = _mapper.Map<TeacherViewModel>(teacher);
            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
