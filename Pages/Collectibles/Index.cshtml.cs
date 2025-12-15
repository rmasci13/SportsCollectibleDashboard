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
    public class IndexModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public IndexModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        public IList<TblCollectible> TblCollectible { get;set; } = default!;

        public async Task OnGetAsync()
        {
            TblCollectible = await _context.TblCollectibles.ToListAsync();
        }
    }
}
