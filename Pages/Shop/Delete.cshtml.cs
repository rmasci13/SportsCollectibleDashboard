using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Shop
{
    public class DeleteModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public DeleteModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public TblShop TblShop { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblshop = await _context.TblShops.FirstOrDefaultAsync(m => m.ShopId == id);

            if (tblshop is not null)
            {
                TblShop = tblshop;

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

            var tblshop = await _context.TblShops.FindAsync(id);
            if (tblshop != null)
            {
                TblShop = tblshop;
                _context.TblShops.Remove(TblShop);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
