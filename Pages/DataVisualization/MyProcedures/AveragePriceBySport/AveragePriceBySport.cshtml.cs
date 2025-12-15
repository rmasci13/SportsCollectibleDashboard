using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ProjectMasciRobert.Pages.DataVisualization.MyProcedures.AveragePriceBySport
{
    public class SpAveragePriceBySportModel : PageModel
    {
        private readonly ProjectMasciRobert.Rmasci2Context _context;

        public SpAveragePriceBySportModel(ProjectMasciRobert.Rmasci2Context context)
        {
            _context = context;
        }

        public IList<SpAveragePriceBySport> SpAveragePriceBySport { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                var sportSQLParam = new Microsoft.Data.SqlClient.SqlParameter("@sport", DBNull.Value);
                ViewData["SelectedSport"] = "All Sports";
                SpAveragePriceBySport = await _context.SpAveragePriceBySports.FromSqlRaw("EXEC spAveragePriceBySport @sport", sportSQLParam)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                
            }
        }

        public async Task OnPostAsync()
        {
            try
            {
                var sport = HttpContext.Request.Form["mySport"].ToString();
                var sportSQLParam = new Microsoft.Data.SqlClient.SqlParameter("@sport", DBNull.Value);
                ViewData["SelectedSport"] = sport == "" ? "All Sports" : sport;
                if (sport != "")
                {
                    sportSQLParam = new Microsoft.Data.SqlClient.SqlParameter("@sport", sport);
                }
                SpAveragePriceBySport = await _context.SpAveragePriceBySports.FromSqlRaw("EXEC spAveragePriceBySport @sport", sportSQLParam)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}
