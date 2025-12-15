using ProjectMasciRobert.Pages.Transaction;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace ProjectMasciRobert.Pages.Collectibles;

public partial class TblCollectible
{
    public int CollectibleId { get; set; }

    [Display(Name = "Player")]
    public string CollectiblePlayer { get; set; } = null!;

    [Display(Name = "Item Type")]
    public string CollectibleType { get; set; } = null!;

    [Display(Name = "Sport")]
    public string? CollectibleSport { get; set; }

    [Display(Name = "Price")]
    public int? CollectiblePrice { get; set; }

    public virtual ICollection<TblTransaction> TblTransactions { get; set; } = new List<TblTransaction>();
}
