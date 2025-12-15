using System;
using System.Collections.Generic;

namespace ProjectMasciRobert.Pages.Unused;

public partial class TblFaculty
{
    public int FacultyId { get; set; }

    public string FacName { get; set; } = null!;

    public string FacGender { get; set; } = null!;

    public DateOnly? HireDate { get; set; }

    public int? CarId { get; set; }

    public virtual TblCar? Car { get; set; }
}
