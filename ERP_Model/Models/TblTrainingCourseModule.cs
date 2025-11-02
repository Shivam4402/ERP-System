using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTrainingCourseModule
{
    public int CourseModuleId { get; set; }

    public int CourseId { get; set; }

    public int ModuleId { get; set; }

    public int Flag { get; set; }

    public virtual TblTrainingCourse Course { get; set; } = null!;

    public virtual TblTrainingModule Module { get; set; } = null!;
}
