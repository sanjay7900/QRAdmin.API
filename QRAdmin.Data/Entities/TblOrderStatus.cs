using System;
using System.Collections.Generic;

namespace QRAdmin.Data.Entities;

public partial class TblOrderStatus
{
    public long Id { get; set; }

    public Guid? ExternalRef { get; set; }

    public string OrderStatusName { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual ICollection<TblOrder> TblOrders { get; set; } = new List<TblOrder>();
}
