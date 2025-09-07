using Microsoft.AspNetCore.Mvc;
using TrainingManagement.BLL.Services;
using TrainingManagement.BLL.VM.User;

namespace TrainingManagement.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        public IActionResult Index(string? search, int page = 1, int pageSize = 5)
        {
            var users = _service.GetPaged(search, page, pageSize);
            return View(users);
        }

        public IActionResult Details(Guid id)
        {
            var user = _service.GetById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(UserVM vm)
        {
            if (ModelState.IsValid)
            {
                _service.Create(vm);
                return RedirectToAction("Index");
            }
            return View(vm);
        }

        public IActionResult Edit(Guid id)
        {
            var user = _service.GetById(id);
            if (user == null) return NotFound();

            var vm = new UserVM
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(UserVM vm)
        {
            if (ModelState.IsValid)
            {
                _service.Update(vm);
                return RedirectToAction("Index");
            }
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
    }
}
