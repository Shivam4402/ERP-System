using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTrainingModuleTopic
{
    public int ModuleTopicId { get; set; }

    public int ModuleId { get; set; }

    public int TopicId { get; set; }

    public int Flag { get; set; }

    public virtual TblTrainingModule Module { get; set; } = null!;

    public virtual TblTrainingTopic Topic { get; set; } = null!;
}
