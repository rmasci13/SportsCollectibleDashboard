using ProjectMasciRobert.Pages.Collectibles;
using ProjectMasciRobert.Pages.Customer;
using ProjectMasciRobert.Pages.Shop;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectMasciRobert.Pages.Transaction;

public partial class TblTransaction
{
    public int TransactionId { get; set; }

    [Display(Name = "Date of Sale")]
    public DateOnly TransactionDate { get; set; }

    [Display(Name = "Collectible ID")]
    public int? CollectibleId { get; set; }

    [Display(Name = "Shop ID")]
    public int? ShopId { get; set; }

    [Display(Name = "Customer ID")]
    public int? CustomerId { get; set; }

    public virtual TblCollectible? Collectible { get; set; }

    public virtual TblCustomer? Customer { get; set; }

    public virtual TblShop? Shop { get; set; }
}
