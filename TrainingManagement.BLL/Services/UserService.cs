using TrainingManagement.BLL.VM;
using TrainingManagement.BLL.VM.Course;
using TrainingManagement.BLL.VM.User;
using TrainingManagement.DAL.Entities;
using TrainingManagement.DAL.Enums;
using TrainingManagement.DAL.Repositories;

namespace TrainingManagement.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public PagedResult<UserVM> GetPaged(string? search, int page, int pageSize)
        {
            var query = string.IsNullOrEmpty(search)
                ? _repo.GetAll()
                : _repo.Search(search);

            var totalCount = query.Count();
            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserVM
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Role = u.Role
                }).ToList();

            return new PagedResult<UserVM>
            {
                Items = items,
                TotalItems = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        public UserDetailsVM? GetById(Guid id)
        {
            var user = _repo.GetById(id);
            if (user == null) return null;

            return new UserDetailsVM
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Role = user.Role,
                Courses = user.CoursesTaught?.Select(c => new BaseCourseVM
                {
                    Id = c.Id,
                    Name = c.Name,
                    Category = c.Category,
                    Description = c.Description
                }).ToList() ?? new List<BaseCourseVM>()
            };
        }


        public IEnumerable<UserVM> GetAll()
        {
            return _repo.GetAll().Select(u => new UserVM
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Role = u.Role
            }).ToList();
        }

        public void Create(UserVM vm)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Email = vm.Email,
                Role = vm.Role
            };

            _repo.Add(user);
            _repo.Save();
        }

        public void Update(UserVM vm)
        {
            var user = _repo.GetById(vm.Id);
            if (user == null) return;

            user.FirstName = vm.FirstName;
            user.LastName = vm.LastName;
            user.Email = vm.Email;
            user.Role = vm.Role;

            _repo.Update(user);
            _repo.Save();
        }

        public void Delete(Guid id)
        {
            _repo.Delete(id);
            _repo.Save();
        }

        public IEnumerable<UserVM> GetInstructors()
        {
            return _repo.GetAll()
                .Where(u => u.Role == UserRole.Instructor)   
                .Select(u => new UserVM
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Role = u.Role
                }).ToList();
        }
    }
}
