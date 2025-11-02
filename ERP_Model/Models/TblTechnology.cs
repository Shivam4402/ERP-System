using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTechnology
{
    public int TechnologyId { get; set; }

    public string TechnologyName { get; set; } = null!;

    public int Flag { get; set; }

    public virtual ICollection<TblTrainingCourse> TblTrainingCourses { get; set; } = new List<TblTrainingCourse>();
}
