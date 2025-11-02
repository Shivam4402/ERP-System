using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblLeadSource
{
    public int SourceId { get; set; }

    public string SourceName { get; set; } = null!;

    public int Flag { get; set; }
}
