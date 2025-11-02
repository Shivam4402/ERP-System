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
    public class DesignationService:IDesignationService
    {
        private readonly ErpsystemDbContext _db;

        public DesignationService(ErpsystemDbContext db)
        {

            _db = db;
        }

        public List<TblDesignation> GetAllDesignations()
        {
            return _db.TblDesignations.Where(d => d.Flag == 0).ToList();
        }

        public TblDesignation GetDesignationById(int id)
        {
            return _db.TblDesignations.FirstOrDefault(d => d.DesignationId == id && d.Flag==0);
        }

        public void AddDesignation(TblDesignation designation)
        {
            _db.TblDesignations.Add(designation);
            _db.SaveChanges();
        }

        public void UpdateDesignation(TblDesignation designation)
        {
            _db.TblDesignations.Update(designation);
            _db.SaveChanges();
        }

        public void DeleteDesignation(int id)
        {
            var designation = _db.TblDesignations.Find(id);
            if (designation != null)
            {
                designation.Flag = 1;
                _db.TblDesignations.Update(designation);
                _db.SaveChanges();
            }
        }
    }
}
