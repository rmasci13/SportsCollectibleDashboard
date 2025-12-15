using ProjectMasciRobert.Pages.Transaction;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectMasciRobert.Pages.Shop;

public partial class TblShop
{
    public int ShopId { get; set; }

    [Display(Name = "Shop Name")]
    public string ShopName { get; set; } = null!;

    [Display(Name = "Address")]
    public string? ShopAddress { get; set; }

    [Display(Name = "City")]
    public string? ShopCity { get; set; }

    [Display(Name = "State")]
    public string? ShopState { get; set; }

    public virtual ICollection<TblTransaction> TblTransactions { get; set; } = new List<TblTransaction>();
}
