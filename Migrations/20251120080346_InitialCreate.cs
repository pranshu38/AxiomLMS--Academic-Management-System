using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AxiomLMS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdminEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CatId = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    ISBNNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BookPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BookImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsIssued = table.Column<int>(type: "int", nullable: true),
                    RegDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BookQty = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: true),
                    RegDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdationDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IssuedBooks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    StudentCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsReturned = table.Column<bool>(type: "bit", nullable: false),
                    FineInr = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssuedBooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IssuedBooks_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "AdminEmail", "FullName", "Password", "UpdationDate", "UserName" },
                values: new object[] { 1, "admin@gmail.com", "Anuj Kumar", "f925916e2754e5e03f75dd58a5733251", new DateTime(2025, 11, 20, 13, 33, 46, 559, DateTimeKind.Local).AddTicks(7173), "admin" });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "AuthorName", "CreationDate", "UpdationDate" },
                values: new object[,]
                {
                    { 1, "Anuj kumar", null, null },
                    { 2, "Chetan Bhagatt", null, null },
                    { 3, "Anita Desai", null, null },
                    { 4, "HC Verma", null, null },
                    { 5, "R.D. Sharma", null, null },
                    { 10, "Dr. Andy Williams", null, null },
                    { 11, "Kyle Hill", null, null },
                    { 12, "Robert T. Kiyosak", null, null },
                    { 13, "Kelly Barnhill", null, null },
                    { 14, "Herbert Schildt", null, null },
                    { 16, "Tiffany Timbers", null, null }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "BookImage", "BookName", "BookPrice", "BookQty", "CatId", "ISBNNumber", "IsIssued", "RegDate", "UpdationDate" },
                values: new object[,]
                {
                    { 1, 1, "1efecc0.jpg", "PHP And MySql programming", 20m, 10, 5, "222333", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 3, 4, "dd8267.jpg", "physics", 15m, 10, 6, "1111", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 5, 1, "5939d6.jpg", "Murach's MySQL", 455m, 20, 5, "9350237695", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 6, 10, "144ab7.jpg", "WordPress for Beginners 2022", 100m, 15, 5, "B019MO3WCM", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 7, 11, "90083a.jpg", "WordPress Mastery Guide", 53m, 14, 5, "B09NKWH7NP", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 8, 12, "52411b.jpg", "Rich Dad Poor Dad", 120m, 5, 8, "B07C7M8SX9", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 9, 13, "f05cd1.jpg", "The Girl Who Drank the Moon", 200m, 1, 8, "1848126476", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 10, 14, "36af5d.jpg", "C++ The Complete Reference", 142m, 2, 5, "007053246X", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 11, 11, "b1b678.jpg", "ASP.NET Core 5 for Beginners", 422m, 5, 9, "GBSJ36344563", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 12, 16, "ba7196.jpg", "Python Packages", 3034m, 25, 9, "0367687771", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CategoryName", "CreationDate", "Status", "UpdationDate" },
                values: new object[,]
                {
                    { 4, "Romantic", null, 1, null },
                    { 5, "Technology", null, 1, null },
                    { 6, "Science", null, 1, null },
                    { 7, "Management", null, 1, null },
                    { 8, "General", null, 1, null },
                    { 9, "Programming", null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "EmailId", "FullName", "MobileNumber", "Password", "RegDate", "Status", "StudentId", "UpdationDate" },
                values: new object[,]
                {
                    { 1, "anujk@gmail.com", "Anuj kumar", "9865472555", "f925916e2754e5e03f75dd58a5733251", null, 1, "SID002", null },
                    { 4, "csfsd@dfsfks.com", "sdfsd", "8569710025", "92228410fc8b872914e023160cf4ae8f", null, 1, "SID005", null },
                    { 8, "test@gmail.com", "test", "2359874527", "f925916e2754e5e03f75dd58a5733251", null, 1, "SID009", null },
                    { 9, "amit@gmail.com", "Amit", "8585856224", "f925916e2754e5e03f75dd58a5733251", null, 1, "SID010", null },
                    { 10, "sarita@gmail.com", "Sarita Pandey", "4672423754", "f925916e2754e5e03f75dd58a5733251", null, 1, "SID011", null },
                    { 11, "john@test.com", "John Doe", "1234569870", "f925916e2754e5e03f75dd58a5733251", null, 1, "SID012", null }
                });

            migrationBuilder.InsertData(
                table: "IssuedBooks",
                columns: new[] { "Id", "BookId", "FineInr", "IsReturned", "IssueDate", "ReturnDate", "StudentCode" },
                values: new object[,]
                {
                    { 1, 1, 0m, false, new DateTime(2025, 1, 13, 11, 12, 40, 0, DateTimeKind.Unspecified), null, "SID002" },
                    { 2, 7, 0m, false, new DateTime(2025, 1, 14, 5, 55, 25, 0, DateTimeKind.Unspecified), null, "SID010" },
                    { 3, 1, 0m, false, new DateTime(2025, 1, 14, 5, 55, 39, 0, DateTimeKind.Unspecified), null, "SID010" },
                    { 5, 1, 0m, true, new DateTime(2025, 1, 14, 6, 2, 14, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 14, 6, 3, 36, 0, DateTimeKind.Unspecified), "SID002" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_IssuedBooks_BookId",
                table: "IssuedBooks",
                column: "BookId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "IssuedBooks");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Books");
        }
    }
}
