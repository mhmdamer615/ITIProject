using TrainingManagement.BLL.VM;
using TrainingManagement.BLL.VM.Course;
using TrainingManagement.BLL.VM.User;
using TrainingManagement.DAL.Entities;
using TrainingManagement.DAL.Enums;
using TrainingManagement.DAL.Repositories;

namespace TrainingManagement.BLL.Services
{

    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepo;
        private readonly IUserRepository _userRepo;

        public CourseService(ICourseRepository courseRepo, IUserRepository userRepo)
        {
            _courseRepo = courseRepo;
            _userRepo = userRepo;
        }

        public IEnumerable<CourseDetailsVM> GetAll()
        {
            return _courseRepo.GetAll().Select(c => new CourseDetailsVM
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Category = c.Category,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                InstructorFullName = c.Instructor != null
                    ? $"{c.Instructor.FirstName} {c.Instructor.LastName}"
                    : "N/A"
            }).ToList();
        }

        public CourseDetailsVM GetById(Guid id)
        {
            var c = _courseRepo.GetById(id);
            if (c == null) return null;

            return new CourseDetailsVM
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Category = c.Category,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                InstructorFullName = c.Instructor != null
                    ? $"{c.Instructor.FirstName} {c.Instructor.LastName}"
                    : "N/A"
            };
        }

        public void Create(CreateCourseVM vm)
        {
            var course = new Course
            {
                Id = Guid.NewGuid(),
                Name = vm.Name,
                Description = vm.Description,
                Category = vm.Category,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                IsActive = vm.IsActive,
                InstructorId = vm.InstructorId == Guid.Empty ? null : vm.InstructorId
            };

            _courseRepo.Add(course);
            _courseRepo.Save();
        }

        public EditCourseVM GetEditById(Guid id)
        {
            var c = _courseRepo.GetById(id);
            if (c == null) return null;

            return new EditCourseVM
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Category = c.Category,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsActive = c.IsActive,
                InstructorId = c.InstructorId ?? Guid.Empty
            };
        }

        public void Update(EditCourseVM vm)
        {
            var course = _courseRepo.GetById(vm.Id);
            if (course == null) return;

            course.Name = vm.Name;
            course.Description = vm.Description;
            course.Category = vm.Category;
            course.StartDate = vm.StartDate;
            course.EndDate = vm.EndDate;
            course.IsActive = vm.IsActive;
            course.InstructorId = vm.InstructorId == Guid.Empty ? null : vm.InstructorId;

            _courseRepo.Update(course);
            _courseRepo.Save();
        }

        public void Delete(Guid id)
        {
            _courseRepo.Delete(id);
            _courseRepo.Save();
        }

        public IEnumerable<UserVM> GetInstructors() =>
          _userRepo.GetAll()
          .Where(u => u.Role == UserRole.Instructor)
          .Select(u => new UserVM
          {
              Id = u.Id,
              FirstName = u.FirstName,
              LastName = u.LastName,
              Email = u.Email,
              Role = u.Role
          });

        public PagedResult<CourseDetailsVM> GetPaged(string? search, int page, int pageSize)
        {
            var query = _courseRepo.GetAll();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(c => c.Name.Contains(search)
                                      || c.Category.ToString().Contains(search));

            var totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(c => new CourseDetailsVM
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    Category = c.Category,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    IsActive = c.IsActive,
                    InstructorFullName = c.Instructor != null
                        ? $"{c.Instructor.FirstName} {c.Instructor.LastName}"
                        : "N/A"
                }).ToList();

            return new PagedResult<CourseDetailsVM>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = page,
                PageSize = pageSize
            };
        }
    }
}

