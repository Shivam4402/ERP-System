using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface IStateService
    {
        List<TblState> GetAllStates();
        TblState GetStateById(int id);
        void AddState(TblState state);
        void UpdateState(TblState state);
        void DeleteState(int id); 
    }
}
