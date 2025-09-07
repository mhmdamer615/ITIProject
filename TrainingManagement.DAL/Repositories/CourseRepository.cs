using Microsoft.EntityFrameworkCore;
using TrainingManagement.DAL.Data;
using TrainingManagement.DAL.Entities;

namespace TrainingManagement.DAL.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Course> GetAll()
        {
            return _context.Courses.Include(c => c.Instructor).ToList();
        }

        public Course? GetById(Guid id)
        {
            return _context.Courses
                .Include(c => c.Instructor)
                .FirstOrDefault(c => c.Id == id);
        }

        public void Add(Course course)
        {
            _context.Courses.Add(course);
        }

        public void Update(Course course)
        {
            _context.Courses.Update(course);
        }

        public void Delete(Guid id)
        {
            var course = GetById(id);
            if (course != null)
                _context.Courses.Remove(course);
        }

        public void Save()
        {
             _context.SaveChanges();
        }

        public IEnumerable<Course> SearchByName(string name)
        {
            return _context.Courses
                .Include(c => c.Instructor)
                .Where(c => c.Name.Contains(name))
                .ToList();
        }
    }
}
