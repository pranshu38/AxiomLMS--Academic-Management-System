using AxiomLMS.Data;
using AxiomLMS.Models;
using AxiomLMS.Models.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class StudentController : Controller
{
    private readonly AppDbContext _context;

    public StudentController(AppDbContext context)
    {
        _context = context;
    }

    // ----------------------------
    // SESSION HELPERS
    // ----------------------------
    private string GetStudentId() =>
        HttpContext.Session.GetString("StudentId") ?? "";

    private bool IsLoggedIn() =>
        HttpContext.Session.GetString("StudentId") != null;


    // -------------------------------------------------------------
    // STUDENT DASHBOARD
    // -------------------------------------------------------------
    public IActionResult Dashboard()
    {
        if (!IsLoggedIn())
            return RedirectToAction("Login", "Account");

        string sid = GetStudentId();

        var issuedBooks = _context.IssuedBooks
            .Include(i => i.Book)
            .Where(i => i.StudentCode == sid)
            .OrderByDescending(i => i.IssueDate)
            .ToList();

        ViewBag.StudentName = HttpContext.Session.GetString("StudentName");
        ViewBag.TotalBooks = _context.Books.Count();
        ViewBag.TotalIssued = issuedBooks.Count;
        ViewBag.NotReturned = issuedBooks.Count(i => !i.IsReturned);

        return View(issuedBooks);
    }


    // -------------------------------------------------------------
    // ISSUED BOOKS
    // -------------------------------------------------------------
    public IActionResult IssuedBooks()
    {
        if (!IsLoggedIn())
            return RedirectToAction("Login", "Account");

        string sid = GetStudentId();

        var issued = _context.IssuedBooks
            .Include(i => i.Book)
            .Where(i => i.StudentCode == sid)
            .ToList();

        return View(issued);
    }



    // -------------------------------------------------------------
    // LISTED BOOKS (student side)
    // -------------------------------------------------------------
    public IActionResult ListedBooks()
    {
        var books = _context.Books.ToList();
        ViewBag.Authors = _context.Authors.ToList();

        return View(books);
    }


    // -------------------------------------------------------------
    // NEW DYNAMIC DOWNLOADS (ResourceMaster)
    // -------------------------------------------------------------
    public IActionResult Downloads(int deptId, int programId, int branchId, int yearId, int subjectId)
    {
        if (!IsLoggedIn())
            return RedirectToAction("Login", "Account");

        if (subjectId == 0)
            return RedirectToAction("Dashboard");

        var files = _context.ResourceMasters
            .Where(r =>
                r.DepartmentId == deptId &&
                r.ProgramId == programId &&
                r.BranchId == branchId &&
                r.YearId == yearId &&
                r.SubjectId == subjectId
            )
            .OrderByDescending(r => r.UploadedOn)
            .ToList();

        ViewBag.Subject = _context.Subjects.FirstOrDefault(s => s.Id == subjectId);

        return View(files);
    }


    // -------------------------------------------------------------
    // HANDLE FILE DOWNLOAD
    // -------------------------------------------------------------
    public IActionResult DownloadFile(string filePath)
    {
        if (!IsLoggedIn())
            return RedirectToAction("Login", "Account");

        if (string.IsNullOrEmpty(filePath))
            return NotFound();

        var fullPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            filePath.TrimStart('/')
        );

        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        return PhysicalFile(
            fullPath,
            "application/octet-stream",
            Path.GetFileName(fullPath)
        );
    }
}
