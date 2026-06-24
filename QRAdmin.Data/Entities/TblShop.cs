using System;
using System.Collections.Generic;

namespace QRAdmin.Data.Entities;

public partial class TblShop
{
    public long Id { get; set; }

    public Guid? ExternalRef { get; set; }

    public string ShopName { get; set; } = null!;

    public string? ShopImageUrl { get; set; }

    public string? ShopDetails { get; set; }

    public long ParentUserId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual TblUser ParentUser { get; set; } = null!;

    public virtual ICollection<TblMenuItem> TblMenuItems { get; set; } = new List<TblMenuItem>();

    public virtual ICollection<TblOrder> TblOrders { get; set; } = new List<TblOrder>();

    public virtual ICollection<TblQr> TblQrs { get; set; } = new List<TblQr>();
}
