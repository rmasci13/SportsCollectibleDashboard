using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class TblIncident
{
    public int IncidentId { get; set; }

    public DateOnly? IncidentDate { get; set; }

    public int? ViolationId { get; set; }

    public int? PoliceId { get; set; }

    public int? DriverId { get; set; }

    public virtual TblDriver? Driver { get; set; }

    public virtual TblPolice? Police { get; set; }

    public virtual TblViolation? Violation { get; set; }
}
