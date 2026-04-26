using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaebSMG.Tools.Enums
{
    public enum EnumTypeStates
    {
        Success,
        Created,
        Updated,
        Activated,
        Deactivated,
        AlreadyExists,
        NotFound,
        InvalidData,
        DbError,
        Error
    }
}
