using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Transaction
{
    public class EditModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public EditModel(ProjectMasciRobert.Rmasci2Context context)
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

            var tbltransaction =  await _context.TblTransactions.FirstOrDefaultAsync(m => m.TransactionId == id);
            if (tbltransaction == null)
            {
                return NotFound();
            }
            TblTransaction = tbltransaction;
           ViewData["CollectibleId"] = new SelectList(_context.TblCollectibles, "CollectibleId", "CollectibleId");
           ViewData["CustomerId"] = new SelectList(_context.TblCustomers, "CustomerId", "CustomerId");
           ViewData["ShopId"] = new SelectList(_context.TblShops, "ShopId", "ShopId");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(TblTransaction).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TblTransactionExists(TblTransaction.TransactionId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool TblTransactionExists(int id)
        {
            return _context.TblTransactions.Any(e => e.TransactionId == id);
        }
    }
}
