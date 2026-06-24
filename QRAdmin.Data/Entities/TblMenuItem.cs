using System;
using System.Collections.Generic;

namespace QRAdmin.Data.Entities;

public partial class TblMenuItem
{
    public long Id { get; set; }

    public Guid? ExternalRef { get; set; }

    public string ItemName { get; set; } = null!;

    public int? ItemQuantity { get; set; }

    public decimal ItemPrice { get; set; }

    public string? ItemImageUrl { get; set; }

    public long ShopId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual TblShop Shop { get; set; } = null!;

    public virtual ICollection<TblOrder> TblOrders { get; set; } = new List<TblOrder>();
}
