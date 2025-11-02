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
    public class TopicContentService : ITopicContentService
    {
        private readonly ErpsystemDbContext _db;

        public TopicContentService(ErpsystemDbContext db)
        {
            _db = db;
        }

        // ✅ Get all contents
        public List<TblTopicContent> GetAllContents()
        {
            return _db.TblTopicContents
                     .Where(x => x.Flag == 0)
                     .Include(x => x.Topic) // eager load topic for display
                     .ToList();
        }

        // ✅ Get single content by Id
        public TblTopicContent GetContentById(int id)
        {
            return _db.TblTopicContents
                     .Include(x => x.Topic)
                     .FirstOrDefault(x => x.ContentId == id && x.Flag == 0);
        }

        // ✅ Add new content
        public void AddContent(TblTopicContent content)
        {
            _db.TblTopicContents.Add(content);
            _db.SaveChanges();
        }

        // ✅ Update existing content
        public void UpdateContent(TblTopicContent content)
        {
            _db.TblTopicContents.Update(content);
            _db.SaveChanges();
        }

        // ✅ Delete (soft or hard)
        public void DeleteContent(int id)
        {
            var item = _db.TblTopicContents.Find(id);
            if (item != null)
            {
                // Soft delete
                // item.Flag = 1;
                // _db.TblTopicContents.Update(item);

                // Hard delete
                _db.TblTopicContents.Remove(item);

                _db.SaveChanges();
            }
        }

        // ✅ Get all topics (for dropdown)
        public List<TblTrainingTopic> GetAllTopics()
        {
            return _db.TblTrainingTopics.Where(x => x.Flag == 0).ToList();
        }
    }
}
