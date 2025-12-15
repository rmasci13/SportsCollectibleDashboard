using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Collectibles
{
    public class EditModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public EditModel(ProjectMasciRobert.Rmasci2Context context)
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

            var tblcollectible =  await _context.TblCollectibles.FirstOrDefaultAsync(m => m.CollectibleId == id);
            if (tblcollectible == null)
            {
                return NotFound();
            }
            TblCollectible = tblcollectible;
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

            _context.Attach(TblCollectible).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TblCollectibleExists(TblCollectible.CollectibleId))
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

        private bool TblCollectibleExists(int id)
        {
            return _context.TblCollectibles.Any(e => e.CollectibleId == id);
        }
    }
}
