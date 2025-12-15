using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectMasciRobert.Pages.DataVisualization.MyProcedures.AveragePriceBySport
{
    public class SpAveragePriceBySport
    {
        [Column("CollectibleType")]
        [Display(Name = "Collectible Type")]
        public string CollectibleType { get; set; }

        [Column("AvgPrice")]
        [Display(Name = "Average Price")]
        public int AvgPrice { get; set; }
    }
}
