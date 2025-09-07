using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TrainingManagement.BLL.Services;
using TrainingManagement.Models;

namespace TrainingManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IUserService _userService;
        private readonly ISessionService _sessionService;
        private readonly IGradeService _gradeService;

        public HomeController(ICourseService courseService, IUserService userService,
            ISessionService sessionService, IGradeService gradeService)
        {
            _courseService = courseService;
            _userService = userService;
            _sessionService = sessionService;
            _gradeService = gradeService;
        }

        public IActionResult Index()
        {
            var coursesCount = _courseService.GetAll().Count();

            var usersCount = _userService.GetAll().Count();

            var sessionsCount = _sessionService.GetAll().Count();

            var gradesPaged = _gradeService.GetPaged(null, 1, 10); 
            var gradesCount = gradesPaged.TotalItems;

            ViewBag.CoursesCount = coursesCount;
            ViewBag.UsersCount = usersCount;
            ViewBag.SessionsCount = sessionsCount;
            ViewBag.GradesCount = gradesCount;

            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
