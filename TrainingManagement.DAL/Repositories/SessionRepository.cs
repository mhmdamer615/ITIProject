using Microsoft.EntityFrameworkCore;
using TrainingManagement.DAL.Data;
using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly ApplicationDbContext _context;

        public SessionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Session> GetAll()
        {
            return _context.Sessions.Include(s => s.Course).ToList();
        }

        public Session? GetById(Guid id)
        {
            return _context.Sessions.Include(s => s.Course)
                                    .FirstOrDefault(s => s.Id == id);
        }

        public void Add(Session session)
        {
            _context.Sessions.Add(session);
        }

        public void Update(Session session)
        {
            _context.Sessions.Update(session);
        }

        public void Delete(Guid id)
        {
            var session = GetById(id);
            if (session != null)
                _context.Sessions.Remove(session);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public IEnumerable<Session> Search(string courseName)
        {
            return _context.Sessions.Include(s => s.Course)
                                    .Where(s => s.Course.Name.Contains(courseName))
                                    .ToList();
        }
    }

}
