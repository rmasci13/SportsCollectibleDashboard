using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Customer
{
    public class DetailsModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public DetailsModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        public TblCustomer TblCustomer { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblcustomer = await _context.TblCustomers.FirstOrDefaultAsync(m => m.CustomerId == id);

            if (tblcustomer is not null)
            {
                TblCustomer = tblcustomer;

                return Page();
            }

            return NotFound();
        }
    }
}
