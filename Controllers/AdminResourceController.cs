using AxiomLMS.Data;
using AxiomLMS.Models.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AxiomLMS.Controllers
{
    public class AdminResourceController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public AdminResourceController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("AdminId") != null;
        }

        // ===============================
        // 1️⃣ Upload Resource (GET)
        // ===============================
        public IActionResult Upload()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Admin");

            ViewBag.Departments = _db.Departments.ToList();
            ViewBag.Programs = _db.Programs.ToList();
            ViewBag.Branches = _db.Branches.ToList();
            ViewBag.Subjects = _db.Subjects.ToList();

            return View();
        }

        // ===============================
        // 2️⃣ Upload Resource (POST)
        // ===============================
        [HttpPost]
        public async Task<IActionResult> Upload(ResourceMaster model, IFormFile file)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Admin");

            if (file == null || file.Length == 0)
            {
                ViewBag.Error = "Please select a file.";
                return View(model);
            }

            // Ensure uploads folder exists
            string uploadPath = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // Save file
            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Save DB record
            model.FileName = file.FileName;
            model.FilePath = "/uploads/" + fileName;
            model.UploadedOn = DateTime.Now;

            _db.ResourceMasters.Add(model);
            _db.SaveChanges();

            TempData["Success"] = "File uploaded successfully!";
            return RedirectToAction("Manage");
        }

        // ===============================
        // 3️⃣ Manage Resources
        // ===============================
        public IActionResult Manage()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Admin");

            var list = _db.ResourceMasters.ToList();

            ViewBag.Departments = _db.Departments.ToList();
            ViewBag.Programs = _db.Programs.ToList();
            ViewBag.Branches = _db.Branches.ToList();
            ViewBag.Subjects = _db.Subjects.ToList();

            return View(list);
        }

        // ===============================
        // 4️⃣ Delete Resource
        // ===============================
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Admin");

            var item = _db.ResourceMasters.Find(id);
            if (item == null)
                return NotFound();

            // Delete physical file
            string fullPath = Path.Combine(_env.WebRootPath, item.FilePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);

            // Delete DB record
            _db.ResourceMasters.Remove(item);
            _db.SaveChanges();

            return RedirectToAction("Manage");
        }

        // ===============================
        // 5️⃣ AJAX: Load Programs by Department
        // ===============================
        public JsonResult GetPrograms(int deptId)
        {
            var list = _db.Programs.Where(p => p.DeptId == deptId).ToList();
            return Json(list);
        }

        // ===============================
        // 6️⃣ AJAX: Load Branches by Program
        // ===============================
        public JsonResult GetBranches(int programId)
        {
            var list = _db.Branches.Where(b => b.ProgramId == programId).ToList();
            return Json(list);
        }

        // ===============================
        // 7️⃣ AJAX: Load Subjects by Branch
        // ===============================
        public JsonResult GetSubjects(int branchId)
        {
            var list = _db.Subjects.Where(s => s.BranchId == branchId).ToList();
            return Json(list);
        }
    }
}
