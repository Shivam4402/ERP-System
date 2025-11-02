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
    public class LeadSourceService:ILeadSourceService
    {
        private readonly ErpsystemDbContext _db;

        public LeadSourceService(ErpsystemDbContext db)
        {

            _db = db;
        }

        public List<TblLeadSource> GetAllLeadSources()
        {
            return _db.TblLeadSources.Where(x => x.Flag == 0).ToList();
        }

        public TblLeadSource GetLeadSourceById(int id)
        {
            return _db.TblLeadSources.FirstOrDefault(x => x.SourceId == id && x.Flag == 0);
        }

        public void AddLeadSource(TblLeadSource leadSource)
        {
            _db.TblLeadSources.Add(leadSource);
            _db.SaveChanges();
        }

        public void UpdateLeadSource(TblLeadSource leadSource)
        {
            _db.TblLeadSources.Update(leadSource);
            _db.SaveChanges();
        }

        public void DeleteLeadSource(int id)
        {
            var item = _db.TblLeadSources.Find(id);
            if (item != null)
            {
                item.Flag = 1;
                _db.TblLeadSources.Update(item);
                _db.SaveChanges();
            }
        }

    }
}
