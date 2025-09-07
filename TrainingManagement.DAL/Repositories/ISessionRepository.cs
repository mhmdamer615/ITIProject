using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Repositories
{
    public interface ISessionRepository
    {
        IEnumerable<Session> GetAll();
        Session? GetById(Guid id);
        void Add(Session session);
        void Update(Session session);
        void Delete(Guid id);
        void Save();
        IEnumerable<Session> Search(string courseName);
    }
}
