using System;
using System.Collections.Generic;

namespace QRAdmin.Data.Entities;

public partial class TblRole
{
    public long Id { get; set; }

    public Guid? ExternalRef { get; set; }

    public string RoleName { get; set; } = null!;

    public bool? IsActive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual ICollection<TblUser> TblUsers { get; set; } = new List<TblUser>();
}
