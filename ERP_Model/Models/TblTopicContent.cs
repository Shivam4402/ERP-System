using System;
using System.Collections.Generic;

namespace ERP_Model.Models;

public partial class TblTopicContent
{
    public int ContentId { get; set; }

    public string ContentName { get; set; } = null!;

    public int TopicId { get; set; }

    public int Flag { get; set; }

    public virtual TblTrainingTopic Topic { get; set; } = null!;
}
