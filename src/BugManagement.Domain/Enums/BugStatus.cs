using System;
using System.Collections.Generic;
using System.Text;

namespace BugManagement.Domain.Enums
{
   

    public enum BugStatus
    {
        Open = 1,
        WorkInProgress = 2,
        Hold = 3,
        Closed = 4,
        Rejected = 5
    }
}
