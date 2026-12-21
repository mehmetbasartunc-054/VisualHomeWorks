# Course Registration System (Assignment 5)

## Description
Windows Forms (.NET 8) registration form.

## Features
Name/ID validation, level dropdown, full/part-time radio buttons, skill checkboxes, multi-select course list, Register/Clear, live "Selected Courses" count and fee (courses × 100 TL) as the bonus.

## Controls Used
txtStudentName, txtStudentID, cmbLevel, rdoFullTime/rdoPartTime (inside GroupBox), chkCSharp/chkPython/chkSQL, lstCourses, btnRegister, btnClear, lblResult.

## Validation Rules
Name required; ID digits only; level chosen; at least one course.

## How to Run
Open `HomeWorks.sln` in Visual Studio 2022 (17.8+), set this project as startup, press F5.

## AI Usage
Fill in the eight fields (tool, prompt, generated code, what I understood, what I tested, problem found, modification, why) before submitting.

## Known Limitations
Data is not persisted.
