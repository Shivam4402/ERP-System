using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblExamLevel
{
    public int LevelId { get; set; }

    public string LevelName { get; set; } = null!;

    public int Flag { get; set; }
}
