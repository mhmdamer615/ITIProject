using Microsoft.EntityFrameworkCore;
using TrainingManagement.DAL.Data;
using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<User> GetAll()
        {
            return _context.Users.Include(u => u.CoursesTaught).ToList();
        }

        public User? GetById(Guid id)
        {
            return _context.Users
                .Include(u => u.CoursesTaught)
                .FirstOrDefault(u => u.Id == id);
        }

        public User? GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
        }

        public void Delete(Guid id)
        {
            var user = GetById(id);
            if (user != null)
                _context.Users.Remove(user);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public IEnumerable<User> Search(string keyword)
        {
            return _context.Users
                .Where(u => u.FirstName.Contains(keyword) || u.LastName.Contains(keyword) || u.Email.Contains(keyword))
                .ToList();
        }
    }
}
