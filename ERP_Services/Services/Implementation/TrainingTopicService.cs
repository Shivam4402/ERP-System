using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;
using ERP_Services.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace ERP_Services.Services.Implementation
{
    public class TrainingTopicService : ITrainningTopics
    {

        private readonly ErpsystemDbContext db;

        public TrainingTopicService(ErpsystemDbContext db)
        {
            this.db = db;
        }




        public void AddTopic(TblTrainingTopic topic)
        {
            db.TblTrainingTopics.Add(topic);
            db.SaveChanges();
           
        }

        public void DeleteTopic(int id)
        {

            var item= db.TblTrainingTopics.Find(id);
            if (item != null)
            {
                //item.Flag = 1; // Soft delete
                //db.TblTrainingTopics.Update(item);
                //db.SaveChanges();

                db.TblTrainingTopics.Remove(item); // Hard delete
                db.SaveChanges();
            }
        }

        public List<TblTrainingTopic> GetAllTopics()
        {
            return db.TblTrainingTopics.Where(x => x.Flag == 0).ToList();

        }

        //public TblTrainingTopic GetTopicById(int id)
        //{
        //    //return db.TblTrainingTopics.FirstOrDefault(x => x.TopicId == id && x.Flag == 0);
        //    return db.TblTrainingTopics.Find(id);


        //}

        public TblTrainingTopic GetTrainingTopicById(int id)
        {
            return db.TblTrainingTopics.Find(id);
        }

        public List<TblTopicContent> GetTrainingTopicContentById(int id)
        {
            return db.TblTopicContents.Where(x => x.TopicId == id).ToList();
        }

        public void UpdateTopic(TblTrainingTopic topic)
        {
            db.TblTrainingTopics.Update(topic);
            db.SaveChanges();
        }
    }
}
