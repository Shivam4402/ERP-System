using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTrainingCourseFee
{
    public int CourseFeeId { get; set; }

    public int CourseId { get; set; }

    public int FeeModeId { get; set; }

    public double? Amount { get; set; }

    public double? Tax { get; set; }

    public int Flag { get; set; }

    public virtual TblTrainingCourse Course { get; set; } = null!;

    public virtual TblFeeMode FeeMode { get; set; } = null!;

    public virtual ICollection<TblStudentRegistrationDetail> TblStudentRegistrationDetails { get; set; } = new List<TblStudentRegistrationDetail>();
}
