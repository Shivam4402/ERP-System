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
    public class StateService : IStateService
    {
        private readonly ErpsystemDbContext _db;

        public StateService(ErpsystemDbContext db)
        {

            _db = db;
        }
        public List<TblState> GetAllStates()
        {
            return _db.TblStates.Where(s => s.Flag == 0).ToList();
        }

        public TblState GetStateById(int id)
        {
            return _db.TblStates.FirstOrDefault(s => s.StateId == id && s.Flag == 0);
        }

        public void AddState(TblState state)
        {
            _db.TblStates.Add(state);
            _db.SaveChanges();
        }

        public void UpdateState(TblState state)
        {
            _db.TblStates.Update(state);
            _db.SaveChanges();
        }

        public void DeleteState(int id)
        {
            var state = _db.TblStates.Find(id);
            if (state != null)
            {
                state.Flag = 1;
                _db.TblStates.Update(state);
                _db.SaveChanges();
            }
        }

    }
}
