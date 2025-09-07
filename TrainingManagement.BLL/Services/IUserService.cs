using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.VM;
using TrainingManagement.BLL.VM.User;

namespace TrainingManagement.BLL.Services
{
    public interface IUserService
    {
        PagedResult<UserVM> GetPaged(string? search, int page, int pageSize);
        UserDetailsVM? GetById(Guid id);
        void Create(UserVM vm);
        void Update(UserVM vm);
        void Delete(Guid id);
        IEnumerable<UserVM> GetInstructors();
        IEnumerable<UserVM> GetAll();
    }
}
