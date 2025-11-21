<img width="1919" height="1078" alt="Screenshot 2025-11-22 030513" src="https://github.com/user-attachments/assets/52d89494-8191-4f97-9226-541cf2806426" />📚 AxiomLMS – Academic Management System

A complete .NET Core MVC academic resource & classroom management platform.

📌 Overview

AxiomLMS – Academic Management System is a web-based platform built using ASP.NET Core MVC & SQL Server to help colleges manage academic content, resources, departments, programs, branches, subjects, and student downloads.

This system allows administrators to manage everything from one dashboard, and students can easily download study materials like notes, books, previous papers, and syllabus.

🎯 Features
🔐 Admin Panel

Admin Login with session authentication

Hide/show modules (Library module curr<img width="1919" height="1077" alt="Screenshot 2025-11-22 030411" src="https://github.com/user-attachments/assets/531bde31-1974-459c-96b3-b3a0cac90f89" />
ently hidden)

Dashboard with acade<img width="1912" height="1079" alt="Screenshot 2025-11-22 030437" src="https://github.com/user-attachments/assets/c3ad2246-84b5-4035-812a-b0cdffcdce7c" />
mic statistics<img width="1912" height="1072" alt="Screenshot 2025-11-22 030358" src="htt![<img width="1912" height="709" alt="Screenshot 2025-11-22 030725" src="https://github.com/user-attachments/assets/6c7b8d48-55c1-44a3-b8c0-ccc18ab797de" />
Uploading Screenshot 2025-11-22 030513.png…]()
<img width="1630" height="905" alt="Screenshot 2025-11-22 030655" src="https://github.com/user-attachments/assets/43e5ffbf-3c8e-4168-bc63-ae8b45849bf1" />
ps://github.com/user-attachments/assets/1678d4b1-b190-4f38-af65-a15d8f70e8bb" />
<img width="1911" height="1079" alt="Screenshot 2025-11-22 030454" src="https://github.com/user-attachments/assets/c533c5e7-d85a-414a-bab6-c2f8ec3b50a5" />


🏫 Academic Management

Manage Departments<img width="1919" height="1074" alt="Screenshot 2025-11-22 030344" src="https://github.com/user-attachments/assets/a2553928-84d8-44cc-baeb-2d84fc9457c2" />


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


🧑‍💻 Developer

Pranshu Upadhyay
B.Tech CSE, AKTU
