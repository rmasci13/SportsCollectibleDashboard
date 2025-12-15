using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class Mechanic
{
    public int MechanicNo { get; set; }

    public string? MechanicName { get; set; }

    public DateOnly? ServiceDate { get; set; }

    public virtual ICollection<Autoclient> Autoclients { get; set; } = new List<Autoclient>();
}
