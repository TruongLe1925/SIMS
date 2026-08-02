USE SIMS_V2_DB;
GO

-- 1. XÓA DỮ LIỆU THEO ĐÚNG THỨ TỰ PHỤ THUỘC TỪ TRONG RA NGOÀI
DELETE FROM PAYMENTS;
DELETE FROM ORDER_DETAILS;
DELETE FROM ORDERS;
DELETE FROM STUDENT_COURSES;
DELETE FROM COURSES;
DELETE FROM STUDENTS;
DELETE FROM USERS;
DELETE FROM ACADEMIC_PROGRAMS;
DELETE FROM ROLES;
GO

-- 2. RESET IDENTITY CHUẨN XÁC VỀ 0 (Giá trị INSERT tiếp theo chắc chắn là 1)
DBCC CHECKIDENT ('ROLES', RESEED, 0);
DBCC CHECKIDENT ('ACADEMIC_PROGRAMS', RESEED, 0);
DBCC CHECKIDENT ('USERS', RESEED, 0);
DBCC CHECKIDENT ('STUDENTS', RESEED, 0);
DBCC CHECKIDENT ('COURSES', RESEED, 0);
DBCC CHECKIDENT ('STUDENT_COURSES', RESEED, 0);
DBCC CHECKIDENT ('ORDERS', RESEED, 0);
DBCC CHECKIDENT ('ORDER_DETAILS', RESEED, 0);
DBCC CHECKIDENT ('PAYMENTS', RESEED, 0);
GO

-- 3. CHẠY INSERT THEO ĐÚNG TIẾN TRÌNH KHÓA NGOẠI

-- A. ROLES (Sẽ nhận RoleID: 1, 2)
INSERT INTO ROLES (RoleName) VALUES 
('ADMIN'),
('STUDENT');
GO

-- B. ACADEMIC_PROGRAMS (Sẽ nhận ProgramID: 1, 2, 3, 4)
INSERT INTO ACADEMIC_PROGRAMS (ProgramName, Description) VALUES 
('Software Engineering', 'Focusing on software development, architecture, and design patterns.'),
('Business Computing', 'Combining business administration with computer information systems.'),
('Data Analytics', 'Focusing on big data processing, statistics, and business intelligence.'),
('Graphic Design', 'Digital art, UI/UX design, and multimedia systems.');
GO

-- C. USERS (Sẽ nhận UserID: 1 đến 8)
INSERT INTO USERS (Username, PasswordHash, Email, RoleID, IsActive) VALUES 
('admin_main', 'AQAAAAEAACcQAAAAEH8x...', 'admin.main@btec.edu.vn', 1, 1),
('admin_sub', 'AQAAAAEAACcQAAAAEH9y...', 'admin.sub@btec.edu.vn', 1, 1),
('truonglp', 'AQAAAAEAACcQAAAAEJ3y...', 'truong.lp@btec.edu.vn', 2, 1),
('namnv', 'AQAAAAEAACcQAAAAEK2z...', 'nam.nv@btec.edu.vn', 2, 1),
('huyen.tran', 'AQAAAAEAACcQAAAAEL1a...', 'huyen.tran@btec.edu.vn', 2, 1),
('hoang.le', 'AQAAAAEAACcQAAAAEM4b...', 'hoang.le@btec.edu.vn', 2, 1),
('minh.pham', 'AQAAAAEAACcQAAAAEN5c...', 'minh.pham@btec.edu.vn', 2, 1),
('lan.anh', 'AQAAAAEAACcQAAAAEO6d...', 'lan.anh@btec.edu.vn', 2, 0);
GO

-- D. STUDENTS (Sẽ nhận StudentID: 1 đến 6)
INSERT INTO STUDENTS (FirstName, LastName, DateOfBirth, Address, ProgramID, UserID) VALUES 
('Truong', 'Le Phuoc', '2005-09-01', 'District 10, Ho Chi Minh City', 1, 3),
('Nam', 'Nguyen Van', '2004-05-15', 'Cau Giay, Ha Noi City', 1, 4),
('Huyen', 'Tran Thi', '2005-11-20', 'Thuan An, Binh Duong', 2, 5),
('Hoang', 'Le Minh', '2003-08-12', 'District 3, Ho Chi Minh City', 3, 6),
('Minh', 'Pham Duc', '2005-02-28', 'Hai Chau, Da Nang City', 1, 7),
('Anh', 'Lan Vo', '2004-12-10', 'Ninh Kieu, Can Tho City', 4, 8);
GO

-- E. COURSES (Sẽ nhận CourseID: 1 đến 8)
INSERT INTO COURSES (CourseName, Credits, Price, ProgramID) VALUES 
('Applied Programming and Design Principles', 15, 3500000.00, 1),
('Database Design & Development', 15, 3000000.00, 1),
('Web Development with ASP.NET Core', 15, 3800000.00, 1),
('Data Structures and Algorithms', 15, 3200000.00, 1),
('Business Intelligence & Analytics', 15, 3600000.00, 2),
('E-Commerce Management', 15, 2900000.00, 2),
('Big Data Fundamentals', 15, 4000000.00, 3),
('UI/UX Fundamentals', 15, 3100000.00, 4);
GO

-- F. STUDENT_COURSES
INSERT INTO STUDENT_COURSES (StudentID, CourseID, Semester, Grade, Status) VALUES 
(1, 1, 'Spring 2026', 8.5, 'Completed'),
(1, 2, 'Spring 2026', 9.0, 'Completed'),
(1, 3, 'Summer 2026', NULL, 'Enrolled'),
(2, 1, 'Spring 2026', 7.0, 'Completed'),
(2, 4, 'Spring 2026', 4.5, 'Failed'),
(2, 4, 'Summer 2026', NULL, 'Enrolled'),
(3, 5, 'Spring 2026', 8.0, 'Completed'),
(3, 6, 'Summer 2026', NULL, 'Enrolled'),
(4, 7, 'Spring 2026', 9.5, 'Completed'),
(5, 1, 'Summer 2026', NULL, 'Enrolled'),
(5, 2, 'Summer 2026', NULL, 'Enrolled');
GO

-- G. ORDERS (Sẽ nhận OrderID: 1 đến 8)
INSERT INTO ORDERS (StudentID, OrderDate, TotalAmount, OrderStatus) VALUES 
(1, '2026-01-10 09:30:00', 6500000.00, 'Completed'),
(1, '2026-05-15 14:20:00', 3800000.00, 'Completed'),
(2, '2026-01-12 10:15:00', 6700000.00, 'Completed'),
(2, '2026-05-18 11:00:00', 3200000.00, 'Pending'),
(3, '2026-01-15 16:45:00', 6500000.00, 'Completed'),
(4, '2026-02-01 08:00:00', 4000000.00, 'Completed'),
(5, '2026-05-20 15:30:00', 6700000.00, 'Pending'),
(6, '2026-05-21 09:10:00', 3100000.00, 'Cancelled');
GO

-- H. ORDER_DETAILS
INSERT INTO ORDER_DETAILS (OrderID, CourseID, UnitPrice) VALUES 
(1, 1, 3500000.00),
(1, 2, 3000000.00),
(2, 3, 3800000.00),
(3, 1, 3500000.00),
(3, 4, 3200000.00),
(4, 4, 3200000.00),
(5, 5, 3600000.00),
(5, 6, 2900000.00),
(6, 7, 4000000.00),
(7, 1, 3500000.00),
(7, 2, 3200000.00),
(8, 8, 3100000.00);
GO

-- I. PAYMENTS
INSERT INTO PAYMENTS (OrderID, PaymentDate, PaymentMethod, AmountPaid, PaymentStatus) VALUES 
(1, '2026-01-10 09:35:00', 'Credit Card', 6500000.00, 'Success'),
(2, '2026-05-15 14:25:00', 'MoMo', 3800000.00, 'Success'),
(3, '2026-01-12 10:30:00', 'Bank Transfer', 6700000.00, 'Success'),
(4, '2026-05-18 11:05:00', 'Bank Transfer', 3200000.00, 'Pending'),
(5, '2026-01-15 17:00:00', 'Credit Card', 6500000.00, 'Success'),
(6, '2026-02-01 08:15:00', 'Cash', 4000000.00, 'Success'),
(7, '2026-05-20 15:35:00', 'MoMo', 0.00, 'Pending'),
(8, '2026-05-21 09:12:00', 'Credit Card', 0.00, 'Failed');
GO

-- 1. Tắt tạm ràng buộc khóa ngoại để tránh lỗi khi xóa
ALTER TABLE STUDENTS NOCHECK CONSTRAINT ALL;
GO

-- 2. Xóa sạch dữ liệu cũ trong bảng USERS
DELETE FROM USERS;
GO

-- 3. Reset lại cột Identity (UserID) về 0 để khi INSERT sẽ tự bắt đầu lại từ UserID = 1
DBCC CHECKIDENT ('USERS', RESEED, 0);
GO

-- 4. Bật lại khóa ngoại (Đã sửa có khoảng trắng giữa CHECK và CONSTRAINT)
ALTER TABLE STUDENTS CHECK CONSTRAINT ALL;
GO

-- 5. Chèn lại dữ liệu mẫu với Hash BCrypt mới
INSERT INTO USERS (Username, PasswordHash, Email, RoleID, IsActive) VALUES 
('admin_main', '$2a$12$R.72/rLfOblxfn9Qw34lce75TXbzmkSvPa.dmrWMkrMiojBrc6gra', 'admin.main@btec.edu.vn', 1, 1),
('admin_sub', '$2a$12$R.72/rLfOblxfn9Qw34lce75TXbzmkSvPa.dmrWMkrMiojBrc6gra', 'admin.sub@btec.edu.vn', 1, 1),
('truonglp', '$2a$12$R.72/rLfOblxfn9Qw34lce75TXbzmkSvPa.dmrWMkrMiojBrc6gra', 'truong.lp@btec.edu.vn', 2, 1),
('namnv', '$2a$12$R.72/rLfOblxfn9Qw34lce75TXbzmkSvPa.dmrWMkrMiojBrc6gra', 'nam.nv@btec.edu.vn', 2, 1),
('huyen.tran', '$2a$12$R.72/rLfOblxfn9Qw34lce75TXbzmkSvPa.dmrWMkrMiojBrc6gra', 'huyen.tran@btec.edu.vn', 2, 1),
('hoang.le', '$2a$12$R.72/rLfOblxfn9Qw34lce75TXbzmkSvPa.dmrWMkrMiojBrc6gra', 'hoang.le@btec.edu.vn', 2, 1),
('minh.pham', '$2a$12$R.72/rLfOblxfn9Qw34lce75TXbzmkSvPa.dmrWMkrMiojBrc6gra', 'minh.pham@btec.edu.vn', 2, 1),
('lan.anh', '$2a$12$R.72/rLfOblxfn9Qw34lce75TXbzmkSvPa.dmrWMkrMiojBrc6gra', 'lan.anh@btec.edu.vn', 2, 0);
GO