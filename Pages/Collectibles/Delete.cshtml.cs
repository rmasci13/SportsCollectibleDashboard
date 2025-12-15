using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Collectibles
{
    public class DeleteModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public DeleteModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public TblCollectible TblCollectible { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblcollectible = await _context.TblCollectibles.FirstOrDefaultAsync(m => m.CollectibleId == id);

            if (tblcollectible is not null)
            {
                TblCollectible = tblcollectible;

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

            var tblcollectible = await _context.TblCollectibles.FindAsync(id);
            if (tblcollectible != null)
            {
                TblCollectible = tblcollectible;
                _context.TblCollectibles.Remove(TblCollectible);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
