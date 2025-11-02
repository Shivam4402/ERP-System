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
    public class CenterService : ICenterService
    {
        private readonly ErpsystemDbContext _context;

        public CenterService(ErpsystemDbContext context)
        {
            _context = context;
        }

        public async Task<List<TblCenterDetail>> GetAllCentersAsync()
        {
            return await _context.TblCenterDetails
                                 .Where(c => c.Flag == 0) 
                                 .ToListAsync();
        }

        public async Task<TblCenterDetail?> GetCenterByIdAsync(int id)
        {
            return await _context.TblCenterDetails
                                 .FirstOrDefaultAsync(c => c.CenterId == id);
        }

        public async Task AddCenterAsync(TblCenterDetail center)
        {
            await _context.TblCenterDetails.AddAsync(center);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCenterAsync(TblCenterDetail center)
        {
            _context.TblCenterDetails.Update(center);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCenterAsync(int id)
        {
            var center = await _context.TblCenterDetails.FindAsync(id);
            if (center != null)
            {
                _context.TblCenterDetails.Remove(center);
                await _context.SaveChangesAsync();
            }
        }
    }
}
