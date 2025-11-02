using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ICityService
    {
        List<TblCity> GetCitiesByStateId(int stateId);
        List<TblCity> GetAllCities();
        TblCity GetCityById(int id);
        void AddCity(TblCity city);
        void UpdateCity(TblCity city);
        void DeleteCity(int id); // soft delete
    }
}
