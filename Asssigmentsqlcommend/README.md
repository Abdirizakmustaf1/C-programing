# Student Management System

## Project Description
This project is a simple Student Management System developed using C# Windows Forms and SQL Server.

It allows users to manage student information through a graphical user interface.

## Technologies Used
- C#
- Windows Forms
- SQL Server
- Visual Studio 2022
- ADO.NET

## Database Information
- Database Name: SchoolDB
- Table Name: Student

## Student Table Fields
| Field Name | Data Type |
|---|---|
| StudentID | INT (Primary Key) |
| StudentName | VARCHAR(50) |
| Age | INT |
| Gender | VARCHAR(10) |
| Phone | VARCHAR(20) |

## System Features

1. **ADD** – Insert new student information.
2. **READ** – Display all student records.
3. **UPDATE** – Modify existing student information.
4. **DELETE** – Remove student records.
5. **CLEAR** – Clear all input fields.

## Database Connection
The application connects to SQL Server using SqlConnection and ADO.NET.

Connection String:
`Data Source=DESKTOP-L6U02BM;Initial Catalog=SchoolDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;`

## How to Run the Project

1. Open Visual Studio 2022.
2. Open the project.
3. Make sure SQL Server is running.
4. Create the SchoolDB database.
5. Create the Student table.
6. Check the SQL Server connection string.
7. Run the application.

## Error Handling
The system uses try-catch to handle errors such as duplicate Student IDs and database connection problems.

## Developer
Student Management System Project

## Conclusion
This project provides a simple way to add, view, update, and delete student records using C# and SQL Server.
