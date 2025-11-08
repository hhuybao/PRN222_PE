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
    public class ProjectService
        : GenericService<Project>, IProjectService
    {
        public ProjectService(IProjectRepository repo) : base(repo) { }
    }
    
}
