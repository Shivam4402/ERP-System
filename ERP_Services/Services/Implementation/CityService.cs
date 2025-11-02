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
    public class CityService : ICityService
    {
        private readonly ErpsystemDbContext _db;

        public CityService(ErpsystemDbContext db)
        {

            _db = db;
        }
        public List<TblCity> GetAllCities()
        {
            return _db.TblCities.Where(s => s.Flag == 0).ToList();
        }

        public List<TblCity> GetCitiesByStateId(int stateId)
        {
            return _db.TblCities
                .Where(c => c.StateId == stateId && c.Flag == 0)
                .ToList();
        }

        public TblCity GetCityById(int id)
        {
            return _db.TblCities.FirstOrDefault(c => c.CityId == id && c.Flag == 0);
        }

        public void AddCity(TblCity city)
        {
            _db.TblCities.Add(city);
            _db.SaveChanges();
        }

        public void UpdateCity(TblCity city)
        {
            _db.TblCities.Update(city);
            _db.SaveChanges();
        }

        public void DeleteCity(int id)
        {
            var city = _db.TblCities.Find(id);
            if (city != null)
            {
                city.Flag = 1;
                _db.TblCities.Update(city);
                _db.SaveChanges();
            }
        }


    }
}
