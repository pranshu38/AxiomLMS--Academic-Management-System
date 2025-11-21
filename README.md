📚 AxiomLMS – Academic Management System

A complete .NET Core MVC academic resource & classroom management platform.

📌 Overview

AxiomLMS – Academic Management System is a web-based platform built using ASP.NET Core MVC & SQL Server to help colleges manage academic content, resources, departments, programs, branches, subjects, and student downloads.

This system allows administrators to manage everything from one dashboard, and students can easily download study materials like notes, books, previous papers, and syllabus.

🎯 Features
🔐 Admin Panel

Admin Login with session authentication

Hide/show modules (Library module currently hidden)

Dashboard with academic statistics

🏫 Academic Management

Manage Departments

Manage Programs

Manage Branches

Manage Subjects

Manage Year/Semester

Upload Resources (Notes, Books, Assignments, Question Papers)

Students download resources by year/program/branch/subject

📁 File Upload Module

Upload PDFs / images / documents

Automatically stores files in wwwroot/uploads/

Displays all uploaded materials

Allows Admin to delete uploaded files

🧭 Student Module

Students select: Program → Branch → Year → Subject

Download available resources

🧮 Other Features

Clean UI using Bootstrap 5

SQL Server database

MVC Architecture

Fully dynamic data from database

🗂️ Project Folder Structure
AxiomLMS/
│
├── Controllers/
│   ├── AdminController.cs
│   ├── StudentController.cs
│   └── HomeController.cs
│
├── Models/
│   ├── Department.cs
│   ├── ProgramModel.cs
│   ├── Branch.cs
│   ├── Subject.cs
│   └── ResourceFile.cs
│
├── Data/
│   ├── AppDbContext.cs
│
├── Migrations/
│   └── (Entity Framework auto-generated files)
│
├── Views/
│   ├── Admin/
│   │    ├── Hub.cshtml
│   │    ├── ClassDashboard.cshtml
│   │    ├── ManageDepartments.cshtml
│   │    ├── AddDepartment.cshtml
│   │    ├── EditDepartment.cshtml
│   │    ├── ManagePrograms.cshtml
│   │    ├── ManageBranches.cshtml
│   │    ├── ManageSubjects.cshtml
│   │    ├── AddResource.cshtml
│   │    └── ManageResources.cshtml
│   │
│   ├── Student/
│   │    ├── Dashboard.cshtml
│   │    ├── Subjects.cshtml
│   │    └── Downloads.cshtml
│   │
│   ├── Home/
│   │    ├── Index.cshtml
│   │    ├── About.cshtml
│   │    └── Contact.cshtml
│   │
│   └── Shared/
│        └── _Layout.cshtml
│
├── wwwroot/
│   ├── uploads/
│   │    └── (uploaded PDFs)
│   ├── css/
│   ├── js/
│   └── images/
│
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── AxiomLMS.csproj

🛠️ Technologies Used
Technology	Purpose
ASP.NET Core MVC	Backend & MVC structure
Entity Framework Core	Database ORM
SQL Server	Database
Bootstrap 5	UI Design
HTML / CSS / JS	Frontend
C#	Application Logic
🏗️ Database Structure
Tables
1️⃣ Departments
Id (PK)
DeptName
Status

2️⃣ Programs
Id (PK)
ProgramName
DeptId (FK)
Status

3️⃣ Branches
Id (PK)
BranchName
ProgramId (FK)
Status

4️⃣ Subjects
Id (PK)
SubjectName
BranchId (FK)
YearId
Status

5️⃣ Resources
Id (PK)
FileName
FileUrl
SubjectId (FK)
UploadDate

🚀 How To Run the Project Locally
Step 1: Clone the Repository
git clone https://github.com/pranshu38/AxiomLMS--Academic-Management-System.git


Open the project in Visual Studio 2022.

Step 2: Update Database Connection

Open appsettings.json and update your SQL Server connection string.

Example:

"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=AxiomDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}

Step 3: Run Migrations

Open Package Manager Console:

Update-Database


This will create all tables automatically.

Step 4: Run the Project

Click F5 or Start Debugging.

📸 Screenshots (Add later)
![Dashboard Screenshot](screenshots/dashboard.png)
![Manage Subjects](screenshots/manage-subjects.png)
![Upload Resources](screenshots/upload.png)

🧑‍💻 Developer

Pranshu Upadhyay
B.Tech CSE, AKTU
