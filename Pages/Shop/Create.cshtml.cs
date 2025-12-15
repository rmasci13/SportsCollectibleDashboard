using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectMasciRobert;

namespace ProjectMasciRobert.Pages.Shop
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
            return Page();
        }

        [BindProperty]
        public TblShop TblShop { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.TblShops.Add(TblShop);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
