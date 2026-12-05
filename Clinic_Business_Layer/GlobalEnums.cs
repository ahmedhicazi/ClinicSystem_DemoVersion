using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Business_Layer
{
    public enum enAddResult
    {
        Success,
        Failed,
        AlreadyExists,
        InvalidData,
        DependencyFailed
    }
    public enum enDeleteResult { NotFound, Success,HasRelation,Failed }

    public enum enSaveMode { AddNew,Update}

    public enum enAppointmentStatus
    {
        Pending = 1,
        Completed = 2,
        Cancelled = 3
    }

}
