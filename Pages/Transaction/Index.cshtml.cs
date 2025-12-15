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
    public class IndexModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public IndexModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        public IList<TblTransaction> TblTransaction { get;set; } = default!;

        public async Task OnGetAsync()
        {
            TblTransaction = await _context.TblTransactions
                .Include(t => t.Collectible)
                .Include(t => t.Customer)
                .Include(t => t.Shop).ToListAsync();
        }
    }
}
