using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Constants
{
    public enum AuditLogTypes
    {
        Created,
        Deleted,
        ObjectEdit,
        PropertyEdit,
        Reverted,
        Login,
        Logout,
        Register,
        ViewDetails,
        ViewDashboard,
        ViewListing,
        FailedLogin
    }
}
