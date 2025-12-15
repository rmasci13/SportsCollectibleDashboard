using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectMasciRobert.Pages.DataVisualization.MyViews;

public partial class VwRecentPurchase
{
    [Display(Name = "Transaction Date")]
    public DateOnly TransactionDate { get; set; }

    [Display(Name = "Player")]
    public string CollectiblePlayer { get; set; } = null!;

    [Display(Name = "Type")]
    public string CollectibleType { get; set; } = null!;
    
    [Display(Name = "Price")]
    public int? CollectiblePrice { get; set; }

    [Display(Name = "Buyer")]
    public string CustomerName { get; set; } = null!;

    [Display(Name = "Shop")]
    public string ShopName { get; set; }
}
