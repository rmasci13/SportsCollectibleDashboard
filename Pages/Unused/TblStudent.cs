using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class TblStudent
{
    public int StudentId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly? Dob { get; set; }

    public string? Gender { get; set; }

    public string? Major { get; set; }

    public int? CarId { get; set; }

    public virtual TblCar? Car { get; set; }
}
