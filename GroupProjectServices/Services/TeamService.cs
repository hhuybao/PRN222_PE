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
    public class TeamService : GenericService<Team>, ITeamService
    {
        public TeamService(ITeamRepository repo) : base(repo) { }
    }
}
