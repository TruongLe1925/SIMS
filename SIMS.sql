-- 1. Tạo Database mới với tên SIMS_V2_DB
CREATE DATABASE SIMS_V2_DB;
GO

USE SIMS_V2_DB;
GO

-- 2. Bảng ROLES (Vai trò)
CREATE TABLE ROLES (
    RoleID INT PRIMARY KEY IDENTITY(1,1),
    RoleName VARCHAR(50) NOT NULL
);

-- 3. Bảng USERS (Tài khoản người dùng)
CREATE TABLE USERS (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(50) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    RoleID INT NOT NULL,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (RoleID) REFERENCES ROLES(RoleID)
);

-- 4. Bảng ACADEMIC_PROGRAMS (Chương trình đào tạo)
CREATE TABLE ACADEMIC_PROGRAMS (
    ProgramID INT PRIMARY KEY IDENTITY(1,1),
    ProgramName VARCHAR(100) NOT NULL,
    Description TEXT
);

-- 5. Bảng STUDENTS (Sinh viên - Đã nối trực tiếp với USERS)
CREATE TABLE STUDENTS (
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    DateOfBirth DATE,
    Address VARCHAR(255),
    ProgramID INT NOT NULL,
    UserID INT NULL, -- Liên kết tài khoản đăng nhập
    FOREIGN KEY (ProgramID) REFERENCES ACADEMIC_PROGRAMS(ProgramID),
    FOREIGN KEY (UserID) REFERENCES USERS(UserID)
);

-- 6. Bảng COURSES (Môn học)
CREATE TABLE COURSES (
    CourseID INT PRIMARY KEY IDENTITY(1,1),
    CourseName VARCHAR(100) NOT NULL,
    Credits INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    ProgramID INT NOT NULL,
    FOREIGN KEY (ProgramID) REFERENCES ACADEMIC_PROGRAMS(ProgramID)
);

-- 7. Bảng STUDENT_COURSES (Kết quả học tập / Đăng ký)
CREATE TABLE STUDENT_COURSES (
    StudentCourseID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT NOT NULL,
    CourseID INT NOT NULL,
    Semester VARCHAR(20) NOT NULL,
    Grade FLOAT,
    Status VARCHAR(20),
    FOREIGN KEY (StudentID) REFERENCES STUDENTS(StudentID),
    FOREIGN KEY (CourseID) REFERENCES COURSES(CourseID)
);

-- 8. Bảng ORDERS (Đơn hàng)
CREATE TABLE ORDERS (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(18,2) NOT NULL,
    OrderStatus VARCHAR(50) NOT NULL,
    FOREIGN KEY (StudentID) REFERENCES STUDENTS(StudentID)
);

-- 9. Bảng ORDER_DETAILS (Chi tiết đơn hàng)
CREATE TABLE ORDER_DETAILS (
    OrderDetailID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL,
    CourseID INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES ORDERS(OrderID),
    FOREIGN KEY (CourseID) REFERENCES COURSES(CourseID)
);

-- 10. Bảng PAYMENTS (Thanh toán)
CREATE TABLE PAYMENTS (
    PaymentID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL,
    PaymentDate DATETIME DEFAULT GETDATE(),
    PaymentMethod VARCHAR(50) NOT NULL,
    AmountPaid DECIMAL(18,2) NOT NULL,
    PaymentStatus VARCHAR(50) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES ORDERS(OrderID)
);
GO

USE SIMS_V2_DB;
GO

-- =============================================
-- A. BỔ SUNG BẢNG GIẢNG VIÊN (INSTRUCTORS)
-- =============================================
CREATE TABLE INSTRUCTORS (
    InstructorID INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Department NVARCHAR(100), -- Khoa / Bộ môn
    UserID INT NULL UNIQUE,   -- Liên kết tài khoản đăng nhập (Role Lecturers/GV)
    FOREIGN KEY (UserID) REFERENCES USERS(UserID)
);
GO

-- =============================================
-- B. BỔ SUNG BẢNG LỚP HỌC (CLASSES)
-- Mỗi lớp gắn liền với 1 môn học, 1 giảng viên dạy và 1 học kỳ
-- =============================================
CREATE TABLE CLASSES (
    ClassID INT PRIMARY KEY IDENTITY(1,1),
    ClassCode VARCHAR(20) UNIQUE NOT NULL, -- Ví dụ: PRN231_SE1701
    CourseID INT NOT NULL,
    InstructorID INT NOT NULL,              -- Giảng viên quản lý / giảng dạy lớp này
    Semester VARCHAR(20) NOT NULL,          -- Ví dụ: Summer2026, Fall2026
    MaxCapacity INT DEFAULT 40,             -- Sĩ số tối đa
    FOREIGN KEY (CourseID) REFERENCES COURSES(CourseID),
    FOREIGN KEY (InstructorID) REFERENCES INSTRUCTORS(InstructorID)
);
GO

-- =============================================
-- C. BỔ SUNG BẢNG ĐĂNG KÝ LỚP / BẢNG ĐIỂM (ENROLLMENTS)
-- Thay thế hoặc nâng cấp vai trò của STUDENT_COURSES
-- =============================================
CREATE TABLE ENROLLMENTS (
    EnrollmentID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT NOT NULL,
    ClassID INT NOT NULL,
    EnrollmentDate DATETIME DEFAULT GETDATE(),
    Grade FLOAT NULL,                       -- Giảng viên sẽ UPDATE cột này khi chấm điểm
    Status VARCHAR(20) DEFAULT 'Enrolled',  -- Enrolled, Passed, Failed, Dropped
    CONSTRAINT UQ_Student_Class UNIQUE (StudentID, ClassID), -- Mỗi SV chỉ enroll 1 lần / 1 lớp
    FOREIGN KEY (StudentID) REFERENCES STUDENTS(StudentID),
    FOREIGN KEY (ClassID) REFERENCES CLASSES(ClassID)
);
GO