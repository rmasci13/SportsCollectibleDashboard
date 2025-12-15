using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Transaction
{
    public class CreateModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public CreateModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["CollectibleId"] = new SelectList(_context.TblCollectibles, "CollectibleId", "CollectibleId");
        ViewData["CustomerId"] = new SelectList(_context.TblCustomers, "CustomerId", "CustomerId");
        ViewData["ShopId"] = new SelectList(_context.TblShops, "ShopId", "ShopId");
            return Page();
        }

        [BindProperty]
        public TblTransaction TblTransaction { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.TblTransactions.Add(TblTransaction);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
