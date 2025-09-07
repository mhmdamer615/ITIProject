using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.VM;
using TrainingManagement.BLL.VM.Course;
using TrainingManagement.BLL.VM.User;

namespace TrainingManagement.BLL.Services
{
    public interface ICourseService
    {
        IEnumerable<CourseDetailsVM> GetAll();
        CourseDetailsVM? GetById(Guid id);
        void Create(CreateCourseVM vm);
        EditCourseVM? GetEditById(Guid id);
        void Update(EditCourseVM vm);
        void Delete(Guid id);
        IEnumerable<UserVM> GetInstructors();

        PagedResult<CourseDetailsVM> GetPaged(string? search, int page, int pageSize);
    }
}
