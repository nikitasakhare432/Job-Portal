using Microsoft.AspNetCore.Mvc;
using JobPortalSystem.Data;
using JobPortalSystem.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;

namespace JobPortalSystem.Controllers
{
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // APPLY GET
        public IActionResult Apply(int id)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Login", "Account");

            ViewBag.JobId = id;
            return View();
        }

        // APPLY POST
        [HttpPost]
        public IActionResult Apply(int jobId, IFormFile resume)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");

            if (userIdStr == null)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);

            string fileName = resume.FileName;
            string path = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot/resumes", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                resume.CopyTo(stream);
            }

            var app = new Application
            {
                UserId = userId,
                JobId = jobId,
                ResumePath = fileName
            };

            _context.Applications.Add(app);
            _context.SaveChanges();

            return RedirectToAction("MyApplications");
        }

        // USER APPLICATIONS (FIXED)
        public IActionResult MyApplications()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Account");

            var applications = _context.Applications
                .Where(x => x.UserId == userId)
                .ToList();

            return View(applications);
        }

        // ADMIN ONLY
        public IActionResult AllApplications()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Account");

            var apps = _context.Applications.ToList();

            return View(apps);
        }
    }
}