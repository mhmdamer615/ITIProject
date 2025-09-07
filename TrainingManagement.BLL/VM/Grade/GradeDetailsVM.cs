using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainingManagement.BLL.VM.Grade
{
    public class GradeDetailsVM : GradeVM
    {
        

        public DateTime SessionStart { get; set; }
        public DateTime SessionEnd { get; set; }
    }
}
