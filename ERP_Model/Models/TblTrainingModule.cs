using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTrainingModule
{
    public int ModuleId { get; set; }

    public string ModuleName { get; set; } = null!;

    public int Flag { get; set; }

    public virtual ICollection<TblTrainingCourseModule> TblTrainingCourseModules { get; set; } = new List<TblTrainingCourseModule>();

    public virtual ICollection<TblTrainingModuleTopic> TblTrainingModuleTopics { get; set; } = new List<TblTrainingModuleTopic>();
}
