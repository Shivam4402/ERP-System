using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP_Model.Models
{
    public class TopicModel
    {
        public int TopicId { get; set; }

        public string TopicName { get; set; } = null!;
        public bool IsSelected { get; set; }
    }
}
