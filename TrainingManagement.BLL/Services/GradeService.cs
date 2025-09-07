using TrainingManagement.BLL.VM;
using TrainingManagement.BLL.VM.Grade;
using TrainingManagement.DAL.Entities;
using TrainingManagement.DAL.Repositories;

namespace TrainingManagement.BLL.Services
{
    public class GradeService : IGradeService
    {
        private readonly IGradeRepository _repo;

        public GradeService(IGradeRepository repo)
        {
            _repo = repo;
        }

        public PagedResult<GradeDetailsVM> GetPaged(string? search, int page, int pageSize)
        {
            var query = _repo.GetAll();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(g => g.Trainee.FirstName.Contains(search) ||
                                         g.Trainee.LastName.Contains(search) ||
                                         g.Session.Course.Name.Contains(search));
            }

            var total = query.Count();
            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new GradeDetailsVM
                {
                    Id = g.Id,
                    Value = g.Value,
                    TraineeName = g.Trainee.FirstName + " " + g.Trainee.LastName,
                    SessionName = g.Session.Course.Name + " (" + g.Session.StartDate.ToShortDateString() + ")"
                })
                .ToList();

            return new PagedResult<GradeDetailsVM>
            {
                Items = items,
                TotalItems = total,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        public GradeDetailsVM? GetById(Guid id)
        {
            var grade = _repo.GetById(id);
            if (grade == null) return null;

            return new GradeDetailsVM
            {
                Id = grade.Id,
                CourseName = grade.Session.Course.Name,
                TraineeName = grade.Trainee.FirstName + " " + grade.Trainee.LastName,
                Value = grade.Value,
                SessionStart = grade.Session.StartDate,
                SessionEnd = grade.Session.EndDate
            };
        }

        public void Create(GradeVM vm)
        {
            var grade = new Grade
            {
                Id = Guid.NewGuid(),
                SessionId = vm.SessionId,
                TraineeId = vm.TraineeId,
                Value = vm.Value
            };

            _repo.Add(grade);
            _repo.Save();
        }

        public void Update(GradeVM vm)
        {
            var grade = _repo.GetById(vm.Id);
            if (grade == null) return;

            grade.SessionId = vm.SessionId;
            grade.TraineeId = vm.TraineeId;
            grade.Value = vm.Value;

            _repo.Update(grade);
            _repo.Save();
        }

        public void Delete(Guid id)
        {
            _repo.Delete(id);
            _repo.Save();
        }

        
    }
}
