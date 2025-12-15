using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ProjectMasciRobert.Pages.DataVisualization.MyProcedures.NumShopSales
{
    public class NumShopSaleModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public NumShopSaleModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        public IList<SpNumShopSale> SpNumShopSale { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                SpNumShopSale = await _context.SpNumShopSales.FromSqlRaw("EXEC spNumShopSales").ToListAsync();
            }
            catch (Exception ex)
            {
                
            }
        }

        public async Task OnPostAsync()
        {
            SpNumShopSale = await _context.SpNumShopSales.FromSqlRaw("EXEC spNumShopSales").ToListAsync();
        }
    }
}
