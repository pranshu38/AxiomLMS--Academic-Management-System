using AxiomLMS.Data;
using AxiomLMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace AxiomLMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // --------------------------
        // LOGIN (GET)
        // --------------------------
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        // --------------------------
        // LOGIN (POST)
        // --------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var student = _context.Students
                .FirstOrDefault(s => s.StudentId == model.StudentId && s.Password == model.Password);

            if (student == null)
            {
                ModelState.AddModelError("", "Invalid Student ID or Password.");
                return View(model);
            }

            // SAVE LOGIN IN SESSION ✔
            HttpContext.Session.SetString("StudentId", student.StudentId);
            HttpContext.Session.SetString("StudentName", student.FullName);

            return RedirectToAction("Hub", "Selection");
        }

        // --------------------------
        // REGISTER (GET)
        // --------------------------
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // --------------------------
        // REGISTER (POST)
        // --------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var exists = _context.Students.FirstOrDefault(x => x.StudentId == model.StudentId);

            if (exists != null)
            {
                ModelState.AddModelError("", "This Student ID already exists.");
                return View(model);
            }

            var student = new Student
            {
                StudentId = model.StudentId,
                FullName = model.FullName,
                EmailId = model.EmailId,
                MobileNumber = model.MobileNumber,
                Password = model.Password,
                Status = 1
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            TempData["Success"] = "Registration successful! You can now log in.";
            return RedirectToAction("Login");
        }

        // --------------------------
        // LOGOUT
        // --------------------------
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
