using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ILocationService
    {
        List<TblLocation> GetLocationsByCityId(int cityId);
        List<TblLocation> GetAllLocation();
        TblLocation GetLocationById(int id);
        void AddLocation(TblLocation location);
        void UpdateLocation(TblLocation location);
        void DeleteLocation(int id); // soft delete
    }
}
