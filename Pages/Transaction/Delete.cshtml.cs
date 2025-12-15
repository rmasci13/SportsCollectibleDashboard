using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Transaction
{
    public class DeleteModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public DeleteModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public TblTransaction TblTransaction { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbltransaction = await _context.TblTransactions.FirstOrDefaultAsync(m => m.TransactionId == id);

            if (tbltransaction is not null)
            {
                TblTransaction = tbltransaction;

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

            var tbltransaction = await _context.TblTransactions.FindAsync(id);
            if (tbltransaction != null)
            {
                TblTransaction = tbltransaction;
                _context.TblTransactions.Remove(TblTransaction);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
