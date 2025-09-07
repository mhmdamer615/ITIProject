using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Repositories
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAll();
        User? GetById(Guid id);
        User? GetByEmail(string email);
        void Add(User user);
        void Update(User user);
        void Delete(Guid id);
        void Save();
        IEnumerable<User> Search(string keyword);
    }
}
