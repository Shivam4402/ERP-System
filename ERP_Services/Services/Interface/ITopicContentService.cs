using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ITopicContentService
    {
        List<TblTopicContent> GetAllContents();
        TblTopicContent GetContentById(int id);
        void AddContent(TblTopicContent content);
        void UpdateContent(TblTopicContent content);
        void DeleteContent(int id);

        List<TblTrainingTopic> GetAllTopics(); // for dropdown (foreign key)
    }
}
