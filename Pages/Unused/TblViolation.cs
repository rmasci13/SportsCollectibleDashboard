using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class TblViolation
{
    public int ViolationId { get; set; }

    public string? ViolationName { get; set; }

    public int? ViolationFine { get; set; }

    public virtual ICollection<TblIncident> TblIncidents { get; set; } = new List<TblIncident>();
}
