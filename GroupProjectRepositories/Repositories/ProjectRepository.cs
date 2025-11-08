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
    public class ProjectRepository : GenericRepository<Project>, IProjectRepository
    {
        public ProjectRepository(ProjectDAO dao) : base(dao) { }
    }
}
