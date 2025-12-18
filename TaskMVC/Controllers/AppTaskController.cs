using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskMVC.Context;
using TaskMVC.Models;
using TaskMVC.Models.Authintication;

namespace TaskMVC.Controllers
{
    [Authorize]
    public class AppTaskController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager; 

        public AppTaskController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            this._userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var userTodos = await _context.AppTasks
                .Include(t =>t.taskCategory)
                .Where(t => t.AppUserId == userId)
                .ToListAsync();
            return View(userTodos);
        }

        public async Task<IActionResult> Create(AppTask appTask)
        {
            if (ModelState.IsValid)
            {
                appTask.AppUserId = _userManager.GetUserId(User);
                _context.Add(appTask);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(appTask);
        }
    }
}
