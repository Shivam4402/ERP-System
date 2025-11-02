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
    public class QualificationService : IQualificationService
    {
        private readonly ErpsystemDbContext _db;

        public QualificationService(ErpsystemDbContext db)
        {
            
            _db = db;
        }
        public void AddQualification(TblQualification qualification)
        {
            _db.TblQualifications.Add(qualification);
            _db.SaveChanges();
        }

        public void DeleteQualification(int id)
        {
            var item =  _db.TblQualifications.Find(id);
            if (item != null)
            {
                item.Flag = 1; 
                _db.TblQualifications.Update(item);
                _db.SaveChanges();
            }
        }

        public List<TblQualification> GetAllQualifications()
        {
            return _db.TblQualifications.Where(s => s.Flag == 0).ToList();
        }

        public TblQualification GetQualificationById(int id)
        {
            return _db.TblQualifications.FirstOrDefault(s => s.QualificationId == id && s.Flag == 0);
        }

        public void UpdateQualification(TblQualification qualification)
        {
            _db.TblQualifications.Update(qualification);
            _db.SaveChanges();
        }
    }
}
