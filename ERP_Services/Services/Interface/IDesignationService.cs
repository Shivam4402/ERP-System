using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP_Model.Models;

namespace ERP_Services.Services.Interface
{
    public interface IDesignationService
    {
        List<TblDesignation> GetAllDesignations();
        TblDesignation GetDesignationById(int id);
        void AddDesignation(TblDesignation designation);
        void UpdateDesignation(TblDesignation designation);
        void DeleteDesignation(int id); 
    }
}
