using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class Autoclient
{
    public int CustNo { get; set; }

    public string? CustName { get; set; }

    public int? Balance { get; set; }

    public int? MechanicNo { get; set; }

    public virtual Mechanic? MechanicNoNavigation { get; set; }
}
