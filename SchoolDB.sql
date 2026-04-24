CREATE TABLE tblUsers (
UserID INT PRIMARY KEY IDENTITY(1,1),
Username NVARCHAR(50) NOT NULL,
Password NVARCHAR(50) NOT NULL
);
INSERT INTO tblUsers (Username, Password) VALUES ('user1', 'password1');
INSERT INTO tblUsers (Username, Password) VALUES ('user2', 'password2');

if exists (select * from sysobjects where name = 'tblStudents')
	drop table tblStudents
GO
CREATE TABLE tblStudents(
StudentID INT IDENTITY(1,1) PRIMARY KEY,
StudentName NVARCHAR(100) NOT NULL,
DateOfBirth DATE NOT NULL,
City NVARCHAR(100) NOT NULL,
Age TINYINT NOT NULL,
YearOfEnroll INT NOT NULL,
Major NVARCHAR(100) NOT NULL,
GPA FLOAT NOT NULL
);
INSERT INTO tblStudents 
(StudentName, DateOfBirth, City, Age, YearOfEnroll, Major, GPA) VALUES
(N'Nguyễn Văn An', '2003-05-12', N'Hà Nội', 21, '2021', N'Công nghệ thông tin', 3.45),
(N'Trần Thị Bình', '2002-11-20', N'Hải Phòng', 22, '2020', N'Kế toán', 3.20),
(N'Lê Văn Cường', '2004-03-08', N'Đà Nẵng', 20, '2022', N'Hệ thống thông tin', 3.60),
(N'Phạm Thị Dung', '2003-07-25', N'TP. Hồ Chí Minh', 21, '2021', N'Quản trị kinh doanh', 3.10);

if exists (select * from sysobjects where name = 'tblDepartments')
	drop table tblDepartments
GO
CREATE TABLE tblDepartments (
DepartmentID INT PRIMARY KEY IDENTITY(1,1),
DepartmentName NVARCHAR(100) NOT NULL
);
INSERT INTO tblDepartments (DepartmentName) VALUES
('Computer Science'),
('Mathematics'),
('Physics'),
('Chemistry');

if exists (select * from sysobjects where name = 'tblInstructors')
	drop table tblInstructors
GO
CREATE TABLE tblInstructors (
InstructorID INT IDENTITY(1,1) PRIMARY KEY,
InstructorName NVARCHAR(100) NOT NULL,
DepartmentID INT NOT NULL
);
INSERT INTO tblInstructors (InstructorName, DepartmentID) VALUES
('Dr. John Smith', 1),
('Dr. Jane Doe', 2),
('Dr. Alice Brown', 3),
('Dr. Bob White', 4);

if exists (select * from sysobjects where name = 'tblCourses')
	drop table tblCourses
GO
CREATE TABLE tblCourses (
CourseID INT PRIMARY KEY IDENTITY(1,1),
CourseName NVARCHAR(100) NOT NULL,
Credits INT NOT NULL,
DepartmentID INT NOT NULL,
InstructorID INT NOT NULL
);
INSERT INTO tblCourses (CourseName, Credits, DepartmentID, InstructorID) VALUES
('Introduction to Computer Science', 3, 1, 1),
('Calculus I', 4, 2, 2),
('Physics I', 4, 3, 3),
('Organic Chemistry', 4, 4, 4);

if exists (select * from sysobjects where name = 'tblStudentCourses')
	drop table tblStudentCourses
GO
CREATE TABLE tblStudentCourses (
StudentID INT NOT NULL,
CourseID INT NOT NULL,
PRIMARY KEY (StudentID, CourseID),
FOREIGN KEY (StudentID) REFERENCES tblStudents(StudentID),
FOREIGN KEY (CourseID) REFERENCES tblCourses(CourseID)
);

ALTER TABLE tblCourses
ADD CONSTRAINT FK_Courses_Departments
FOREIGN KEY (DepartmentID) REFERENCES tblDepartments(DepartmentID);
ALTER TABLE tblCourses
ADD CONSTRAINT FK_Courses_Instructors
FOREIGN KEY (InstructorID) REFERENCES tblInstructors(InstructorID);
ALTER TABLE tblStudentCourses
ADD CONSTRAINT FK_StudentCourses_Courses
FOREIGN KEY (CourseID) REFERENCES tblCourses(CourseID);

go
CREATE PROCEDURE GetCourses
AS
BEGIN
SELECT CourseID, CourseName FROM tblCourses;
END
