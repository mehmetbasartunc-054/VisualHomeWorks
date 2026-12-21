# Internship Application (Assignment 6)

## Description
Windows Forms (.NET 8) internship form with professional naming and two methods: `ValidateApplication()` and `ClearForm()`.

## Features
GroupBox layout, masked inputs, bounded date picker, status line.

## Controls Used
mskStudentID, txtFullName, cmbDepartment (8 depts), dtpStartDate, mskPhone, cmbSector, btnSubmit, btnClear, lblStatus.

## Validation Rules
ID 8 digits and not all zero; name = first + last (letters); department/sector chosen; start date today or later and within one year; phone mask complete and area code not starting with 0.

## How to Run
Open `HomeWorks.sln` in Visual Studio 2022, set as startup, F5.

## AI Usage
Fill in the eight fields (tool, prompt, generated code, what I understood, what I tested, problem found, modification, why) before submitting.

## Known Limitations
No persistence; phone mask is Turkish-style.
