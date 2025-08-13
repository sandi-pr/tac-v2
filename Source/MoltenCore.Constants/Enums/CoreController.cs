using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Constants.Enums
{
    [Flags]
    public enum CoreController
    {
        None,
        Listing = 0b_0000_0000,
        Details = 0b_0000_0001,
        Create = 0b_0000_0010,
        Dashboard = 0b_0000_0100,
        All = Listing | Details | Create | Dashboard
    }
}
