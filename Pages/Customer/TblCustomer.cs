using ProjectMasciRobert.Pages.Transaction;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProjectMasciRobert.Pages.Customer;

public partial class TblCustomer
{
    public int CustomerId { get; set; }

    [Display(Name = "Name")]
    public string CustomerName { get; set; } = null!;

    [Display(Name = "Address")]
    public string? CustomerAddress { get; set; }

    [Display(Name = "City")]
    public string? CustomerCity { get; set; }

    [Display(Name = "State")]
    public string? CustomerState { get; set; }

    public virtual ICollection<TblTransaction> TblTransactions { get; set; } = new List<TblTransaction>();
}
