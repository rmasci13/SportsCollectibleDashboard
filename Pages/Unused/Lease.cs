using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class Lease
{
    public int LeaseId { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? StateAbbrev { get; set; }

    public string? Zip { get; set; }

    public string Tenant { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? LeaseAmount { get; set; }
}
