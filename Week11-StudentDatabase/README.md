# Week 11 Lab 1 + Lab 2 - Student Database (SQLite)
Connects to `StudentManagement.db` (created next to the exe, openable in DB Browser for SQLite), shows all students (Lab 1) and provides insert/update/delete/search with validation (`decimal.TryParse`, GPA 0-4, no empty names) and grid refresh after every write (Lab 2). All SQL is parameterized.
NuGet: `Microsoft.Data.Sqlite` (restored automatically). Slides use SQL Server; SQLite is used here instead.
