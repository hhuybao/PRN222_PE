using GroupProjectBusiness.Models;
using GroupProjectDataAccess.DAO;
using GroupProjectRepositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupProjectRepositories.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(UserDAO dao) : base(dao) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await ((UserDAO)_dao).GetByEmailAsync(email);
        }
        public async Task<User?> GetByEmailAndPassword(string email, string password)
        {
            return await ((UserDAO)_dao).GetByEmailAndPassword(email, password);
        }
    }
}
