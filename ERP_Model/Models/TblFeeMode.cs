using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblFeeMode
{
    public int FeeModeId { get; set; }

    public string FeeModeName { get; set; } = null!;

    public int Flag { get; set; }

    public virtual ICollection<TblTrainingCourseFee> TblTrainingCourseFees { get; set; } = new List<TblTrainingCourseFee>();
}
