using AxiomLMS.Data;
using AxiomLMS.Models.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AxiomLMS.Controllers
{
    public class StudentResourceController : Controller
    {
        private readonly AppDbContext _db;

        public StudentResourceController(AppDbContext db)
        {
            _db = db;
        }

        // ============================
        // 1️⃣ FILTER PAGE (GET)
        // ============================
        public IActionResult Filter()
        {
            ViewBag.Departments = _db.Departments.ToList();
            return View();
        }

        // ============================
        // 2️⃣ GET PROGRAMS (AJAX)
        // ============================
        public JsonResult GetPrograms(int deptId)
        {
            var list = _db.Programs.Where(p => p.DeptId == deptId).ToList();
            return Json(list);
        }

        // ============================
        // 3️⃣ GET BRANCHES (AJAX)
        // ============================
        public JsonResult GetBranches(int programId)
        {
            var list = _db.Branches.Where(b => b.ProgramId == programId).ToList();
            return Json(list);
        }

        // ============================
        // 4️⃣ GET SUBJECTS (AJAX)
        // ============================
        public JsonResult GetSubjects(int branchId)
        {
            var list = _db.Subjects.Where(s => s.BranchId == branchId).ToList();
            return Json(list);
        }

        // ============================
        // 5️⃣ SHOW FILES AFTER FILTER
        // ============================
        public IActionResult Downloads(int deptId, int programId, int branchId, int yearId, int subjectId, string type)
        {
            var files = _db.ResourceMasters
                .Where(r =>
                    r.DepartmentId == deptId &&
                    r.ProgramId == programId &&
                    r.BranchId == branchId &&
                    r.YearId == yearId &&
                    r.SubjectId == subjectId &&
                    r.ResourceType == type
                )
                .ToList();

            return View(files);
        }

        // ============================
        // 6️⃣ DOWNLOAD FILE
        // ============================
        public IActionResult DownloadFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return NotFound();

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.TrimStart('/'));

            var fileName = Path.GetFileName(fullPath);
            var mimeType = "application/octet-stream";

            return PhysicalFile(fullPath, mimeType, fileName);
        }
    }
}
