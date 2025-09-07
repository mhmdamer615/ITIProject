using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingManagement.BLL.Services;
using TrainingManagement.BLL.VM.Grade;
using TrainingManagement.DAL.Enums;

namespace TrainingManagement.Controllers
{
    public class GradeController : Controller
    {
        private readonly IGradeService _service;
        private readonly IUserService _Userservice;
        private readonly ISessionService _Sessionservice;




        public GradeController(IGradeService service , IUserService Userservice , ISessionService Sessionservice)
        {
            _service = service;
            _Userservice = Userservice;
            _Sessionservice = Sessionservice;
        }

        public IActionResult Index(string? search, int page = 1, int pageSize = 5)
        {
            var result = _service.GetPaged(search, page, pageSize);
            ViewBag.Search = search;
            return View(result);
        }

        public IActionResult Details(Guid id)
        {
            var grade = _service.GetById(id);
            if (grade == null) return NotFound();
            return View(grade);
        }

        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(GradeVM vm)
        {
            if (ModelState.IsValid)
            {
                _service.Create(vm);
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns();
            return View(vm);
        }

        public IActionResult Edit(Guid id)
        {
            var grade = _service.GetById(id);
            if (grade == null) return NotFound();

            var vm = new GradeVM
            {
                Id = grade.Id,
                SessionId = grade.SessionId,
                TraineeId = grade.TraineeId,
                Value = grade.Value
            };
            PopulateDropdowns();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(GradeVM vm)
        {
            if (ModelState.IsValid)
            {
                _service.Update(vm);
                return RedirectToAction(nameof(Index));
            }
            PopulateDropdowns();
            return View(vm);
        }

        public IActionResult Delete(Guid id)
        {
            var user = _service.GetById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }


        private void PopulateDropdowns()
        {
            ViewBag.Sessions = new SelectList(
            _Sessionservice.GetAll().Select(s => new {
             s.Id,
             DisplayName = s.CourseName
            }),
             "Id",
             "DisplayName"
            );

            var trainees = _Userservice.GetAll()
                .Where(u => u.Role == UserRole.Trainee)
                .Select(u => new
                {
                    u.Id,
                    FullName = u.FirstName + " " + u.LastName
                })
                .ToList();

            ViewBag.Trainees = new SelectList(trainees, "Id", "FullName");
        }

    }
}
