using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingManagement.BLL.Services;
using TrainingManagement.BLL.VM.Course;
using TrainingManagement.DAL.Entities;
using TrainingManagement.DAL.Enums;

namespace TrainingManagement.Controllers
{
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IUserService _userService;

        public CourseController(ICourseService courseService, IUserService userService)
        {
            _courseService = courseService;
            _userService = userService;
        }

        public IActionResult Index(string? search, int page = 1, int pageSize = 5)
        {
            var result = _courseService.GetPaged(search, page, pageSize);
            ViewBag.Search = search;
            return View(result);
        }

        public IActionResult Details(Guid id)
        {
            var course = _courseService.GetById(id);
            if (course == null)
            {
                TempData["ErrorMessage"] = "Course not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        public IActionResult Create()
        {
            PopulateInstructorsDropDown(); 
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateCourseVM vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _courseService.Create(vm);
                    TempData["SuccessMessage"] = "Course created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Error: {ex.Message}";
                }
            }
            PopulateInstructorsDropDown();  
            return View(vm);
        }
      

        public IActionResult Edit(Guid id)
        {
            var course = _courseService.GetEditById(id);
            if (course == null)
            {
                TempData["ErrorMessage"] = "Course not found!";
                return RedirectToAction(nameof(Index));
            }

            PopulateInstructorsDropDown();
            return View(course);
        }


        [HttpPost]
        public IActionResult Edit(EditCourseVM vm)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _courseService.Update(vm);
                    TempData["SuccessMessage"] = "Course updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Error: {ex.Message}";
                }
            }
            PopulateInstructorsDropDown();
            return View(vm);
        }

        public IActionResult Delete(Guid id)
        {
            var course = _courseService.GetById(id);
            if (course == null)
            {
                TempData["ErrorMessage"] = "Course not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            try
            {
                _courseService.Delete(id);
                TempData["SuccessMessage"] = "Course deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        private void LoadInstructors()
        {
            var instructors = _userService.GetInstructors();
            ViewBag.Instructors = new SelectList(instructors, "Id", "FullName");
        }
        public JsonResult IsCourseNameUnique(string name, Guid id)
        {
            var exists = _courseService.GetAll().Any(c => c.Name == name && c.Id != id);
            return Json(!exists);
        }

        private void PopulateInstructorsDropDown()
        {
            var instructors = _userService.GetAll()   
                .Where(u => u.Role == UserRole.Instructor)
                .Select(u => new { u.Id, FullName = u.FirstName + " " + u.LastName })
                .ToList();

            ViewBag.Instructors = new SelectList(instructors, "Id", "FullName");
        }
    }
}

   