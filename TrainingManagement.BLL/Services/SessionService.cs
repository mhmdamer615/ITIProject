using TrainingManagement.BLL.VM;
using TrainingManagement.BLL.VM.Session;
using TrainingManagement.DAL.Entities;
using TrainingManagement.DAL.Repositories;

namespace TrainingManagement.BLL.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _repo;

        public SessionService(ISessionRepository repo)
        {
            _repo = repo;
        }

        public PagedResult<SessionDetailsVM> GetPaged(string? search, int page, int pageSize)
        {
            var query = _repo.GetAll();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(s => s.Course.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

            var totalItems = query.Count();

            var items = query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(s => new SessionDetailsVM
                {
                    Id = s.Id,
                    CourseName = s.Course.Name,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate
                }).ToList();

            return new PagedResult<SessionDetailsVM>
            {
                Items = items,
                TotalItems = totalItems,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        public SessionDetailsVM? GetById(Guid id)
        {
            var s = _repo.GetById(id);
            if (s == null) return null;

            return new SessionDetailsVM
            {
                Id = s.Id,
                CourseId = s.CourseId,
                CourseName = s.Course.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate
            };
        }

        public void Create(BaseSessionVM vm)
        {
            var session = new Session
            {
                Id = Guid.NewGuid(),
                CourseId = vm.CourseId,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate
            };

            _repo.Add(session);
            _repo.Save();
        }

        public void Update(BaseSessionVM vm)
        {
            var s = _repo.GetById(vm.Id);
            if (s == null) return;

            s.CourseId = vm.CourseId;
            s.StartDate = vm.StartDate;
            s.EndDate = vm.EndDate;

            _repo.Update(s);
            _repo.Save();
        }

        public void Delete(Guid id)
        {
            _repo.Delete(id);
            _repo.Save();
        }

        public IEnumerable<SessionDetailsVM> GetAll()
        {
            return _repo.GetAll().Select(s => new SessionDetailsVM
            {
                Id = s.Id,
                CourseName= s.Course.Name,
                CourseId = s.CourseId,
                StartDate = s.StartDate,
                EndDate = s.EndDate


            }).ToList();
        }
    }
}
