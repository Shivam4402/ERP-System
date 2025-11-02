using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ITrainningTopics
    {
        List<TblTrainingTopic> GetAllTopics();
        //TblTrainingTopic GetTopicById(int id);
        void AddTopic(TblTrainingTopic topic);
        void UpdateTopic(TblTrainingTopic topic);
        void DeleteTopic(int id);

        TblTrainingTopic GetTrainingTopicById(int id);

        List<TblTopicContent> GetTrainingTopicContentById(int id);

    }
}
