using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class TblDriver
{
    public int DriverId { get; set; }

    public string? DriverName { get; set; }

    public string? DriverCity { get; set; }

    public string? DriverAddress { get; set; }

    public string? DriverState { get; set; }

    public string? DriverZip { get; set; }

    public virtual ICollection<TblIncident> TblIncidents { get; set; } = new List<TblIncident>();
}
