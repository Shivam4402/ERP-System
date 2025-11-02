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
    public class SpecializationService : ISpecializationService
    {

        private readonly ErpsystemDbContext _db;

        public SpecializationService(ErpsystemDbContext db)
        {

            _db = db;
        }


        public void AddSpecialization(TblSpecialization specialization)
        {
            _db.TblSpecializations.Add(specialization);
            _db.SaveChanges();
        }

        public void DeleteSpecialization(int id)
        {
            var item =  _db.TblSpecializations.Find(id);
            if (item != null)
            {
                _db.TblSpecializations.Remove(item);
                _db.SaveChanges();
            }
        }

        public List<TblSpecialization> GetAllSpecializations()
        {
            return _db.TblSpecializations.Where(s => s.Flag == 0).ToList();
        }

        public TblSpecialization GetSpecializationById(int id)
        {
            return _db.TblSpecializations.FirstOrDefault(s => s.SpecializationId == id && s.Flag == 0);
        }

        public List<TblSpecialization> GetSpecializationsByQualificationId(int qualificationId)
        {
            return  _db.TblSpecializations
            .Where(s => s.QualificationId == qualificationId)
            .ToList();
        }

        public void UpdateSpecialization(TblSpecialization specialization)
        {
            _db.TblSpecializations.Update(specialization);
            _db.SaveChanges();
        }
    }
}
