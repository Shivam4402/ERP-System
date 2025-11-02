using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblDesignation
{
    public int DesignationId { get; set; }

    public string DesignationName { get; set; } = null!;

    public int Flag { get; set; }

    public virtual ICollection<TblEmployeeDetail> TblEmployeeDetails { get; set; } = new List<TblEmployeeDetail>();
}
