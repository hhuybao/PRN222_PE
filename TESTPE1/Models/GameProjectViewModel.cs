using GroupProjectBusiness.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Web.ViewModels
{
    public class GameProjectViewModel 
    {
        public Team? Team { get; set; }
        public IEnumerable<Project>? GameProjects { get; set; }
    }
}
