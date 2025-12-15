using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ProjectMasciRobert.Pages.DataVisualization.MyViews
{
    public class VwRecentPurchasesModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public VwRecentPurchasesModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        public IList<VwRecentPurchase> VwRecentPurchase { get; set; }

        public async Task OnGetAsync()
        {
            VwRecentPurchase = await _context.VwRecentPurchases.ToListAsync();
        }
    }
}
