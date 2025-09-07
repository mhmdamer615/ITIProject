using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.VM.Session;
using TrainingManagement.BLL.VM;
using TrainingManagement.BLL.VM.User;

namespace TrainingManagement.BLL.Services
{
    public interface ISessionService
    {
        PagedResult<SessionDetailsVM> GetPaged(string? search, int page, int pageSize);
        SessionDetailsVM? GetById(Guid id);
        void Create(BaseSessionVM vm);
        void Update(BaseSessionVM vm);
        void Delete(Guid id);
        IEnumerable<SessionDetailsVM> GetAll();
    }
}
