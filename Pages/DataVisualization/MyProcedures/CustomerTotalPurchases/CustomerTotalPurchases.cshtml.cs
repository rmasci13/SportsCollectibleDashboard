using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ProjectMasciRobert.Pages.DataVisualization.MyProcedures.CustomerTotalPurchases
{
    public class CustomerTotalPurchasesModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public CustomerTotalPurchasesModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        public IList<SpCustomerTotalPurchases> SpCustomerTotalPurchases { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                SpCustomerTotalPurchases = await _context.SpCustomerTotalPurchases.FromSqlRaw("EXEC spCustomerTotalPurchases").ToListAsync();
            }
            catch (Exception ex)
            {
                
            }
        }

        public async Task OnPostAsync()
        {
            SpCustomerTotalPurchases = await _context.SpCustomerTotalPurchases.FromSqlRaw("EXEC spCustomerTotalPurchases").ToListAsync();
        }
    }
}
