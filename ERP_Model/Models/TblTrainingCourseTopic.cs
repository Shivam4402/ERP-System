using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTrainingCourseTopic
{
    public int CourseTopicId { get; set; }

    public int CourseId { get; set; }

    public int TopicId { get; set; }

    public int Flag { get; set; }

    public virtual TblTrainingCourse Course { get; set; } = null!;

    public virtual TblTrainingTopic Topic { get; set; } = null!;
}
