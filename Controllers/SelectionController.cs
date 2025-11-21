using AxiomLMS.Data;
using AxiomLMS.Models.Admin;   // IMPORTANT: add this
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AxiomLMS.Controllers
{
    public class SelectionController : Controller
    {
        private readonly AppDbContext _db;

        public SelectionController(AppDbContext db)
        {
            _db = db;
        }

        // /Selection/Hub
        public IActionResult Hub()
        {
            return View();
        }

        // /Selection/Department
        public async Task<IActionResult> Department()
        {
            var departments = await _db.Departments
                .OrderBy(d => d.DeptName)    // FIXED HERE
                .ToListAsync();

            return View(departments);
        }

        public IActionResult Program(int deptId)
        {
            var programs = _db.Programs
                .Where(p => p.DeptId == deptId)
                .OrderBy(p => p.ProgramName)
                .ToList();

            ViewBag.Department = _db.Departments.Find(deptId);
            return View(programs);
        }


        public IActionResult Branch(int progId)
        {
            var branches = _db.Branches
                .Where(b => b.ProgramId == progId)
                .OrderBy(b => b.BranchName)
                .ToList();

            ViewBag.Program = _db.Programs.Find(progId);

            return View(branches);
        }


        public IActionResult Year(int branchId)
        {
            ViewBag.Branch = _db.Branches.Find(branchId);
            return View(branchId);
        }


        public IActionResult Subject(int branchId, int yearId)
        {
            var subjects = _db.Subjects
                .Where(s => s.BranchId == branchId && s.YearId == yearId)
                .OrderBy(s => s.SubjectName)
                .ToList();

            ViewBag.Branch = _db.Branches.Find(branchId);
            ViewBag.Year = yearId;

            return View(subjects);
        }

        public IActionResult ResourceType(int deptId, int programId, int branchId, int yearId, int subId)
        {
            ViewBag.DepartmentId = deptId;
            ViewBag.ProgramId = programId;
            ViewBag.BranchId = branchId;
            ViewBag.YearId = yearId;

            var subject = _db.Subjects.FirstOrDefault(s => s.Id == subId);
            ViewBag.SubjectId = subId;
            ViewBag.SubjectName = subject?.SubjectName;

            return View();
        }


        public IActionResult Syllabus(int subId)
        {
            ViewBag.SubjectId = subId;
            return View();
        }
    }
}
