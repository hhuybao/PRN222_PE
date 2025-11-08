using DataAcess.DAOs;
using GroupProjectBusiness;
using GroupProjectBusiness.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroupProjectDataAccess.DAO
{
    public class ProjectDAO : GenericDAO<Project>
    {
        public ProjectDAO(Testpe1Context context) : base(context) { }

    }
}
