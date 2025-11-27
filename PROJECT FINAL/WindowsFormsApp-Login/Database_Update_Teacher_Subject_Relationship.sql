-- Script cập nhật database để tạo mối quan hệ nhiều-nhiều giữa giáo viên và môn học
-- Chạy script này sau khi đã chạy Database_Update_For_New_Roles.sql

-- 1. Tạo bảng Teacher_Subjects để quản lý mối quan hệ nhiều-nhiều
GO
CREATE TABLE [dbo].[Teacher_Subjects] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [teacher_id] int NOT NULL,
  [subject_id] int NOT NULL,
  [assigned_date] datetime DEFAULT GETDATE(),
  [assigned_by] int NOT NULL,
  [status] int DEFAULT 1,
  [notes] nvarchar(500) NULL
)
GO

-- 2. Thêm Primary Key
GO
ALTER TABLE [dbo].[Teacher_Subjects] ADD CONSTRAINT [PK_Teacher_Subjects] PRIMARY KEY CLUSTERED ([Id])
GO

-- 3. Thêm Foreign Keys
GO
ALTER TABLE [dbo].[Teacher_Subjects] ADD CONSTRAINT [FK_Teacher_Subjects_Teachers] 
FOREIGN KEY ([teacher_id]) REFERENCES [dbo].[Teachers]([Id_Teacher])
GO

ALTER TABLE [dbo].[Teacher_Subjects] ADD CONSTRAINT [FK_Teacher_Subjects_list_subject] 
FOREIGN KEY ([subject_id]) REFERENCES [dbo].[list_subject]([id])
GO

ALTER TABLE [dbo].[Teacher_Subjects] ADD CONSTRAINT [FK_Teacher_Subjects_Department_Heads] 
FOREIGN KEY ([assigned_by]) REFERENCES [dbo].[Department_Heads]([Id_Head])
GO

-- 4. Thêm dữ liệu mẫu cho mối quan hệ giáo viên-môn học
-- Giáo viên 1 (teacher1) được phân công dạy Java và Mạng máy tính
GO
INSERT INTO [dbo].[Teacher_Subjects] ([teacher_id], [subject_id], [assigned_by], [notes]) 
VALUES (1, 20, 1, 'Phân công dạy Java cơ bản')

INSERT INTO [dbo].[Teacher_Subjects] ([teacher_id], [subject_id], [assigned_by], [notes]) 
VALUES (1, 21, 1, 'Phân công dạy Mạng máy tính')

-- Giáo viên 2 (teacher2) được phân công dạy Cơ sở dữ liệu và Tin học đại cương
INSERT INTO [dbo].[Teacher_Subjects] ([teacher_id], [subject_id], [assigned_by], [notes]) 
VALUES (2, 22, 1, 'Phân công dạy Cơ sở dữ liệu')

INSERT INTO [dbo].[Teacher_Subjects] ([teacher_id], [subject_id], [assigned_by], [notes]) 
VALUES (2, 23, 1, 'Phân công dạy Tin học đại cương')

-- Giáo viên 3 (teacher3) được phân công dạy Toán rời rạc và Lập trình hướng đối tượng
INSERT INTO [dbo].[Teacher_Subjects] ([teacher_id], [subject_id], [assigned_by], [notes]) 
VALUES (3, 24, 2, 'Phân công dạy Toán rời rạc')

INSERT INTO [dbo].[Teacher_Subjects] ([teacher_id], [subject_id], [assigned_by], [notes]) 
VALUES (3, 19, 2, 'Phân công dạy Lập trình hướng đối tượng')

-- 5. Tạo View để xem thông tin phân công
GO
CREATE VIEW [dbo].[vw_Teacher_Subject_Assignments] AS
SELECT 
    ts.Id as assignment_id,
    t.Id_Teacher,
    t.fullname as teacher_name,
    t.department as teacher_department,
    s.id as subject_id,
    s.nameExam as subject_name,
    s.department as subject_department,
    ts.assigned_date,
    dh.fullname as assigned_by_name,
    ts.status,
    ts.notes
FROM Teacher_Subjects ts
JOIN Teachers t ON ts.teacher_id = t.Id_Teacher
JOIN list_subject s ON ts.subject_id = s.id
JOIN Department_Heads dh ON ts.assigned_by = dh.Id_Head
WHERE ts.status = 1
GO

-- 6. Tạo Stored Procedure để lấy môn học của giáo viên
GO
CREATE PROCEDURE [dbo].[sp_GetTeacherSubjects]
    @teacher_id INT
AS
BEGIN
    SELECT 
        s.id as subject_id,
        s.nameExam as subject_name,
        s.department,
        ts.assigned_date,
        ts.notes
    FROM Teacher_Subjects ts
    JOIN list_subject s ON ts.subject_id = s.id
    WHERE ts.teacher_id = @teacher_id 
    AND ts.status = 1
    ORDER BY s.nameExam
END
GO

-- 7. Tạo Stored Procedure để phân công môn học cho giáo viên
GO
CREATE PROCEDURE [dbo].[sp_AssignSubjectToTeacher]
    @teacher_id INT,
    @subject_id INT,
    @assigned_by INT,
    @notes NVARCHAR(500) = NULL
AS
BEGIN
    -- Kiểm tra xem đã phân công chưa
    IF EXISTS (SELECT 1 FROM Teacher_Subjects 
               WHERE teacher_id = @teacher_id 
               AND subject_id = @subject_id 
               AND status = 1)
    BEGIN
        RAISERROR('Giáo viên đã được phân công môn học này!', 16, 1)
        RETURN
    END
    
    -- Thêm phân công mới
    INSERT INTO Teacher_Subjects (teacher_id, subject_id, assigned_by, notes)
    VALUES (@teacher_id, @subject_id, @assigned_by, @notes)
END
GO

-- 8. Tạo Stored Procedure để hủy phân công
GO
CREATE PROCEDURE [dbo].[sp_RemoveSubjectFromTeacher]
    @teacher_id INT,
    @subject_id INT
AS
BEGIN
    UPDATE Teacher_Subjects 
    SET status = 0 
    WHERE teacher_id = @teacher_id 
    AND subject_id = @subject_id
END
GO

-- 9. Tạo Stored Procedure để kiểm tra quyền tạo đề thi
GO
CREATE PROCEDURE [dbo].[sp_CheckTeacherSubjectPermission]
    @teacher_id INT,
    @subject_id INT
AS
BEGIN
    SELECT COUNT(*) as has_permission
    FROM Teacher_Subjects 
    WHERE teacher_id = @teacher_id 
    AND subject_id = @subject_id 
    AND status = 1
END
GO
