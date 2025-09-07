using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Repositories
{
    public interface ICourseRepository
    {
        IEnumerable<Course> GetAll();
        Course? GetById(Guid id);
        void Add(Course course);
        void Update(Course course);
        void Delete(Guid id);
        void Save();

        IEnumerable<Course> SearchByName(string name);
    }
}
