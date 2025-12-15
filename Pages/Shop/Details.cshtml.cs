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
    public class DetailsModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public DetailsModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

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
    }
}
