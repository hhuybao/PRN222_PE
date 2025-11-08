using GroupProjectBusiness.Models;
using GroupProjectRepositories.Interfaces;
using GroupProjectServices.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupProjectServices.Services
{
    public class UserService : GenericService<User>, IUserService
    {
        public UserService(IUserRepository repo) : base(repo) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await ((IUserRepository)_repo).GetByEmailAsync(email);
        }
        public async Task<User?> GetByEmailAndPassword(string email, string password)
        {
            return await ((IUserRepository)_repo).GetByEmailAndPassword(email, password);
        }
    }

    }

