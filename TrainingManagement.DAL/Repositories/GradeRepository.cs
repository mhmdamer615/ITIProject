using Microsoft.EntityFrameworkCore;
using TrainingManagement.DAL.Data;
using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Repositories
{
    public class GradeRepository : IGradeRepository
    {
        private readonly ApplicationDbContext _context;

        public GradeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Grade> GetAll()
        {
            return _context.Grades
                .Include(g => g.Session)
                .ThenInclude(s => s.Course)
                .Include(g => g.Trainee)
                .ToList();
        }

        public Grade? GetById(Guid id)
        {
            return _context.Grades
                .Include(g => g.Session)
                .ThenInclude(s => s.Course)
                .Include(g => g.Trainee)
                .FirstOrDefault(g => g.Id == id);
        }

        public void Add(Grade grade)
        {
            _context.Grades.Add(grade);
        }

        public void Update(Grade grade)
        {
            _context.Grades.Update(grade);
        }

        public void Delete(Guid id)
        {
            var grade = GetById(id);
            if (grade != null)
                _context.Grades.Remove(grade);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public IEnumerable<Grade> GetByTrainee(Guid traineeId)
        {
            return _context.Grades
                .Include(g => g.Session)
                .ThenInclude(s => s.Course)
                .Where(g => g.TraineeId == traineeId)
                .ToList();
        }
    }
}
