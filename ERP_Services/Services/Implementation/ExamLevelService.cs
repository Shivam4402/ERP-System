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
    public class ExamLevelService:IExamLevelService
    {
        private readonly ErpsystemDbContext _db;

        public ExamLevelService(ErpsystemDbContext db)
        {

            _db = db;
        }

        public List<TblExamLevel> GetAllExamLevels()
        {
            return _db.TblExamLevels.Where(l => l.Flag == 0).ToList();
        }

        public TblExamLevel GetExamLevelById(int id)
        {
            return _db.TblExamLevels.FirstOrDefault(l => l.LevelId == id && l.Flag == 0);
        }

        public void AddExamLevel(TblExamLevel level)
        {
            _db.TblExamLevels.Add(level);
            _db.SaveChanges();
        }

        public void UpdateExamLevel(TblExamLevel level)
        {
            _db.TblExamLevels.Update(level);
            _db.SaveChanges();
        }

        public void DeleteExamLevel(int id)
        {
            var level = _db.TblExamLevels.Find(id);
            if (level != null)
            {
                level.Flag = 1;
                _db.TblExamLevels.Update(level);
                _db.SaveChanges();
            }
        }
    }
}
