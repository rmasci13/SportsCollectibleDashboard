using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectMasciRobert.Pages.DataVisualization.MyProcedures.CustomerTotalPurchases
{
    public class SpCustomerTotalPurchases
    {
        [Column("CustomerName")]
        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; }

        [Column("NumPurchases")]
        [Display(Name = "Number of Purchases")]
        public int NumPurchases { get; set; }

        [Column("SumOfPurchases")]
        [Display(Name = "Total Purchases")]
        public int TotalPurchases { get; set; }

    }
}
