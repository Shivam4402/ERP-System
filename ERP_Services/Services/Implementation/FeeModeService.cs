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
    public class FeeModeService:IFeeModeService
    {
        private readonly ErpsystemDbContext _db;

        public FeeModeService(ErpsystemDbContext db)
        {

            _db = db;
        }


        public List<TblFeeMode> GetAllFeeModes()
        {
            return _db.TblFeeModes.Where(x => x.Flag == 0).ToList();
        }

        public TblFeeMode GetFeeModeById(int id)
        {
            return _db.TblFeeModes.FirstOrDefault(x => x.FeeModeId == id && x.Flag == 0);
        }

        public void AddFeeMode(TblFeeMode feeMode)
        {
            _db.TblFeeModes.Add(feeMode);
            _db.SaveChanges();
        }

        public void UpdateFeeMode(TblFeeMode feeMode)
        {
            _db.TblFeeModes.Update(feeMode);
            _db.SaveChanges();
        }

        public void DeleteFeeMode(int id)
        {
            var item = _db.TblFeeModes.Find(id);
            if (item != null)
            {
                item.Flag = 1;
                _db.TblFeeModes.Update(item);
                _db.SaveChanges();
            }
        }

    }
}
