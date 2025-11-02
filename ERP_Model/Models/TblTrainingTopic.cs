using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTrainingTopic
{
    public int TopicId { get; set; }

    public string TopicName { get; set; } = null!;

    public int Flag { get; set; }

    public virtual ICollection<TblTopicContent> TblTopicContents { get; set; } = new List<TblTopicContent>();

    public virtual ICollection<TblTrainingCourseTopic> TblTrainingCourseTopics { get; set; } = new List<TblTrainingCourseTopic>();

    public virtual ICollection<TblTrainingModuleTopic> TblTrainingModuleTopics { get; set; } = new List<TblTrainingModuleTopic>();
}
