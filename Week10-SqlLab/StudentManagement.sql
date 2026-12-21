-- Week 10 - Lab 10 Part A: Seven Steps (SQL)  -- open in DB Browser for SQLite:
-- File > New Database > StudentManagement.db > (Cancel table dialog) > Execute SQL > paste > Run (Ctrl+Return) > Write Changes (Ctrl+S)

-- STEP 1: CREATE the Students table
DROP TABLE IF EXISTS Students;
CREATE TABLE Students (
    Id         INTEGER PRIMARY KEY,          -- 20250001 .. 20250010
    FullName   TEXT    NOT NULL,
    Department TEXT    NOT NULL,
    GPA        REAL    NOT NULL CHECK (GPA >= 0 AND GPA <= 4)
);

-- STEP 2: INSERT 10 students
INSERT INTO Students (Id, FullName, Department, GPA) VALUES
 (20250001, 'Ayse Yilmaz',   'Computer Engineering',   3.42),
 (20250002, 'Can Demir',     'Computer Engineering',   2.87),
 (20250003, 'Zeynep Kaya',   'Electrical Engineering', 3.05),
 (20250004, 'Mehmet Ozturk', 'Mechanical Engineering', 2.45),
 (20250005, 'Elif Sahin',    'Civil Engineering',      3.78),
 (20250006, 'Burak Arslan',  'Industrial Engineering', 2.10),
 (20250007, 'Selin Celik',   'Computer Engineering',   3.91),
 (20250008, 'Emre Aydin',    'Electrical Engineering', 3.25),
 (20250009, 'Deniz Koc',     'Mechatronics',           2.66),
 (20250010, 'Gamze Polat',   'Civil Engineering',      3.50);

-- STEP 3: five SELECTs
SELECT * FROM Students;                                           -- 1. all columns
SELECT FullName, GPA FROM Students WHERE GPA >= 3.0;              -- 2. WHERE
SELECT * FROM Students WHERE FullName LIKE 'A%';                  -- 3. LIKE
SELECT * FROM Students ORDER BY GPA DESC;                         -- 4. ORDER BY
SELECT FullName AS Student, Department AS Dept FROM Students;     -- 5. named columns only

-- STEP 4: UPDATE one student by key (verify before and after)
SELECT * FROM Students WHERE Id = 20250004;
UPDATE Students SET GPA = 2.75 WHERE Id = 20250004;
SELECT * FROM Students WHERE Id = 20250004;

-- STEP 5: DELETE one student (confirm it existed, then verify absence)
SELECT * FROM Students WHERE Id = 20250006;
DELETE FROM Students WHERE Id = 20250006;
SELECT COUNT(*) AS Remaining FROM Students WHERE Id = 20250006;   -- expect 0

-- STEP 6 (safety): never run UPDATE/DELETE without WHERE; SELECT with the same WHERE first.

-- STEP 7 (extension): the best student
SELECT * FROM Students WHERE GPA = (SELECT MAX(GPA) FROM Students);
