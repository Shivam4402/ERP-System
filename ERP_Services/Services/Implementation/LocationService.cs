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
    public class LocationService : ILocationService
    {
        private readonly ErpsystemDbContext _db;

        public LocationService(ErpsystemDbContext db)
        {

            _db = db;
        }

        public List<TblLocation> GetAllLocation()
        {
            return _db.TblLocations.Where(s => s.Flag == 0).ToList();
        }

        public List<TblLocation> GetLocationsByCityId(int cityId)
        {
            return _db.TblLocations
                .Where(l => l.CityId == cityId && l.Flag == 0)
                .ToList();
        }

        public TblLocation GetLocationById(int id)
        {
            return _db.TblLocations.FirstOrDefault(l => l.LocationId == id && l.Flag == 0);
        }

        public void AddLocation(TblLocation location)
        {
            _db.TblLocations.Add(location);
            _db.SaveChanges();
        }

        public void UpdateLocation(TblLocation location)
        {
            _db.TblLocations.Update(location);
            _db.SaveChanges();
        }

        public void DeleteLocation(int id)
        {
            var location = _db.TblLocations.Find(id);
            if (location != null)
            {
                location.Flag = 1;
                _db.TblLocations.Update(location);
                _db.SaveChanges();
            }
        }


    }
}
