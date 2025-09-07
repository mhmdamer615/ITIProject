using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingManagement.BLL.VM.Grade;
using TrainingManagement.BLL.VM;

namespace TrainingManagement.BLL.Services
{
    public interface IGradeService
    {
        PagedResult<GradeDetailsVM> GetPaged(string? search, int page, int pageSize);
        GradeDetailsVM? GetById(Guid id);
        void Create(GradeVM vm);
        void Update(GradeVM vm);
        void Delete(Guid id);
    }
}
