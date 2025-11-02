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
    public class TechnologyService:ITechnologyService
    {
        private readonly ErpsystemDbContext _db;

        public TechnologyService(ErpsystemDbContext db)
        {

            _db = db;
        }

        public List<TblTechnology> GetAllTechnologies()
        {
            return _db.TblTechnologies.Where(x => x.Flag == 0).ToList();
        }

        public TblTechnology GetTechnologyById(int id)
        {
            return _db.TblTechnologies.FirstOrDefault(x => x.TechnologyId == id && x.Flag == 0);
            //return _db.TblTechnologies.Find(id);
        }

        public void AddTechnology(TblTechnology technology)
        {
            _db.TblTechnologies.Add(technology);
            _db.SaveChanges();
        }

        public void UpdateTechnology(TblTechnology technology)
        {
            _db.TblTechnologies.Update(technology);
            _db.SaveChanges();
        }

        public void DeleteTechnology(int id)
        {
            var item = _db.TblTechnologies.Find(id);
            if (item != null)
            {
                item.Flag = 1;
                _db.TblTechnologies.Update(item);
                _db.SaveChanges();
            }
        }

    }
}
