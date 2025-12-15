using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectMasciRobert.Pages.DataVisualization.MyProcedures.NumShopSales
{
    public class SpNumShopSale
    {
        [Column("ShopName")]
        [Display(Name = "Shop Name")]
        public string ShopName { get; set; }

        [Column("NumSales")]
        [Display(Name = "Number of Sales")]
        public int NumSales { get; set; }
    }
}
