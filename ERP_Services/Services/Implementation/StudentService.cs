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
    public class StudentService : IStudentService
    {
        private readonly ErpsystemDbContext _context;

        public StudentService(ErpsystemDbContext context)
        {
            _context = context;
        }


        public async Task<List<TblStudentDetail>> GetAllStudentsAsync()
        {
            return await _context.TblStudentDetails.ToListAsync();
        }

        //public async Task<TblStudentDetail?> GetStudentByIdAsync(int id)
        //{
        //    return await _context.TblStudentDetails
        //                         .FirstOrDefaultAsync(s => s.StudentId == id);
        //}

        //public async TblStudentDetail GetStudentByIdentityIdAsync(string userId)
        //{
        //    return await _context.TblStudentDetails.FirstOrDefault(s=>s.Id == userId);
        //}

        public async Task AddStudentAsync(TblStudentDetail student)
        {
            await _context.TblStudentDetails.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStudentAsync(TblStudentDetail student)
        {
            _context.TblStudentDetails.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _context.TblStudentDetails.FindAsync(id);
            if (student != null)
            {
                _context.TblStudentDetails.Remove(student);
                await _context.SaveChangesAsync();
            }
        }





        public async Task<TblStudentDetail?> GetStudentByIdentityIdAsync(string userId)
        {
            return await _context.TblStudentDetails.FirstOrDefaultAsync(e => e.Id == userId);
        }
    }
}
