using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Shop
{
    public class EditModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public EditModel(ProjectMasciRobert.Rmasci2Context context)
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

            var tblshop =  await _context.TblShops.FirstOrDefaultAsync(m => m.ShopId == id);
            if (tblshop == null)
            {
                return NotFound();
            }
            TblShop = tblshop;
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

            _context.Attach(TblShop).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TblShopExists(TblShop.ShopId))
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

        private bool TblShopExists(int id)
        {
            return _context.TblShops.Any(e => e.ShopId == id);
        }
    }
}
