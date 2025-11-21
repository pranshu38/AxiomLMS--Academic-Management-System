using AxiomLMS.Models;
using AxiomLMS.Models.Admin;
using Microsoft.EntityFrameworkCore;

namespace AxiomLMS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ================== DB TABLES ==================
        public DbSet<Student> Students { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }

        public DbSet<ResourceMaster> ResourceMasters { get; set; }


        // ===== LIBRARY TABLES =====
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<IssuedBook> IssuedBooks { get; set; }

        // ===== CLASS MANAGEMENT TABLES =====
        public DbSet<Department> Departments { get; set; }
        public DbSet<ProgramModel> Programs { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<ResourceFile> Resources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================= ADMIN SEED =================
            modelBuilder.Entity<AdminUser>().HasData(
                new AdminUser
                {
                    Id = 1,
                    UserId = "admin",
                    Password = "123456" // Make plain now; later we’ll hash
                }
            );

            // ================= AUTHORS =================
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, AuthorName = "Anuj kumar" },
                new Author { Id = 2, AuthorName = "Chetan Bhagatt" },
                new Author { Id = 3, AuthorName = "Anita Desai" },
                new Author { Id = 4, AuthorName = "HC Verma" },
                new Author { Id = 5, AuthorName = "R.D. Sharma" },
                new Author { Id = 10, AuthorName = "Dr. Andy Williams" },
                new Author { Id = 11, AuthorName = "Kyle Hill" },
                new Author { Id = 12, AuthorName = "Robert T. Kiyosak" },
                new Author { Id = 13, AuthorName = "Kelly Barnhill" },
                new Author { Id = 14, AuthorName = "Herbert Schildt" },
                new Author { Id = 16, AuthorName = "Tiffany Timbers" }
            );

            // ================= CATEGORIES =================
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 4, CategoryName = "Romantic", Status = 1 },
                new Category { Id = 5, CategoryName = "Technology", Status = 1 },
                new Category { Id = 6, CategoryName = "Science", Status = 1 },
                new Category { Id = 7, CategoryName = "Management", Status = 1 },
                new Category { Id = 8, CategoryName = "General", Status = 1 },
                new Category { Id = 9, CategoryName = "Programming", Status = 1 }
            );

            // ================= STUDENTS =================
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, StudentId = "SID002", FullName = "Anuj Kumar", EmailId = "anujk@gmail.com", MobileNumber = "9865472555", Password = "123456", Status = 1 },
                new Student { Id = 2, StudentId = "SID005", FullName = "sdfsd", EmailId = "csfsd@dfsfks.com", MobileNumber = "8569710025", Password = "123456", Status = 1 },
                new Student { Id = 3, StudentId = "SID009", FullName = "test", EmailId = "test@gmail.com", MobileNumber = "2359874527", Password = "123456", Status = 1 },
                new Student { Id = 4, StudentId = "SID010", FullName = "Amit", EmailId = "amit@gmail.com", MobileNumber = "8585856224", Password = "123456", Status = 1 }
            );

            // ================= BOOKS =================
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, BookName = "PHP And MySql programming", CatId = 5, AuthorId = 1, ISBNNumber = "222333", BookPrice = 20, BookImage = "1efecc0.jpg", BookQty = 10 },
                new Book { Id = 3, BookName = "physics", CatId = 6, AuthorId = 4, ISBNNumber = "1111", BookPrice = 15, BookImage = "dd8267.jpg", BookQty = 10 },
                new Book { Id = 5, BookName = "Murach's MySQL", CatId = 5, AuthorId = 1, ISBNNumber = "9350237695", BookPrice = 455, BookImage = "5939d6.jpg", BookQty = 20 },
                new Book { Id = 6, BookName = "WordPress for Beginners 2022", CatId = 5, AuthorId = 10, ISBNNumber = "B019MO3WCM", BookPrice = 100, BookImage = "144ab7.jpg", BookQty = 15 },
                new Book { Id = 7, BookName = "WordPress Mastery Guide", CatId = 5, AuthorId = 11, ISBNNumber = "B09NKWH7NP", BookPrice = 53, BookImage = "90083a.jpg", BookQty = 14 },
                new Book { Id = 8, BookName = "Rich Dad Poor Dad", CatId = 8, AuthorId = 12, ISBNNumber = "B07C7M8SX9", BookPrice = 120, BookImage = "52411b.jpg", BookQty = 5 },
                new Book { Id = 9, BookName = "The Girl Who Drank the Moon", CatId = 8, AuthorId = 13, ISBNNumber = "1848126476", BookPrice = 200, BookImage = "f05cd1.jpg", BookQty = 1 },
                new Book { Id = 10, BookName = "C++ The Complete Reference", CatId = 5, AuthorId = 14, ISBNNumber = "007053246X", BookPrice = 142, BookImage = "36af5d.jpg", BookQty = 2 },
                new Book { Id = 11, BookName = "ASP.NET Core 5 for Beginners", CatId = 9, AuthorId = 11, ISBNNumber = "GBSJ36344563", BookPrice = 422, BookImage = "b1b678.jpg", BookQty = 5 },
                new Book { Id = 12, BookName = "Python Packages", CatId = 9, AuthorId = 16, ISBNNumber = "0367687771", BookPrice = 3034, BookImage = "ba7196.jpg", BookQty = 25 }
            );

            // ================= ISSUED BOOKS =================
            modelBuilder.Entity<IssuedBook>().HasData(
                new IssuedBook
                {
                    Id = 1,
                    BookId = 1,
                    StudentCode = "SID002",
                    IssueDate = new DateTime(2025, 1, 13, 11, 12, 40),
                    IsReturned = false
                },
                new IssuedBook
                {
                    Id = 2,
                    BookId = 7,
                    StudentCode = "SID010",
                    IssueDate = new DateTime(2025, 1, 14, 5, 55, 25),
                    IsReturned = false
                },
                new IssuedBook
                {
                    Id = 3,
                    BookId = 1,
                    StudentCode = "SID010",
                    IssueDate = new DateTime(2025, 1, 14, 5, 55, 39),
                    IsReturned = false
                }
            );
        }
    }
}
