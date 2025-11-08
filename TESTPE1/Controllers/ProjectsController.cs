using GroupProjectBusiness;
using GroupProjectBusiness.Models;
using GroupProjectServices.Interfaces;
using GroupProjectServices.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TESTPE1.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // GET: Project
        //public async Task<IActionResult> Index()
        //{
        //    var projectContext = _projectService.Query(p => p.Team);
        //    return View(await projectContext.ToListAsync());
        //}

        //public async Task<IActionResult> Index(int teamId)
        //{
        //    var projectContext = _projectService
        //        .Find(p => p.TeamId == teamId)
        //        .Include(p => p.Team);
        //    ViewBag.TeamId = teamId;
        //    return View(await projectContext.ToListAsync());
        //}

        //public async Task<IActionResult> Index(int teamId , string? searchString)
        //{
        //    var query = _projectService
        //    .Find(p => p.TeamId == teamId);

        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        query = query.Where(p => p.Title.Contains(searchString));
        //    }

        //    var queryWithInclude = query.Include(p => p.Team);
        //    ViewBag.TeamId = teamId;
        //    ViewData["CurrentFilter"] = searchString;
        //    return View(await query.ToListAsync());
        //}


        public async Task<IActionResult> Index(int teamId, string? searchString, int page = 1, int pageSize = 1)
        {
            IQueryable<Project> query = _projectService
                .Find(p => p.TeamId == teamId)
                .Include(p => p.Team);

            // Lọc theo tên project
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.Title.Contains(searchString));
            }

            // Tổng số project
            int totalItems = await query.CountAsync();

            // Tính toán phân trang
            var projects = await query
                .OrderBy(p => p.Title)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Gửi dữ liệu sang View
            ViewBag.TeamId = teamId;
            ViewData["CurrentFilter"] = searchString;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(projects);
        }





        // GET: Project/Details/5
        public async Task<IActionResult> Details(int? id, int teamId)
        {
            ViewBag.TeamId = teamId;

            if (id == null)
            {
                return NotFound();
            }

            var project = await _projectService
                .Find(p => p.Id == id)
                .Include(p => p.Team)
                .FirstOrDefaultAsync();
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // GET: Project/Create
        public IActionResult Create(int teamId)
        {
            ViewBag.TeamId = teamId;
            return View();
        }

        // POST: Project/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Summary")] Project project, int teamId)
        {
            ViewBag.TeamId = teamId;

            if (project.Title == null)
            {
                return View(project);
            }

            project.TeamId = teamId;
            await _projectService.AddAsync(project);
            return RedirectToAction(nameof(Index), new { teamId = teamId });
        }

        // GET: Project/Edit/5
        public async Task<IActionResult> Edit(int? id, int teamId)
        {
            if (id == null)
            {
                return NotFound();
            }

            var project = await _projectService.GetByIdAsync(id.Value);
            if (project == null)
            {
                return NotFound();
            }
            ViewBag.TeamId = teamId;
            return View(project);
        }

        // POST: Project/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Title,Summary")] Project project, int teamId)
        {
            ViewBag.TeamId = teamId;

            if (project.Title == null)
            {
                return View(project);
            }

            var oldProject = await _projectService.GetByIdAsync(id);
            if (oldProject == null)
            {
                return NotFound();
            }
            oldProject.Title = project.Title;
            oldProject.Summary = project.Summary;
            await _projectService.UpdateAsync(oldProject);

            return RedirectToAction(nameof(Index), new { teamId = teamId });
        }

        // GET: Project/Delete/5
        public async Task<IActionResult> Delete(int? id, int teamId)
        {
            ViewBag.TeamId = teamId;

            var project = await _projectService
                .Find(p => p.Id == id)
                .Include(p => p.Team)
                .FirstOrDefaultAsync();
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        // POST: Project/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, int teamId)
        {
            ViewBag.TeamId = teamId;

            if (await _projectService.DeleteAsync(id))
                return RedirectToAction(nameof(Index), new { teamId = teamId });
            else
                return RedirectToAction(nameof(Delete), new { id = id, teamId = teamId });
        }

        private bool ProjectExists(int id)
        {
            return _projectService.Query().Any(e => e.Id == id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, int teamId)
        {
            ViewBag.TeamId = teamId;

            var oldProject = await _projectService.GetByIdAsync(id);
            if (oldProject == null)
            {
                return NotFound();
            }
            oldProject.IsApproved = !oldProject.IsApproved;
            await _projectService.UpdateAsync(oldProject);

            TempData["info"] = "Status changed";
            return RedirectToAction(nameof(Index), new { teamId = teamId });
        }
    }
}
