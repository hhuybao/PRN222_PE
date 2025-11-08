using DataAcess.DAOs;
using GroupProjectBusiness;
using GroupProjectBusiness.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupProjectDataAccess.DAO
{
    public class UserDAO : GenericDAO<User>
    {
        public UserDAO(Testpe1Context context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<User?> GetByEmailAndPassword(string email, string password)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
        }
    }
}
