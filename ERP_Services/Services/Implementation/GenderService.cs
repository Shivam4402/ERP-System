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
    public class GenderService:IGenderService
    {
        private readonly ErpsystemDbContext _db;

        public GenderService(ErpsystemDbContext db)
        {

            _db = db;
        }

        public List<TblGender> GetAllGenders()
        {
            return _db.TblGenders.Where(g => g.Flag == 0).ToList();
        }

        public TblGender GetGenderById(int id)
        {
            return _db.TblGenders.FirstOrDefault(g => g.GenderId == id && g.Flag == 0);
        }

        public void AddGender(TblGender gender)
        {
            _db.TblGenders.Add(gender);
            _db.SaveChanges();
        }

        public void UpdateGender(TblGender gender)
        {
            _db.TblGenders.Update(gender);
            _db.SaveChanges();
        }

        public void DeleteGender(int id)
        {
            var gender = _db.TblGenders.Find(id);
            if (gender != null)
            {
                gender.Flag = 1;
                _db.TblGenders.Update(gender);
                _db.SaveChanges();
            }
        }
    }
}
