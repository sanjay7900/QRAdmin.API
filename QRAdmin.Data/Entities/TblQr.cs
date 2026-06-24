using System;
using System.Collections.Generic;

namespace QRAdmin.Data.Entities;

public partial class TblQr
{
    public long Id { get; set; }

    public Guid? ExternalRef { get; set; }

    public string SeatNo { get; set; } = null!;

    public string? QrimageUrl { get; set; }

    public long ShopId { get; set; }

    public bool? IsDeleted { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual TblShop Shop { get; set; } = null!;
}
