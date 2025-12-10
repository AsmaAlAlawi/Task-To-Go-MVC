using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaskMVC.Context;
using TaskMVC.Models;

namespace TaskMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            //Eager Loading
            var tasks = _db.AppTasks.Include(w => w.taskCategory).ToList();
            return View(tasks);
        }

        public IActionResult Detail(int Id)
        {
            var todo = _db.AppTasks.Include(w => w.taskCategory).FirstOrDefault(t => t.Id == Id);
            return View(todo);
        }
        public IActionResult Create()
        {
            var cats = new SelectList(_db.TaskCategories, "Id", "Name");
            ViewBag.CategoriesList = cats;

            return View();
        }

        [HttpPost]
        public IActionResult Create(AppTask obj)
        {
            if (ModelState.IsValid)
            {
                _db.AppTasks.Add(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            var cats = new SelectList(_db.TaskCategories, "Id", "Name");
            ViewBag.CategoriesList = cats;

            return View(obj);
        }

        [HttpPost]
        public IActionResult Update(AppTask obj)
        {
            if (ModelState.IsValid)
            {
                _db.AppTasks.Update(obj);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            var cats = new SelectList(_db.TaskCategories, "Id", "Name");
            ViewBag.CategoriesList = cats;

            return View(obj);
        }
        public IActionResult Delete(int Id)
        {
            var todo = _db.AppTasks.Find(Id);
            _db.AppTasks.Remove(todo);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
