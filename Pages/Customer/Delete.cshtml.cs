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
    public class DeleteModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public DeleteModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblcustomer = await _context.TblCustomers.FindAsync(id);
            if (tblcustomer != null)
            {
                TblCustomer = tblcustomer;
                _context.TblCustomers.Remove(TblCustomer);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
