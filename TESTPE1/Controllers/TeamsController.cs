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
using System.Drawing.Printing;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace TESTPE1.Controllers
{
    public class TeamsController : Controller
    {
        private readonly ITeamService _teamService;
        private readonly IUserService _userService;

        public TeamsController(ITeamService teamService, IUserService userService)
        {
            _teamService = teamService;
            _userService = userService;
        }

        // GET: Teams
        //public async Task<IActionResult> Index()
        //{
        //    var teams = await _teamService.Query(t => t.Leader).ToListAsync();
        //    return View(teams);
        //}

        // GET: Team
        [Authorize]
        public IActionResult Index()
        {
            if (User.IsInRole("Student"))
            {
                return RedirectToAction(nameof(StudentIndex));
            }
            else if (User.IsInRole("Lecturer"))
            {
                return RedirectToAction(nameof(LecturerIndex));
            }
            else
            {
                // Nếu role không hợp lệ hoặc user không có role xác định
                return RedirectToAction("AccessDenied", "Account"); // hoặc RedirectToAction("AccessDenied", "Account")
            }
        }

        // GET: Team
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> StudentIndex()
        {
            var usereEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            var user = await _userService.GetByEmailAsync(usereEmail);
            if (user != null)
            {
                var userTeams = await _teamService.Find(t => t.LeaderId == user.Id).ToListAsync();
                return View(userTeams);
            }
            else
            {
                return NotFound();
            }
        }


        // GET: Team

        //[Authorize(Roles = "Lecturer")]
        //public async Task<IActionResult> LecturerIndex()
        //{
        //    var teams = await _teamService.Query(t => t.Leader).ToListAsync();
        //    return View(teams);
        //}

        ///search team
        //[Authorize(Roles = "Lecturer")]
        //public async Task<IActionResult> LecturerIndex(string? searchString)
        //{
        //    var query = _teamService.Query(t => t.Leader);

        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        query = query.Where(t => t.TeamName.Contains(searchString));
        //    }

        //    var teams = await query.ToListAsync();

        //    ViewData["CurrentFilter"] = searchString; // để giữ lại giá trị trong ô search

        //    return View(teams);
        //}
        ///search team
        [Authorize(Roles = "Lecturer")]
        public async Task<IActionResult> LecturerIndex(string? searchString,int page = 1, int pageSize = 1)
        {
            var query = _teamService.Query(t => t.Leader);

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(t => t.TeamName.Contains(searchString));
            }
            // Tổng số project
            int totalItems = await query.CountAsync();

            // Tính toán phân trang
            var teams = await query
                .OrderBy(p => p.TeamName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize).ToListAsync();

            ViewData["CurrentFilter"] = searchString; // để giữ lại giá trị trong ô search
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(teams);
        }

      



        // GET: Teams/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _teamService.GetByIdAsync(id.Value);
            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        // GET: Teams/Create
        [Authorize(Roles = "Student")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Teams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TeamName,Description,LeaderId")] Team team)
        {
            var usereEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _userService.GetByEmailAsync(usereEmail);
            if (team.TeamName == null)
            {
                return View();
            }


            if (user != null)
            {
                team.LeaderId = user.Id;
                await _teamService.AddAsync(team);
                return RedirectToAction(nameof(Index));
            }

            return View(team);
        }


        // GET: Teams/Edit/5
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _teamService.GetByIdAsync(id.Value);
            if (team == null)
            {
                return NotFound();
            }
            return View(team);
        }

        // POST: Teams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TeamName,Description,LeaderId")] Team team)
        {
            if (team.TeamName == null)
            {
                return View(team);
            }

            var oldTeam = await _teamService.GetByIdAsync(id);

            if (oldTeam == null)
            {
                return View(team);
            }

            else
            {
                oldTeam.TeamName = team.TeamName;
                oldTeam.Description = team.Description;
                await _teamService.UpdateAsync(oldTeam);
                return RedirectToAction(nameof(Index));
            }



        }



        // GET: Teams/Delete/5
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _teamService.DeleteAsync(id.Value);
            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        // POST: Teams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (await _teamService.DeleteAsync(id))
                return RedirectToAction(nameof(Index));
            else
                return RedirectToAction(nameof(Delete), new { id = id });
        }
    } 
}
