using System;
using System.Collections.Generic;

namespace QRAdmin.Data.Entities;

public partial class TblOrder
{
    public long Id { get; set; }

    public Guid? ExternalRef { get; set; }

    public string SeatNo { get; set; } = null!;

    public long ShopId { get; set; }

    public long ItemId { get; set; }

    public int ItemQuantity { get; set; }

    public decimal Price { get; set; }

    public long OrderStatusId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual TblMenuItem Item { get; set; } = null!;

    public virtual TblOrderStatus OrderStatus { get; set; } = null!;

    public virtual TblShop Shop { get; set; } = null!;
}
