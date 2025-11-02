using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface ITechnologyService
    {
        List<TblTechnology> GetAllTechnologies();
        TblTechnology GetTechnologyById(int id);
        void AddTechnology(TblTechnology technology);
        void UpdateTechnology(TblTechnology technology);
        void DeleteTechnology(int id); 
    }
}
