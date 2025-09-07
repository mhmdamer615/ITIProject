using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Repositories
{
    public interface IGradeRepository
    {
        IEnumerable<Grade> GetAll();
        Grade? GetById(Guid id);
        void Add(Grade grade);
        void Update(Grade grade);
        void Delete(Guid id);
        void Save();

        IEnumerable<Grade> GetByTrainee(Guid traineeId);
    }
}

