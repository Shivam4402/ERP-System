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
    public class EmployeeService : IEmployeeService
    {
        private readonly ErpsystemDbContext _context;

        public EmployeeService(ErpsystemDbContext context)
        {
            _context = context;
        }

        public async Task AddEmployeeAsync(TblEmployeeDetail employee)
        {
            await _context.TblEmployeeDetails.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEmployeeAsync(int id)
        {
            var employee = await _context.TblEmployeeDetails.FindAsync(id);
            if (employee != null)
            {
                _context.TblEmployeeDetails.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<TblEmployeeDetail>> GetAllEmployeesAsync()
        {
            return await _context.TblEmployeeDetails.ToListAsync();
        }

        public async Task<TblEmployeeDetail> GetEmployeeByIdentityIdAsync(int id)
        {
            return await _context.TblEmployeeDetails.FirstOrDefaultAsync(s => s.EmployeeId == id);
        }

        public async Task UpdateEmployeeAsync(TblEmployeeDetail employee)
        {
            _context.TblEmployeeDetails.Update(employee);
            await _context.SaveChangesAsync();
        }
    }
}
