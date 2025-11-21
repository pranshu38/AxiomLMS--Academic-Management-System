using AxiomLMS.Data;
using AxiomLMS.Models.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AxiomLMS.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        // --------------------------------------------------------------------
        // LOGIN
        // --------------------------------------------------------------------
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string UserId, string Password)
        {
            var admin = _db.AdminUsers
                .FirstOrDefault(a => a.UserId == UserId && a.Password == Password);

            if (admin == null)
            {
                ViewBag.Error = "Invalid Admin ID or Password";
                return View();
            }

            HttpContext.Session.SetString("AdminId", admin.UserId);

            return RedirectToAction("Hub");
        }

        // --------------------------------------------------------------------
        // HUB PAGE (Library Hidden)
        // --------------------------------------------------------------------
        public IActionResult Hub()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");
            return View();
        }

        // --------------------------------------------------------------------
        // CLASS MANAGEMENT DASHBOARD (Academic Only)
        // --------------------------------------------------------------------
        public IActionResult ClassDashboard()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.TotalDept = _db.Departments.Count();
            ViewBag.TotalPrograms = _db.Programs.Count();
            ViewBag.TotalBranches = _db.Branches.Count();
            ViewBag.TotalSubjects = _db.Subjects.Count();

            return View();
        }

        // --------------------------------------------------------------------
        // HIDE LIBRARY COMPLETELY (Redirect to Dashboard)
        // --------------------------------------------------------------------
        public IActionResult Library()
        {
            return RedirectToAction("ClassDashboard"); // HIDDEN
        }

        public IActionResult LibraryDashboard()
        {
            return RedirectToAction("ClassDashboard"); // HIDDEN
        }

        // --------------------------------------------------------------------
        // DEPARTMENTS
        // --------------------------------------------------------------------
        public IActionResult ManageDepartments()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");
            var list = _db.Departments.OrderBy(d => d.DeptName).ToList();
            return View(list);
        }

        [HttpGet]
        public IActionResult AddDepartment()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");
            return View(new Department());
        }

        [HttpPost]
        public IActionResult AddDepartment(Department model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _db.Departments.Add(model);
            _db.SaveChanges();
            return RedirectToAction("ManageDepartments");
        }

        [HttpGet]
        public IActionResult EditDepartment(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var dept = _db.Departments.Find(id);
            if (dept == null) return NotFound();

            return View(dept);
        }

        [HttpPost]
        public IActionResult EditDepartment(Department model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _db.Departments.Update(model);
            _db.SaveChanges();
            return RedirectToAction("ManageDepartments");
        }

        public IActionResult DeleteDepartment(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var dept = _db.Departments.Find(id);
            if (dept == null) return NotFound();

            _db.Departments.Remove(dept);
            _db.SaveChanges();
            return RedirectToAction("ManageDepartments");
        }

        // --------------------------------------------------------------------
        // PROGRAMS
        // --------------------------------------------------------------------
        public IActionResult ManagePrograms()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.Departments = _db.Departments.ToList();
            return View(_db.Programs.ToList());
        }

        [HttpGet]
        public IActionResult AddProgram()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.Departments = _db.Departments.ToList();
            return View(new ProgramModel());
        }

        [HttpPost]
        public IActionResult AddProgram(ProgramModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = _db.Departments.ToList();
                return View(model);
            }

            _db.Programs.Add(model);
            _db.SaveChanges();
            return RedirectToAction("ManagePrograms");
        }

        [HttpGet]
        public IActionResult EditProgram(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var program = _db.Programs.Find(id);
            if (program == null) return NotFound();

            ViewBag.Departments = _db.Departments.ToList();
            return View(program);
        }

        [HttpPost]
        public IActionResult EditProgram(ProgramModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = _db.Departments.ToList();
                return View(model);
            }

            _db.Programs.Update(model);
            _db.SaveChanges();
            return RedirectToAction("ManagePrograms");
        }

        public IActionResult DeleteProgram(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var prog = _db.Programs.Find(id);
            if (prog == null) return NotFound();

            _db.Programs.Remove(prog);
            _db.SaveChanges();
            return RedirectToAction("ManagePrograms");
        }

        // --------------------------------------------------------------------
        // BRANCHES
        // --------------------------------------------------------------------
        public IActionResult ManageBranches()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.Programs = _db.Programs.ToList();
            return View(_db.Branches.OrderBy(b => b.BranchName).ToList());
        }

        [HttpGet]
        public IActionResult AddBranch()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.Programs = _db.Programs.ToList();
            return View(new Branch());
        }

        [HttpPost]
        public IActionResult AddBranch(Branch model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Programs = _db.Programs.ToList();
                return View(model);
            }

            _db.Branches.Add(model);
            _db.SaveChanges();
            return RedirectToAction("ManageBranches");
        }

        [HttpGet]
        public IActionResult EditBranch(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var branch = _db.Branches.Find(id);
            if (branch == null) return NotFound();

            ViewBag.Programs = _db.Programs.ToList();
            return View(branch);
        }

        [HttpPost]
        public IActionResult EditBranch(Branch model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Programs = _db.Programs.ToList();
                return View(model);
            }

            _db.Branches.Update(model);
            _db.SaveChanges();
            return RedirectToAction("ManageBranches");
        }

        public IActionResult DeleteBranch(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var branch = _db.Branches.Find(id);
            if (branch == null) return NotFound();

            _db.Branches.Remove(branch);
            _db.SaveChanges();
            return RedirectToAction("ManageBranches");
        }

        // --------------------------------------------------------------------
        // SUBJECTS
        // --------------------------------------------------------------------
        public IActionResult ManageSubjects()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.Branches = _db.Branches.ToList();
            return View(_db.Subjects.OrderBy(s => s.SubjectName).ToList());
        }

        [HttpGet]
        public IActionResult AddSubject()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.Branches = _db.Branches.ToList();
            return View(new Subject());
        }

        [HttpPost]
        public IActionResult AddSubject(Subject model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Branches = _db.Branches.ToList();
                return View(model);
            }

            _db.Subjects.Add(model);
            _db.SaveChanges();
            return RedirectToAction("ManageSubjects");
        }

        [HttpGet]
        public IActionResult EditSubject(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var subject = _db.Subjects.Find(id);
            if (subject == null) return NotFound();

            ViewBag.Branches = _db.Branches.ToList();
            return View(subject);
        }

        [HttpPost]
        public IActionResult EditSubject(Subject model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Branches = _db.Branches.ToList();
                return View(model);
            }

            _db.Subjects.Update(model);
            _db.SaveChanges();
            return RedirectToAction("ManageSubjects");
        }

        public IActionResult DeleteSubject(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var subject = _db.Subjects.Find(id);
            if (subject == null) return NotFound();

            _db.Subjects.Remove(subject);
            _db.SaveChanges();
            return RedirectToAction("ManageSubjects");
        }

        // --------------------------------------------------------------------
        // RESOURCES
        // --------------------------------------------------------------------
        public IActionResult ManageResources()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.Subjects = _db.Subjects.ToList();
            return View(_db.Resources.OrderByDescending(r => r.UploadDate).ToList());
        }

        [HttpGet]
        public IActionResult AddResource()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            ViewBag.Departments = _db.Departments.ToList();
            ViewBag.Subjects = _db.Subjects.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult AddResource(int SubjectId, IFormFile File)
        {
            if (SubjectId == 0)
            {
                ViewBag.Error = "Please select a subject.";
                ViewBag.Departments = _db.Departments.ToList();
                return View();
            }

            if (File == null || File.Length == 0)
            {
                ViewBag.Error = "Please select a file.";
                ViewBag.Departments = _db.Departments.ToList();
                return View();
            }

            // Save file
            string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(File.FileName);
            string filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                File.CopyTo(stream);
            }

            ResourceFile file = new ResourceFile
            {
                SubjectId = SubjectId,
                FileName = File.FileName,
                FileUrl = "/uploads/" + fileName,
                UploadDate = DateTime.Now
            };

            _db.Resources.Add(file);
            _db.SaveChanges();

            return RedirectToAction("ManageResources");
        }

        public IActionResult DeleteResource(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");

            var resource = _db.Resources.Find(id);
            if (resource == null) return NotFound();

            // Delete physical file
            var physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", resource.FileUrl.TrimStart('/'));
            if (System.IO.File.Exists(physicalPath))
                System.IO.File.Delete(physicalPath);

            _db.Resources.Remove(resource);
            _db.SaveChanges();

            return RedirectToAction("ManageResources");
        }

        // --------------------------------------------------------------------
        // API: Get Programs by Department
        // --------------------------------------------------------------------
        [HttpGet("/api/academic/programs/{deptId}")]
        public IActionResult GetPrograms(int deptId)
        {
            var list = _db.Programs.Where(p => p.DeptId == deptId).ToList();
            return Json(list);
        }

        // --------------------------------------------------------------------
        // API: Get Branches by Program
        // --------------------------------------------------------------------
        [HttpGet("/api/academic/branches/{progId}")]
        public IActionResult GetBranches(int progId)
        {
            var list = _db.Branches.Where(b => b.ProgramId == progId).ToList();
            return Json(list);
        }

        // --------------------------------------------------------------------
        // API: Get Subjects by Branch + Year
        // --------------------------------------------------------------------
        [HttpGet("/api/academic/subjects/{branchId}/{yearId}")]
        public IActionResult GetSubjects(int branchId, int yearId)
        {
            var list = _db.Subjects
                .Where(s => s.BranchId == branchId && s.Year == yearId)
                .ToList();

            return Json(list);
        }

        // --------------------------------------------------------------------
        // CHECK LOGIN
        // --------------------------------------------------------------------
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("AdminId") != null;
        }
    }
}
