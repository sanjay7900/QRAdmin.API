using System;
using System.Collections.Generic;

namespace QRAdmin.Data.Entities;

public partial class TblUser
{
    public long Id { get; set; }

    public Guid? ExternalRef { get; set; }

    public string UserName { get; set; } = null!;

    public string MobileNo { get; set; } = null!;

    public DateOnly? Dob { get; set; }

    public long RoleId { get; set; }

    public long? ParentId { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public long? CreatedBy { get; set; }

    public long? UpdatedBy { get; set; }

    public virtual ICollection<TblUser> InverseParent { get; set; } = new List<TblUser>();

    public virtual TblUser? Parent { get; set; }

    public virtual TblRole Role { get; set; } = null!;

    public virtual ICollection<TblShop> TblShops { get; set; } = new List<TblShop>();
}
