using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class TblPolice
{
    public int PoliceId { get; set; }

    public string? PoliceName { get; set; }

    public virtual ICollection<TblIncident> TblIncidents { get; set; } = new List<TblIncident>();
}
