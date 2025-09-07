using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using TrainingManagement.BLL.Services;
using TrainingManagement.BLL.VM.Session;

namespace TrainingManagement.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ICourseService _courseService;

        public SessionController(ISessionService sessionService, ICourseService courseService)
        {
            _sessionService = sessionService;
            _courseService = courseService;
        }

        public IActionResult Index(string? search, int page = 1, int pageSize = 5)
        {
            var result = _sessionService.GetPaged(search, page, pageSize);
            ViewBag.Search = search;
            return View(result);
        }

        public IActionResult Details(Guid id)
        {
            var session = _sessionService.GetById(id);
            if (session == null) return NotFound();
            return View(session);
        }

        public IActionResult Create()
        {
            PopulateCoursesDropDown();
            return View(new BaseSessionVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BaseSessionVM vm)
        {
            if (ModelState.IsValid)
            {
                _sessionService.Create(vm);
                return RedirectToAction(nameof(Index));
            }
            PopulateCoursesDropDown();
            return View(vm);
        }

        public IActionResult Edit(Guid id)
        {
            var session = _sessionService.GetById(id);
            if (session == null) return NotFound();

            var vm = new BaseSessionVM
            {
                Id = session.Id,
                CourseId = session.CourseId,
                StartDate = session.StartDate,
                EndDate = session.EndDate
            };

            PopulateCoursesDropDown();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BaseSessionVM vm)
        {
            if (ModelState.IsValid)
            {
                _sessionService.Update(vm);
                return RedirectToAction(nameof(Index));
            }
            PopulateCoursesDropDown();
            return View(vm);
        }

        public IActionResult Delete(Guid id)
        {
            var user = _sessionService.GetById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _sessionService.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        private void PopulateCoursesDropDown()
        {
            var courses = _courseService.GetAll()
                .Select(c => new { c.Id, c.Name })
                .ToList();
            ViewBag.Courses = new SelectList(courses, "Id", "Name");
        }
    }
}
