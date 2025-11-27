/*
 Navicat Premium Dump SQL

 Source Server         : sql_server
 Source Server Type    : SQL Server
 Source Server Version : 16001000 (16.00.1000)
 Source Host           : localhost:1433
 Source Catalog        : QuanLyAppTracNghiem
 Source Schema         : dbo

 Target Server Type    : SQL Server
 Target Server Version : 16001000 (16.00.1000)
 File Encoding         : 65001

 Date: 16/10/2025 22:27:25
*/


-- ----------------------------
-- Table structure for admin
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[admin]') AND type IN ('U'))
	DROP TABLE [dbo].[admin]
GO

CREATE TABLE [dbo].[admin] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [username] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [password] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [fullname] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [email] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [phone_number] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL
)
GO

ALTER TABLE [dbo].[admin] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of admin
-- ----------------------------
SET IDENTITY_INSERT [dbo].[admin] ON
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'1', N'admin1', N'password1', N'Admin One', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'2', N'admin2', N'password2', N'Admin Two', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'3', N'admin3', N'password3', N'Admin Three', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'4', N'admin4', N'password4', N'Admin Four', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'5', N'admin5', N'password5', N'Admin Five', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'6', N'admin6', N'password6', N'Admin Six', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'7', N'admin7', N'password7', N'Admin Seven', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'8', N'admin8', N'password8', N'Admin Eight', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'9', N'admin9', N'password9', N'Admin Nine', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'10', N'admin10', N'password10', N'Admin Ten', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'11', N'admin11', N'password11', N'Admin Eleven', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'12', N'admin12', N'password12', N'Admin Twelve', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'13', N'admin13', N'password13', N'Admin Thirteen', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'14', N'admin14', N'password14', N'Admin Fourteen', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'15', N'admin15', N'password15', N'Admin Fifteen', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'16', N'admin16', N'password16', N'Admin Sixteen', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'17', N'admin17', N'password17', N'Admin Seventeen', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'18', N'admin18', N'password18', N'Admin Eighteen', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'19', N'admin19', N'password19', N'Admin Nineteen', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'20', N'admin20', N'password20', N'Admin Twenty', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'21', N'admin21', N'password21', N'Admin Twenty-One', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'22', N'admin22', N'password22', N'Admin Twenty-Two', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'23', N'admin23', N'password23', N'Admin Twenty-Three', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'24', N'admin24', N'password24', N'Admin Twenty-Four', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'25', N'admin25', N'password25', N'Admin Twenty-Five', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'26', N'admin26', N'password26', N'Admin Twenty-Six', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'27', N'admin27', N'password27', N'Admin Twenty-Seven', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'28', N'admin28', N'password28', N'Admin Twenty-Eight', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'29', N'admin29', N'password29', N'Admin Twenty-Nine', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'30', N'admin30', N'password30', N'Admin Thirty', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'31', N'admin31', N'password31', N'Admin Thirty-One', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'32', N'admin32', N'password32', N'Admin Thirty-Two', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'33', N'admin33', N'password33', N'Admin Thirty-Three', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'34', N'admin34', N'password34', N'Admin Thirty-Four', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'35', N'admin35', N'password35', N'Admin Thirty-Five', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'36', N'admin36', N'password36', N'Admin Thirty-Six', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'37', N'admin37', N'password37', N'Admin Thirty-Seven', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'38', N'admin38', N'password38', N'Admin Thirty-Eight', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'39', N'admin39', N'password39', N'Admin Thirty-Nine', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'40', N'admin40', N'password40', N'Admin Forty', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'41', N'admin41', N'password41', N'Admin Forty-One', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'42', N'admin42', N'password42', N'Admin Forty-Two', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'43', N'admin43', N'password43', N'Admin Forty-Three', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'44', N'admin44', N'password44', N'Admin Forty-Four', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'45', N'admin45', N'password45', N'Admin Forty-Five', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'46', N'admin46', N'password46', N'Admin Forty-Six', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'47', N'admin47', N'password47', N'Admin Forty-Seven', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'48', N'admin48', N'password48', N'Admin Forty-Eight', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'49', N'admin49', N'password49', N'Admin Forty-Nine', NULL, NULL)
GO

INSERT INTO [dbo].[admin] ([Id], [username], [password], [fullname], [email], [phone_number]) VALUES (N'50', N'1', N'1', N'1', N'1', N'1')
GO

SET IDENTITY_INSERT [dbo].[admin] OFF
GO


-- ----------------------------
-- Table structure for Department_Heads
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Department_Heads]') AND type IN ('U'))
	DROP TABLE [dbo].[Department_Heads]
GO

CREATE TABLE [dbo].[Department_Heads] (
  [Id_Head] int  IDENTITY(1,1) NOT NULL,
  [username] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [password] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [fullname] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [email] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [phone_number] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [department] nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [created_date] datetime DEFAULT getdate() NULL,
  [status] int DEFAULT 1 NULL
)
GO

ALTER TABLE [dbo].[Department_Heads] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Department_Heads
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Department_Heads] ON
GO

INSERT INTO [dbo].[Department_Heads] ([Id_Head], [username], [password], [fullname], [email], [phone_number], [department], [created_date], [status]) VALUES (N'1', N'head1', N'123456', N'Đức Trưởng Khoa', N'head1@email.com', N'0444555666', N'Công nghệ thông tin', N'2025-09-22 11:35:58.720', N'1')
GO

INSERT INTO [dbo].[Department_Heads] ([Id_Head], [username], [password], [fullname], [email], [phone_number], [department], [created_date], [status]) VALUES (N'2', N'head2', N'123456', N'Hoàng Van E', N'head2@email.com', N'0777888999', N'Kinh Tế', N'2025-09-22 11:35:58.720', N'1')
GO

SET IDENTITY_INSERT [dbo].[Department_Heads] OFF
GO


-- ----------------------------
-- Table structure for Exam_Approvals
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Exam_Approvals]') AND type IN ('U'))
	DROP TABLE [dbo].[Exam_Approvals]
GO

CREATE TABLE [dbo].[Exam_Approvals] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [exam_id] int  NOT NULL,
  [teacher_id] int  NOT NULL,
  [head_id] int  NOT NULL,
  [status] nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS  NOT NULL,
  [comments] nvarchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [approval_date] datetime  NULL,
  [created_date] datetime DEFAULT getdate() NULL
)
GO

ALTER TABLE [dbo].[Exam_Approvals] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Exam_Approvals
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Exam_Approvals] ON
GO

INSERT INTO [dbo].[Exam_Approvals] ([Id], [exam_id], [teacher_id], [head_id], [status], [comments], [approval_date], [created_date]) VALUES (N'1', N'169', N'1', N'1', N'Approved', N'', N'2025-09-22 21:43:29.157', N'2025-09-22 21:43:29.157')
GO

INSERT INTO [dbo].[Exam_Approvals] ([Id], [exam_id], [teacher_id], [head_id], [status], [comments], [approval_date], [created_date]) VALUES (N'2', N'1172', N'2', N'1', N'Approved', N'', N'2025-09-23 20:07:23.680', N'2025-09-23 20:07:23.680')
GO

INSERT INTO [dbo].[Exam_Approvals] ([Id], [exam_id], [teacher_id], [head_id], [status], [comments], [approval_date], [created_date]) VALUES (N'3', N'1173', N'1', N'2', N'Rejected', N'', N'2025-09-26 21:20:38.660', N'2025-09-26 21:20:38.660')
GO

INSERT INTO [dbo].[Exam_Approvals] ([Id], [exam_id], [teacher_id], [head_id], [status], [comments], [approval_date], [created_date]) VALUES (N'4', N'1175', N'2', N'2', N'Rejected', N'', N'2025-10-16 21:21:50.057', N'2025-10-16 21:21:50.057')
GO

INSERT INTO [dbo].[Exam_Approvals] ([Id], [exam_id], [teacher_id], [head_id], [status], [comments], [approval_date], [created_date]) VALUES (N'5', N'1174', N'2', N'2', N'Approved', N'', N'2025-10-16 21:21:52.543', N'2025-10-16 21:21:52.543')
GO

INSERT INTO [dbo].[Exam_Approvals] ([Id], [exam_id], [teacher_id], [head_id], [status], [comments], [approval_date], [created_date]) VALUES (N'6', N'1178', N'3', N'2', N'Approved', N'', N'2025-10-16 21:47:31.250', N'2025-10-16 21:47:31.250')
GO

SET IDENTITY_INSERT [dbo].[Exam_Approvals] OFF
GO


-- ----------------------------
-- Table structure for History_Test
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[History_Test]') AND type IN ('U'))
	DROP TABLE [dbo].[History_Test]
GO

CREATE TABLE [dbo].[History_Test] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [Id_User] int  NULL,
  [Id_Exam] int  NULL,
  [NameExam] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [NumberExam] int  NULL,
  [Time_Completed] int  NULL,
  [Result] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Total_Point] int  NULL,
  [Date_Time] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL
)
GO

ALTER TABLE [dbo].[History_Test] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of History_Test
-- ----------------------------
SET IDENTITY_INSERT [dbo].[History_Test] ON
GO

INSERT INTO [dbo].[History_Test] ([Id], [Id_User], [Id_Exam], [NameExam], [NumberExam], [Time_Completed], [Result], [Total_Point], [Date_Time]) VALUES (N'1', N'1', N'168', N'Lập trình hướng đối tượng', N'1', N'8', N'1/10', N'1', N'9/22/2025 9:16:41 PM')
GO

INSERT INTO [dbo].[History_Test] ([Id], [Id_User], [Id_Exam], [NameExam], [NumberExam], [Time_Completed], [Result], [Total_Point], [Date_Time]) VALUES (N'2', N'1', N'164', N'Mạng máy tính', N'1', N'6', N'0/10', N'0', N'9/22/2025 9:17:43 PM')
GO

INSERT INTO [dbo].[History_Test] ([Id], [Id_User], [Id_Exam], [NameExam], [NumberExam], [Time_Completed], [Result], [Total_Point], [Date_Time]) VALUES (N'3', N'2', N'167', N'Toán rời rạc', N'1', N'18', N'0/10', N'0', N'9/22/2025 9:23:56 PM')
GO

INSERT INTO [dbo].[History_Test] ([Id], [Id_User], [Id_Exam], [NameExam], [NumberExam], [Time_Completed], [Result], [Total_Point], [Date_Time]) VALUES (N'4', N'2', N'167', N'Toán rời rạc', N'1', N'6', N'1/10', N'1', N'9/22/2025 9:25:12 PM')
GO

INSERT INTO [dbo].[History_Test] ([Id], [Id_User], [Id_Exam], [NameExam], [NumberExam], [Time_Completed], [Result], [Total_Point], [Date_Time]) VALUES (N'5', N'2', N'1169', N'dsdsdsdsds', N'1', N'6', N'0/2', N'0', N'9/22/2025 9:33:41 PM')
GO

INSERT INTO [dbo].[History_Test] ([Id], [Id_User], [Id_Exam], [NameExam], [NumberExam], [Time_Completed], [Result], [Total_Point], [Date_Time]) VALUES (N'6', N'3', N'1170', N'65464Tesst56', N'1', N'11', N'1/2', N'5', N'9/22/2025 9:41:01 PM')
GO

INSERT INTO [dbo].[History_Test] ([Id], [Id_User], [Id_Exam], [NameExam], [NumberExam], [Time_Completed], [Result], [Total_Point], [Date_Time]) VALUES (N'7', N'5', N'1172', N'lap trinh', N'1', N'13', N'2/2', N'10', N'9/23/2025 8:08:37 PM')
GO

INSERT INTO [dbo].[History_Test] ([Id], [Id_User], [Id_Exam], [NameExam], [NumberExam], [Time_Completed], [Result], [Total_Point], [Date_Time]) VALUES (N'8', N'5', N'163', N'Công nghệ Java', N'1', N'16', N'3/10', N'3', N'9/23/2025 8:09:26 PM')
GO

SET IDENTITY_INSERT [dbo].[History_Test] OFF
GO


-- ----------------------------
-- Table structure for list_exam
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[list_exam]') AND type IN ('U'))
	DROP TABLE [dbo].[list_exam]
GO

CREATE TABLE [dbo].[list_exam] (
  [Id_Exam] int  IDENTITY(1,1) NOT NULL,
  [Name_Exam] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Exam_Number] int  NULL,
  [number_Question] int  NULL,
  [Time] int  NULL,
  [teacher_id] int  NULL,
  [created_date] datetime DEFAULT getdate() NULL,
  [status] nvarchar(20) COLLATE SQL_Latin1_General_CP1_CI_AS DEFAULT 'Pending' NULL,
  [id_subject] int  NULL
)
GO

ALTER TABLE [dbo].[list_exam] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of list_exam
-- ----------------------------
SET IDENTITY_INSERT [dbo].[list_exam] ON
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'163', N'Công nghệ Java', N'1', N'10', N'10', N'2', N'2025-09-22 13:53:07.000', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'164', N'Mạng máy tính', N'1', N'10', N'10', N'2', N'2025-09-22 13:53:07.000', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'165', N'Cơ sở dữ liệu', N'1', N'10', N'10', N'2', N'2025-09-22 13:53:07.000', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'166', N'Tin học đại cương', N'1', N'10', N'10', N'2', N'2025-09-22 13:53:07.000', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'167', N'Toán rời rạc', N'1', N'10', N'10', N'2', N'2025-09-22 13:53:07.000', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'168', N'Lập trình hướng đối tượng', N'1', N'10', N'10', N'2', N'2025-09-22 13:53:07.000', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'169', N'ssss', N'1', N'3', N'90', N'1', N'2025-09-22 13:33:39.000', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'170', N'test', N'1', N'2', N'11', N'1', N'2025-09-22 13:47:02.360', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'171', N'7676', N'1', N'1', N'5', N'1', N'2025-09-22 13:53:55.490', N'Submitted', N'21')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1169', N'dsdsdsdsds', N'1', N'2', N'10', N'1', N'2025-09-22 21:21:55.347', N'Approved', N'24')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1170', N'65464Tesst56', N'1', N'2', N'3', N'1', N'2025-09-22 21:38:32.500', N'Approved', N'21')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1172', N'lap trinh', N'1', N'2', N'50', N'2', N'2025-09-23 20:05:04.190', N'Approved', N'20')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1173', N'erwrewtrtre', N'1', N'2', N'3', N'1', N'2025-09-26 21:18:07.553', N'Rejected', N'23')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1174', N'dsdfsdf', N'1', N'4', N'3', N'2', N'2025-10-15 19:56:26.470', N'Approved', N'19')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1175', N'r?', N'2', N'3', N'6', N'2', N'2025-10-15 20:25:21.850', N'Rejected', N'19')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1176', N'e', N'3', N'2', N'3', N'2', N'2025-10-15 20:33:07.017', N'Draft', N'19')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1178', N'dsd', N'2', N'4', N'45', N'3', N'2025-10-16 21:26:19.317', N'Approved', N'21')
GO

INSERT INTO [dbo].[list_exam] ([Id_Exam], [Name_Exam], [Exam_Number], [number_Question], [Time], [teacher_id], [created_date], [status], [id_subject]) VALUES (N'1180', N'Toán rời rạc', N'3', N'5', N'10', NULL, N'2025-10-16 22:11:35.877', N'Approved', N'24')
GO

SET IDENTITY_INSERT [dbo].[list_exam] OFF
GO


-- ----------------------------
-- Table structure for list_subject
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[list_subject]') AND type IN ('U'))
	DROP TABLE [dbo].[list_subject]
GO

CREATE TABLE [dbo].[list_subject] (
  [id] int  IDENTITY(1,1) NOT NULL,
  [nameExam] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [department] nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL
)
GO

ALTER TABLE [dbo].[list_subject] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of list_subject
-- ----------------------------
SET IDENTITY_INSERT [dbo].[list_subject] ON
GO

INSERT INTO [dbo].[list_subject] ([id], [nameExam], [department]) VALUES (N'19', N'Lập trình hướng đối tượng', N'Công nghệ thông tin')
GO

INSERT INTO [dbo].[list_subject] ([id], [nameExam], [department]) VALUES (N'20', N'Công nghệ Java', N'Công nghệ thông tin')
GO

INSERT INTO [dbo].[list_subject] ([id], [nameExam], [department]) VALUES (N'21', N'Mạng máy tính', N'Công nghệ thông tin')
GO

INSERT INTO [dbo].[list_subject] ([id], [nameExam], [department]) VALUES (N'22', N'Cơ sở dữ liệu', N'Công nghệ thông tin')
GO

INSERT INTO [dbo].[list_subject] ([id], [nameExam], [department]) VALUES (N'23', N'Tin học đại cương', N'Công nghệ thông tin')
GO

INSERT INTO [dbo].[list_subject] ([id], [nameExam], [department]) VALUES (N'24', N'Toán rời rạc', N'Công nghệ thông tin')
GO

SET IDENTITY_INSERT [dbo].[list_subject] OFF
GO


-- ----------------------------
-- Table structure for Question
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Question]') AND type IN ('U'))
	DROP TABLE [dbo].[Question]
GO

CREATE TABLE [dbo].[Question] (
  [id_question] int  IDENTITY(1,1) NOT NULL,
  [Id_Exam] int  NULL,
  [question] nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AnswerA] nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AnswerB] nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AnswerC] nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [AnswerD] nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Correct_Answer] int  NULL,
  [Status] int  NULL
)
GO

ALTER TABLE [dbo].[Question] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Question
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Question] ON
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1156', N'163', N'Trong Java, từ khóa "final" được sử dụng để làm gì?', N'Chỉ định một phương thức không thể được ghi đè', N'Đánh dấu một biến là hằng số', N'Cả a và b đúng', N'Kết thúc một vòng lặp', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1157', N'163', N'Interface trong Java là gì?', N'Một lớp cụ thể', N'Một tập hợp các phương thức trừu tượng', N'Một biến đối tượng', N'Một khối mã lệnh', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1158', N'163', N'Trong Java, cách nào sử dụng để xử lý ngoại lệ?', N'Try-catch', N'If-else', N'Switch', N'While', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1159', N'163', N'Đối tượng nào trong Java chịu trách nhiệm thu gom bộ nhớ không sử dụng?', N'MemoryManager', N'Garbage Collector', N'Destructor', N'MemoryCleaner', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1160', N'163', N'"Từ khóa "this" trong Java được sử dụng để làm gì?', N'Gọi một phương thức tĩnh', N'Tham chiếu đến đối tượng hiện tại', N'Gọi một phương thức của đối tượng khác', N'Tạo một đối tượng mới', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1161', N'163', N'Trong Java, cách khởi tạo một mảng có kích thước cố định là gì?', N'int arr[] = new int[]', N'int[] arr = new int[]', N'int arr[10]', N'int[] arr = new int[10]', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1162', N'163', N'Lớp nào là lớp cha của tất cả các lớp trong Java?', N'Main', N'Object', N'Base', N'Root', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1163', N'163', N'Trong Java, cách nào để chấp nhận đối số dòng lệnh khi chạy chương trình?', N'Input arguments', N'Program arguments', N'System arguments', N'Command-line arguments', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1164', N'163', N'Java là ngôn ngữ lập trình hướng đối tượng. Đặc điểm nào sau đây không đúng về OOP trong Java?', N'Đa kế thừa', N'Đóng gói', N'Trừu tượng', N'Đa hình', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1165', N'163', N'"Trong Java, lệnh "break" được sử dụng trong ngữ cảnh nào?"', N'Cả a, b và c', N'Trong phương thức', N'Trong cấu trúc điều kiện', N'Trong vòng lặp', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1166', N'164', N'Trong mạng máy tính, "LAN" là viết tắt của gì?', N'Large Area Network', N'Local Access Network', N'Local Area Network', N'Longitude Area Network', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1167', N'164', N'Giao thức nào được sử dụng để truyền tệp qua mạng máy tính?', N'FTP', N'SMTP', N'HTTP', N'TCP', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1168', N'164', N'"IP" là viết tắt của gì trong mạng máy tính?', N'Internet Protocol', N'Information Provider', N'Intranet Protocol', N'Interconnected Protocol', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1169', N'164', N'Trong mạng máy tính, "DNS" là viết tắt của gì?', N'Data Network System', N'Domain Name System', N'Dynamic Network Service', N'Digital Network Security', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1170', N'164', N'Mạng không dây nào sử dụng sóng vô tuyến để truyền dữ liệu?', N'Wi-Fi', N'Bluetooth', N'Ethernet', N'USB', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1171', N'164', N'Phần mềm nào được sử dụng để gửi và nhận email trong mạng máy tính?', N'Outlook', N'Chrome', N'Firefox', N'Thunderbird', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1172', N'164', N'Trong mạng máy tính, "VPN" là viết tắt của gì?', N'Virtual Personal Network', N'Virtual Private Network', N'Visual Personal Network', N'Virtual Protected Network', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1173', N'164', N'"Router" trong mạng máy tính làm gì?', N'Chuyển tiếp dữ liệu giữa mạng', N'Kiểm tra virus', N'Lưu trữ dữ liệu', N'Quản lý email', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1174', N'164', N'Trong mạng máy tính, "Firewall" được sử dụng để làm gì?', N'Bảo vệ mạng khỏi truy cập trái phép', N'Tăng tốc độ kết nối mạng', N'Kiểm tra và sửa lỗi phần cứng', N'Tạo ra các bản sao lưu dữ liệu', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1175', N'164', N'Giao thức nào được sử dụng để truyền trang web qua mạng máy tính?', N'HTTP', N'FTP', N'SMTP', N'TCP', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1176', N'165', N'"SQL" là viết tắt của gì?', N'Structured Query Language', N'Structured Question Language', N'Sequential Query Language', N'Structured Question Logic', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1177', N'165', N'"RDBMS" là viết tắt của gì?', N'Relational Database Management System', N'Rapid Database Management System', N'Robust Database Management System', N'Rational Database Management System', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1178', N'165', N'"ER diagram" biểu diễn gì?', N'Quan hệ giữa các thực thể', N'Quan hệ giữa các bảng', N'Quan hệ giữa các hàm', N'Quan hệ giữa các ràng buộc', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1179', N'165', N'"Primary key" là gì?', N'Một thuộc tính có giá trị duy nhất cho mỗi bản ghi trong bảng', N'Một thuộc tính mà giá trị có thể trùng lặp trong bảng', N'Một thuộc tính chính của bảng', N'Một thuộc tính chứa giá trị mặc định', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1180', N'165', N'"Foreign key" là gì?', N'Một thuộc tính chứa giá trị duy nhất cho mỗi bản ghi trong bảng', N'Một thuộc tính có giá trị tham chiếu đến khóa chính của một bảng khác', N'Một thuộc tính chính của bảng', N'Một thuộc tính chứa giá trị mặc định', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1181', N'165', N'"ACID" là viết tắt của gì?', N'Atomicity, Consistency, Isolation, Durability', N'Accuracy, Completeness, Integrity, Durability', N'Atomicity, Completeness, Isolation, Durability', N'Accuracy, Consistency, Isolation, Durability', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1182', N'165', N'"Normalization" là gì?', N'Quá trình thiết kế cơ sở dữ liệu để giảm thiểu lặp lại dữ liệu', N'Quá trình thiết kế cơ sở dữ liệu để tối ưu hóa hiệu suất truy xuất dữ liệu', N'Quá trình thiết kế cơ sở dữ liệu để kiểm tra tính toàn vẹn của dữ liệu', N'Quá trình thiết kế cơ sở dữ liệu để tạo ra các tập hợp dữ liệu đa dạng', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1183', N'165', N'"Index" là gì?', N'Một cấu trúc dữ liệu tăng tốc độ truy xuất dữ liệu', N'Một phần tử chính của một bảng', N'Một loại ràng buộc dữ liệu', N'Một tập hợp các quy tắc thiết kế', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1184', N'165', N'"NoSQL" là gì?', N'Một loại ngôn ngữ truy vấn cơ sở dữ liệu', N'Một hệ quản trị cơ sở dữ liệu không phụ thuộc vào SQL', N'Một mô hình dữ liệu không tuân thủ quy tắc quan hệ', N'Một tiêu chuẩn lập trình cơ sở dữ liệu', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1185', N'165', N'"Transaction" là gì?', N'Một tập hợp các hoạt động được thực hiện như một đơn vị không thể chia nhỏ', N'Một loại câu lệnh truy vấn dữ liệu', N'Một loại phần mềm quản lý dữ liệu', N'Một phần của hệ thống quản lý cơ sở dữ liệu', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1186', N'166', N'Trong lĩnh vực tin học, "CPU" là viết tắt của cụm từ nào?', N'Computer Processing Unit', N'Central Processing Unit', N'Computer Program Unit', N'Central Program Unit', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1187', N'166', N'"URL" là viết tắt của gì?', N'Universal Resource Locator', N'Uniform Resource Locator', N'Universal Remote Locator', N'Uniform Remote Locator', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1188', N'166', N'Hệ điều hành nào được phát triển bởi Microsoft?', N'Windows', N'macOS', N'Linux', N'Android', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1189', N'166', N'Phần mềm nào được sử dụng để tạo, chỉnh sửa và định dạng văn bản?', N'Microsoft Word', N'Microsoft Excel', N'Adobe Photoshop', N'Microsoft PowerPoint', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1190', N'166', N'Trong lập trình, "HTML" là viết tắt của gì?', N'Hyperlink and Table Markup Language', N'Hyperlink and Text Markup Language', N'HyperText Modeling Language', N'HyperText Markup Language', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1191', N'166', N'Trong lĩnh vực mạng máy tính, "LAN" là viết tắt của gì?', N'Local Access Network', N'Longitude Area Network', N'Large Area Network', N'Local Area Network', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1192', N'166', N'Hệ thống số nào được sử dụng rộng rãi trong máy tính?', N'Hệ nhị phân', N'Hệ thập lục phân', N'Hệ thập phân', N'Hệ bát phân', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1193', N'166', N'Trong lĩnh vực tin học, "WWW" là viết tắt của gì?', N'World Wireless Web', N'Wide World Web', N'World Without Wires', N'World Wide Web', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1194', N'166', N'"RAM" là viết tắt của gì trong tin học?', N'Readily Accessible Memory', N'Read Access Memory', N'Random Archive Memory', N'Random Access Memory', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1195', N'166', N'Trong lập trình, "IDE" là viết tắt của gì?', N'Intelligent Design Environment', N'Integrated Design Environment', N'Interactive Development Environment', N'Integrated Development Environment', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1196', N'167', N'Trong lý thuyết đồ thị, một "đỉnh" là gì?', N'Một cạnh giữa hai đỉnh', N'Một điểm trên đồ thị', N'Một tập hợp các đỉnh', N'Một biến nguyên', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1197', N'167', N'Trong toán rời rạc, "n!" đại diện cho gì?', N'n bình phương', N'Giai thừa của n', N'n mũ n', N'Số mũ của n', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1198', N'167', N'Trong lý thuyết đồ thị, một "cạnh" là gì?', N'Một cặp đỉnh', N'Một điểm trên đồ thị', N'Một tập hợp các cạnh', N'Một biến nguyên', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1199', N'167', N'"Logarithm" là gì?', N'Một hàm toán học', N'Một kiểu dữ liệu', N'Một phép toán', N'Một số nguyên tố', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1200', N'167', N'Trong tổ hợp học, "nCr" biểu thị cho điều gì?', N'Số cách chọn r phần tử từ n phần tử', N'Số cách sắp xếp r phần tử từ n phần tử', N'Số cách chọn r phần tử từ n phần tử theo thứ tự', N'Số cách sắp xếp r phần tử từ n phần tử theo thứ tự', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1201', N'167', N'Trong toán học, "Fibonacci sequence" là gì?', N'Dãy số mà mỗi số là tổng của hai số trước đó', N'Dãy số mà mỗi số là tích của hai số trước đó', N'Dãy số mà mỗi số là hiệu của hai số trước đó', N'Dãy số mà mỗi số là thương của hai số trước đó', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1202', N'167', N'Trong lý thuyết số, "số nguyên tố" là gì?', N'Số chỉ chia hết cho 1 và chính nó', N'Số chỉ chia hết cho 1 và một số khác', N'Số chỉ chia hết cho 1, chính nó và số 2', N'Số chỉ chia hết cho 1, chính nó và một số khác', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1203', N'167', N'Trong toán rời rạc, "hàm số" là gì?', N'Quy tắc toán học biểu diễn mối quan hệ giữa các biến', N'Biến ngẫu nhiên được xác định trong một không gian mẫu', N'Tập hợp các giá trị đầu vào và đầu ra', N'Sự biến đổi từ một tập hợp sang một tập hợp khác', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1204', N'167', N'Trong toán rời rạc, "tập hợp" là gì?', N'Một bộ sưu tập các đối tượng', N'Một biến ngẫu nhiên được xác định trong một không gian mẫu', N'Một quy tắc toán học biểu diễn mối quan hệ giữa các biến', N'Sự biến đổi từ một tập hợp sang một tập hợp khác', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1205', N'167', N'Trong tổ hợp học, "n!" biểu thị cho điều gì?', N'Giai thừa của n', N'Số cách chọn r phần tử từ n phần tử', N'Số cách sắp xếp r phần tử từ n phần tử', N'Số cách chọn r phần tử từ n phần tử theo thứ tự', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1206', N'168', N'"Trong Java, từ khóa ""final"" được sử dụng để làm gì?"', N'Đánh dấu một biến là hằng số', N'Chỉ định một phương thức không thể được ghi đè', N'Kết thúc một vòng lặp', N'Cả a và b đúng', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1207', N'168', N'Interface trong Java là gì?', N'Một lớp cụ thể', N'Một biến đối tượng', N'Một khối mã lệnh', N'Một tập hợp các phương thức trừu tượng', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1208', N'168', N'Trong Java, cách nào sử dụng để xử lý ngoại lệ?', N'Try-catch', N'If-else', N'Switch', N'While', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1209', N'168', N'Đối tượng nào trong Java chịu trách nhiệm thu gom bộ nhớ không sử dụng?', N'Garbage Collector', N'Destructor', N'MemoryManager', N'MemoryCleaner', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1210', N'168', N'"Từ khóa ""this"" trong Java được sử dụng để làm gì?"', N'Gọi một phương thức tĩnh', N'Tham chiếu đến đối tượng hiện tại', N'Tạo một đối tượng mới', N'Gọi một phương thức của đối tượng khác', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1211', N'168', N'Trong Java, cách khởi tạo một mảng có kích thước cố định là gì?', N'int[] arr = new int[]', N'int arr[] = new int[]', N'int[] arr = new int[10]', N'int arr[10]', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1212', N'168', N'Lớp nào là lớp cha của tất cả các lớp trong Java?', N'Base', N'Root', N'Object', N'Main', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1213', N'168', N'Trong Java, cách nào để chấp nhận đối số dòng lệnh khi chạy chương trình?', N'Command-line arguments', N'System arguments', N'Input arguments', N'Program arguments', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1214', N'168', N'Java là ngôn ngữ lập trình hướng đối tượng. Đặc điểm nào sau đây không đúng về OOP trong Java?', N'Đa kế thừa', N'Đóng gói', N'Đa hình', N'Trừu tượng', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1215', N'168', N'"Trong Java, lệnh ""break"" được sử dụng trong ngữ cảnh nào?"', N'Trong vòng lặp', N'Trong cấu trúc điều kiện', N'Trong phương thức', N'Cả a, b và c', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1222', N'171', N'4434', N'4', N'5', N'6', N'7', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1223', N'170', N'11', N'23255', N'534666', N'64', N'654', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1224', N'170', N'5345', N'5345', N'53523', N'2432', N'76876', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1225', N'169', N'sasa', N'atyt', N'sas', N'sas', N'a', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1226', N'169', N'sasa', N'sasa', N'sa', N'sas', N'ds', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1227', N'169', N'dsds', N'dsds', N'dsds', N'dsds', N'dsd', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'1228', N'169', N'dsds', N'dsd', N'sdsfd', N'fd', N'fd', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2156', N'1169', N'ewrere', N'r', N'r453', N'4', N'5', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2157', N'1169', N'476', N'7', N'5', N'4', N'5', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2160', N'1170', N'1dss', N'332', N'4343', N'434', N'4354', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2161', N'1170', N'434', N'5454', N'6565', N'75675', N'757', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2162', N'1172', N'lap trinh la ai ?', N'Ð?c', N'Nguy?n', N'Tr?ng', N'ducn ngf', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2163', N'1172', N'liên h? qua dâu ?', N'zalo', N's? di?n tho?i ', N'0386693354', N'sâsa', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2164', N'1173', N'5ererter', N'44', N'5', N'6', N'6', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2165', N'1173', N'43', N'4365', N'435', N'546', N'45', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2170', N'1175', N'323', N'34', N'43', N'434', N'43', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2171', N'1175', N'è', N'fd', N'fd', N'fd', N'fd', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2172', N'1175', N'fd', N'ds', N're', N'dsre', N'ds', N'1', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2173', N'1174', N'4343', N'd', N'4', N'4', N'5', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2174', N'1174', N'43', N'545', N'54', N'5476', N'54', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2175', N'1174', N'87', N'654', N'67', N'756', N'767', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2176', N'1174', N'876', N'8657', N'65', N'6', N'6', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2180', N'1178', N'43', N'435', N'437', N'4387', N'090', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2181', N'1178', N'6576', N'878', N'7547', N'565', N'7658', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2182', N'1178', N'i78oi8', N'gfg', N'gf', N'rt', N'65', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2183', N'1178', N'dsds', N'dsd', N'ds', N'ds', N'ds', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2184', N'1179', N'dsd', N'dfs', N'fd', N'fd', N'fd', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2185', N'1179', N'fdf', N'ff', N'fd', N'fd', N'fd', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2186', N'1179', N'fd', N'fd', N'fd', N'fd', N'fd', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2187', N'1179', N'hg', N'hg', N'hge', N'hge', N'rt', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2188', N'1179', N'rt', N'sfs', N'fsa', N'gs', N'gdf', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2189', N'1180', N'gfd', N'gf', N'h', N'y', N'n', N'4', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2190', N'1180', N'hhg', N'hg', N'fd', N'fd', N't', N'2', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2191', N'1180', N'hghf', N'gfh', N'hfg', N'hg', N'hg', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2192', N'1180', N'hg', N'nh', N'g', N'b', N'h', N'3', N'0')
GO

INSERT INTO [dbo].[Question] ([id_question], [Id_Exam], [question], [AnswerA], [AnswerB], [AnswerC], [AnswerD], [Correct_Answer], [Status]) VALUES (N'2193', N'1180', N'tr', N'th', N'hfh', N'hfh', N'hfg', N'3', N'0')
GO

SET IDENTITY_INSERT [dbo].[Question] OFF
GO


-- ----------------------------
-- Table structure for Ranking
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Ranking]') AND type IN ('U'))
	DROP TABLE [dbo].[Ranking]
GO

CREATE TABLE [dbo].[Ranking] (
  [Id_User] int  NOT NULL,
  [fullname] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [Completed_Exams] int  NULL,
  [Total_Points] int  NULL
)
GO

ALTER TABLE [dbo].[Ranking] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Ranking
-- ----------------------------

-- ----------------------------
-- Table structure for Subject_Assignments
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Subject_Assignments]') AND type IN ('U'))
	DROP TABLE [dbo].[Subject_Assignments]
GO

CREATE TABLE [dbo].[Subject_Assignments] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [teacher_id] int  NOT NULL,
  [subject_id] int  NOT NULL,
  [assigned_date] datetime DEFAULT getdate() NULL,
  [assigned_by] int  NOT NULL,
  [status] int DEFAULT 1 NULL
)
GO

ALTER TABLE [dbo].[Subject_Assignments] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Subject_Assignments
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Subject_Assignments] ON
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'1', N'2', N'20', N'2025-09-22 21:58:46.250', N'1', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'2', N'1', N'23', N'2025-09-23 20:00:31.730', N'1', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'3', N'3', N'22', N'2025-09-26 21:39:50.300', N'2', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'4', N'3', N'21', N'2025-09-26 21:39:53.160', N'2', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'5', N'1', N'21', N'2025-09-26 21:39:55.243', N'2', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'6', N'1', N'21', N'2025-09-26 21:39:55.637', N'2', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'7', N'1', N'21', N'2025-09-26 21:39:55.823', N'2', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'8', N'1', N'21', N'2025-09-26 21:39:56.103', N'2', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'9', N'1', N'21', N'2025-09-26 21:39:56.293', N'2', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'10', N'3', N'22', N'2025-09-26 21:40:00.047', N'2', N'1')
GO

INSERT INTO [dbo].[Subject_Assignments] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status]) VALUES (N'47', N'1', N'22', N'2025-09-26 21:54:23.590', N'2', N'1')
GO

SET IDENTITY_INSERT [dbo].[Subject_Assignments] OFF
GO


-- ----------------------------
-- Table structure for Teacher_Subjects
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Teacher_Subjects]') AND type IN ('U'))
	DROP TABLE [dbo].[Teacher_Subjects]
GO

CREATE TABLE [dbo].[Teacher_Subjects] (
  [Id] int  IDENTITY(1,1) NOT NULL,
  [teacher_id] int  NOT NULL,
  [subject_id] int  NOT NULL,
  [assigned_date] datetime DEFAULT getdate() NULL,
  [assigned_by] int  NOT NULL,
  [status] int DEFAULT 1 NULL,
  [notes] nvarchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL
)
GO

ALTER TABLE [dbo].[Teacher_Subjects] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Teacher_Subjects
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Teacher_Subjects] ON
GO

INSERT INTO [dbo].[Teacher_Subjects] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status], [notes]) VALUES (N'1', N'2', N'19', N'2025-10-15 19:55:57.390', N'1', N'1', N'')
GO

INSERT INTO [dbo].[Teacher_Subjects] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status], [notes]) VALUES (N'2', N'3', N'22', N'2025-10-16 21:21:19.097', N'2', N'1', N'')
GO

INSERT INTO [dbo].[Teacher_Subjects] ([Id], [teacher_id], [subject_id], [assigned_date], [assigned_by], [status], [notes]) VALUES (N'3', N'3', N'21', N'2025-10-16 21:21:24.247', N'2', N'1', N'')
GO

SET IDENTITY_INSERT [dbo].[Teacher_Subjects] OFF
GO


-- ----------------------------
-- Table structure for Teachers
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Teachers]') AND type IN ('U'))
	DROP TABLE [dbo].[Teachers]
GO

CREATE TABLE [dbo].[Teachers] (
  [Id_Teacher] int  IDENTITY(1,1) NOT NULL,
  [username] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [password] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [fullname] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [email] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [phone_number] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [department] nvarchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [created_date] datetime DEFAULT getdate() NULL,
  [status] int DEFAULT 1 NULL
)
GO

ALTER TABLE [dbo].[Teachers] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Teachers
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Teachers] ON
GO

INSERT INTO [dbo].[Teachers] ([Id_Teacher], [username], [password], [fullname], [email], [phone_number], [department], [created_date], [status]) VALUES (N'1', N'teacher1', N'123456', N'Nguyễn Van A', N'teacher1@email.com', N'0123456789', N'Kinh tế', N'2025-09-22 11:35:58.717', N'1')
GO

INSERT INTO [dbo].[Teachers] ([Id_Teacher], [username], [password], [fullname], [email], [phone_number], [department], [created_date], [status]) VALUES (N'2', N'teacher2', N'123456', N'Nguyễn Trọng Đức', N'teacher2@email.com', N'0987654321', N'Công nghệ thông tin', N'2025-09-22 11:35:58.717', N'1')
GO

INSERT INTO [dbo].[Teachers] ([Id_Teacher], [username], [password], [fullname], [email], [phone_number], [department], [created_date], [status]) VALUES (N'3', N'teacher3', N'123456', N'Lê Van C', N'teacher3@email.com', N'0111222333', N'Kinh Tế', N'2025-09-22 11:35:58.717', N'1')
GO

SET IDENTITY_INSERT [dbo].[Teachers] OFF
GO


-- ----------------------------
-- Table structure for Users
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type IN ('U'))
	DROP TABLE [dbo].[Users]
GO

CREATE TABLE [dbo].[Users] (
  [Id_User] int  IDENTITY(1,1) NOT NULL,
  [username] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [password] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [fullname] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [email] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL,
  [phone_number] nvarchar(50) COLLATE SQL_Latin1_General_CP1_CI_AS  NULL
)
GO

ALTER TABLE [dbo].[Users] SET (LOCK_ESCALATION = TABLE)
GO


-- ----------------------------
-- Records of Users
-- ----------------------------
SET IDENTITY_INSERT [dbo].[Users] ON
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'1', N'john_doe', N'password123', N'John Doe', N'john.doe@example.com', N'1234567890')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'2', N'jane_smith', N'pass123', N'Jane Smith', N'jane.smith@example.com', N'9876543210')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'3', N'mike_williams', N'mikepass', N'Mike Williams', N'mike.williams@example.com', N'5551234567')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'4', N'emily_jones', N'emilypass', N'Emily Jones', N'emily.jones@example.com', N'9998887776')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'5', N'chris_brown', N'chrispass', N'Chris Brown', N'chris.brown@example.com', N'1112223333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'6', N'sarah_adams', N'sarahpass', N'Sarah Adams', N'sarah.adams@example.com', N'4445556666')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'7', N'david_clark', N'davidpass', N'David Clark', N'david.clark@example.com', N'7778889999')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'8', N'lisa_taylor', N'lisapass', N'Lisa Taylor', N'lisa.taylor@example.com', N'2223334444')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'9', N'kevin_martin', N'kevinpass', N'Kevin Martin', N'kevin.martin@example.com', N'6667778888')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'10', N'amy_wilson', N'amypass', N'Amy Wilson', N'amy.wilson@example.com', N'5554443333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'11', N'steve_thompson', N'stevepass', N'Steve Thompson', N'steve.thompson@example.com', N'9991112222')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'12', N'amanda_scott', N'amandapass', N'Amanda Scott', N'amanda.scott@example.com', N'7772223333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'13', N'jason_lewis', N'jasonpass', N'Jason Lewis', N'jason.lewis@example.com', N'3334445555')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'14', N'melissa_white', N'melissapass', N'Melissa White', N'melissa.white@example.com', N'8889991111')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'15', N'brian_hall', N'brianpass', N'Brian Hall', N'brian.hall@example.com', N'2221113333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'16', N'laura_lee', N'laurapass', N'Laura Lee', N'laura.lee@example.com', N'6667778888')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'17', N'peter_evans', N'peterpass', N'Peter Evans', N'peter.evans@example.com', N'4445556666')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'18', N'rachel_carter', N'rachelpass', N'Rachel Carter', N'rachel.carter@example.com', N'7778889999')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'19', N'jacob_harris', N'jacobpass', N'Jacob Harris', N'jacob.harris@example.com', N'5556667777')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'20', N'natalie_king', N'nataliepass', N'Natalie King', N'natalie.king@example.com', N'8887776666')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'21', N'patrick_roberts', N'patrickpass', N'Patrick Roberts', N'patrick.roberts@example.com', N'3334445555')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'22', N'hannah_wright', N'hannahpass', N'Hannah Wright', N'hannah.wright@example.com', N'9998887777')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'23', N'ryan_wood', N'ryanpass', N'Ryan Wood', N'ryan.wood@example.com', N'2221113333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'24', N'katie_thomas', N'katiepass', N'Katie Thomas', N'katie.thomas@example.com', N'4445556666')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'25', N'justin_lee', N'justinpass', N'Justin Lee', N'justin.lee@example.com', N'7778889999')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'26', N'samantha_green', N'samanthapass', N'Samantha Green', N'samantha.green@example.com', N'5556667777')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'27', N'robert_allen', N'robertpass', N'Robert Allen', N'robert.allen@example.com', N'8889991111')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'28', N'emma_hall', N'emmapass', N'Emma Hall', N'emma.hall@example.com', N'2221113333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'29', N'brandon_young', N'brandonpass', N'Brandon Young', N'brandon.young@example.com', N'6667778888')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'30', N'ashley_baker', N'ashleypass', N'Ashley Baker', N'ashley.baker@example.com', N'4445556666')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'31', N'jessica_king', N'jessicapass', N'Jessica King', N'jessica.king@example.com', N'7778889999')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'32', N'nathan_hill', N'nathanpass', N'Nathan Hill', N'nathan.hill@example.com', N'5556667777')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'33', N'kelly_cook', N'kellypass', N'Kelly Cook', N'kelly.cook@example.com', N'8889991111')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'34', N'megan_campbell', N'meganpass', N'Megan Campbell', N'megan.campbell@example.com', N'2221113333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'35', N'adam_mitchell', N'adampass', N'Adam Mitchell', N'adam.mitchell@example.com', N'6667778888')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'36', N'tiffany_morris', N'tiffanypass', N'Tiffany Morris', N'tiffany.morris@example.com', N'4445556666')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'37', N'jordan_ross', N'jordanpass', N'Jordan Ross', N'jordan.ross@example.com', N'7778889999')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'38', N'stephanie_kelly', N'stephaniepass', N'Stephanie Kelly', N'stephanie.kelly@example.com', N'5556667777')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'39', N'james_phillips', N'jamespass', N'James Phillips', N'james.phillips@example.com', N'8889991111')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'40', N'lindsay_edwards', N'lindsaypass', N'Lindsay Edwards', N'lindsay.edwards@example.com', N'2221113333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'41', N'gregory_rogers', N'gregorypass', N'Gregory Rogers', N'gregory.rogers@example.com', N'6667778888')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'42', N'courtney_bell', N'courtneypass', N'Courtney Bell', N'courtney.bell@example.com', N'4445556666')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'43', N'christopher_long', N'christopherpass', N'Christopher Long', N'christopher.long@example.com', N'7778889999')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'44', N'julia_murphy', N'juliapass', N'Julia Murphy', N'julia.murphy@example.com', N'5556667777')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'45', N'jeremy_ward', N'jeremypass', N'Jeremy Ward', N'jeremy.ward@example.com', N'8889991111')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'46', N'sandra_cox', N'sandrapass', N'Sandra Cox', N'sandra.cox@example.com', N'2221113333')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'47', N'nicholas_robertson', N'nicholaspass', N'Nicholas Robertson', N'nicholas.robertson@example.com', N'6667778888')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'48', N'rebecca_kelly', N'rebeccapass', N'Rebecca Kelly', N'rebecca.kelly@example.com', N'4445556666')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'49', N'aaron_morris', N'aaronpass', N'Aaron Morris', N'aaron.morris@example.com', N'7778889999')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'50', N'1', N'1', N'Jack 5 củ', N'user1@gmail.com', N'0942909123')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'51', N'2', N'3', N'2', N'2', N'2')
GO

INSERT INTO [dbo].[Users] ([Id_User], [username], [password], [fullname], [email], [phone_number]) VALUES (N'52', N'4', N'5', N'4', N'4', N'4')
GO

SET IDENTITY_INSERT [dbo].[Users] OFF
GO


-- ----------------------------
-- View structure for vw_Exam_Statistics
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[vw_Exam_Statistics]') AND type IN ('V'))
	DROP VIEW [dbo].[vw_Exam_Statistics]
GO

CREATE VIEW [dbo].[vw_Exam_Statistics] AS SELECT 
    e.Id_Exam as exam_id,
    e.Name_Exam,
    t.fullname as teacher_name,
    s.nameExam as subject_name,
    COUNT(h.Id) as total_attempts,
    ISNULL(AVG(CAST(h.Total_Point AS FLOAT)), 0) as average_score,
    ISNULL(MAX(h.Total_Point), 0) as highest_score,
    ISNULL(MIN(h.Total_Point), 0) as lowest_score
FROM list_exam e
LEFT JOIN Teachers t ON e.teacher_id = t.Id_Teacher
LEFT JOIN list_subject s ON e.id_subject = s.id
LEFT JOIN History_Test h ON e.Id_Exam = h.Id_Exam
GROUP BY e.Id_Exam, e.Name_Exam, t.fullname, s.nameExam
GO


-- ----------------------------
-- View structure for vw_Teacher_Exams
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[vw_Teacher_Exams]') AND type IN ('V'))
	DROP VIEW [dbo].[vw_Teacher_Exams]
GO

CREATE VIEW [dbo].[vw_Teacher_Exams] AS SELECT 
    e.Id_Exam,
    e.Name_Exam,
    e.Time,
    e.number_Question,
    e.status,
    e.created_date,
    t.fullname as teacher_name,
    t.department,
    s.nameExam as subject_name
FROM list_exam e
LEFT JOIN Teachers t ON e.teacher_id = t.Id_Teacher
LEFT JOIN list_subject s ON e.id_subject = s.id
GO


-- ----------------------------
-- View structure for vw_Teacher_Subject_Assignments
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[vw_Teacher_Subject_Assignments]') AND type IN ('V'))
	DROP VIEW [dbo].[vw_Teacher_Subject_Assignments]
GO

CREATE VIEW [dbo].[vw_Teacher_Subject_Assignments] AS SELECT 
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


-- ----------------------------
-- procedure structure for sp_GetTeacherExams
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetTeacherExams]') AND type IN ('P', 'PC', 'RF', 'X'))
	DROP PROCEDURE[dbo].[sp_GetTeacherExams]
GO

CREATE PROCEDURE [dbo].[sp_GetTeacherExams]
    @teacher_id INT
AS
BEGIN
    SELECT 
        e.Id_Exam,
        e.Name_Exam,
        e.Time,
        e.number_Question,
        e.status,
        e.created_date,
        s.nameExam as subject_name,
        COUNT(h.Id) as total_attempts,
        ISNULL(AVG(CAST(h.Total_Point AS FLOAT)), 0) as average_score
    FROM list_exam e
    LEFT JOIN list_subject s ON e.id_subject = s.id
    LEFT JOIN History_Test h ON e.Id_Exam = h.Id_Exam
    WHERE e.teacher_id = @teacher_id
    GROUP BY e.Id_Exam, e.Name_Exam, e.Time, e.number_Question, e.status, e.created_date, s.nameExam
    ORDER BY e.created_date DESC
END
GO


-- ----------------------------
-- procedure structure for sp_ApproveExam
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_ApproveExam]') AND type IN ('P', 'PC', 'RF', 'X'))
	DROP PROCEDURE[dbo].[sp_ApproveExam]
GO

CREATE PROCEDURE [dbo].[sp_ApproveExam]
    @exam_id INT,
    @head_id INT,
    @status NVARCHAR(20),
    @comments NVARCHAR(500) = NULL
AS
BEGIN
    BEGIN TRANSACTION
    
    -- Cập nhật trạng thái đề thi
    UPDATE list_exam 
    SET status = @status 
    WHERE Id_Exam = @exam_id
    
    -- Thêm bản ghi duyệt
    INSERT INTO Exam_Approvals (exam_id, teacher_id, head_id, status, comments, approval_date)
    SELECT @exam_id, teacher_id, @head_id, @status, @comments, GETDATE()
    FROM list_exam 
    WHERE Id_Exam = @exam_id
    
    COMMIT TRANSACTION
END
GO


-- ----------------------------
-- procedure structure for sp_GetSubjectStatistics
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetSubjectStatistics]') AND type IN ('P', 'PC', 'RF', 'X'))
	DROP PROCEDURE[dbo].[sp_GetSubjectStatistics]
GO

CREATE PROCEDURE [dbo].[sp_GetSubjectStatistics]
    @department NVARCHAR(100) = NULL
AS
BEGIN
    SELECT 
        s.id as subject_id,
        s.nameExam as subject_name,
        s.department,
        COUNT(e.Id_Exam) as total_exams,
        ISNULL(AVG(stats.average_score), 0) as avg_score_all_exams,
        COUNT(DISTINCT e.teacher_id) as total_teachers
    FROM list_subject s
    LEFT JOIN list_exam e ON s.id = e.id_subject
    LEFT JOIN vw_Exam_Statistics stats ON e.Id_Exam = stats.exam_id
    WHERE (@department IS NULL OR s.department = @department)
    GROUP BY s.id, s.nameExam, s.department
    ORDER BY s.nameExam
END
GO


-- ----------------------------
-- procedure structure for sp_GetTeacherSubjects
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_GetTeacherSubjects]') AND type IN ('P', 'PC', 'RF', 'X'))
	DROP PROCEDURE[dbo].[sp_GetTeacherSubjects]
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


-- ----------------------------
-- procedure structure for sp_AssignSubjectToTeacher
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_AssignSubjectToTeacher]') AND type IN ('P', 'PC', 'RF', 'X'))
	DROP PROCEDURE[dbo].[sp_AssignSubjectToTeacher]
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


-- ----------------------------
-- procedure structure for sp_RemoveSubjectFromTeacher
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_RemoveSubjectFromTeacher]') AND type IN ('P', 'PC', 'RF', 'X'))
	DROP PROCEDURE[dbo].[sp_RemoveSubjectFromTeacher]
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


-- ----------------------------
-- procedure structure for sp_CheckTeacherSubjectPermission
-- ----------------------------
IF EXISTS (SELECT * FROM sys.all_objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_CheckTeacherSubjectPermission]') AND type IN ('P', 'PC', 'RF', 'X'))
	DROP PROCEDURE[dbo].[sp_CheckTeacherSubjectPermission]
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


-- ----------------------------
-- Auto increment value for admin
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[admin]', RESEED, 1000)
GO


-- ----------------------------
-- Primary Key structure for table admin
-- ----------------------------
ALTER TABLE [dbo].[admin] ADD CONSTRAINT [PK__admin__3214EC0743AE39BB] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Department_Heads
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Department_Heads]', RESEED, 1001)
GO


-- ----------------------------
-- Primary Key structure for table Department_Heads
-- ----------------------------
ALTER TABLE [dbo].[Department_Heads] ADD CONSTRAINT [PK_Department_Heads] PRIMARY KEY CLUSTERED ([Id_Head])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Exam_Approvals
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Exam_Approvals]', RESEED, 6)
GO


-- ----------------------------
-- Primary Key structure for table Exam_Approvals
-- ----------------------------
ALTER TABLE [dbo].[Exam_Approvals] ADD CONSTRAINT [PK_Exam_Approvals] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for History_Test
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[History_Test]', RESEED, 8)
GO


-- ----------------------------
-- Primary Key structure for table History_Test
-- ----------------------------
ALTER TABLE [dbo].[History_Test] ADD CONSTRAINT [PK__History___3214EC075CF9B5AE] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for list_exam
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[list_exam]', RESEED, 1180)
GO


-- ----------------------------
-- Primary Key structure for table list_exam
-- ----------------------------
ALTER TABLE [dbo].[list_exam] ADD CONSTRAINT [PK__list_exa__5CF55AD932D157B8] PRIMARY KEY CLUSTERED ([Id_Exam])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for list_subject
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[list_subject]', RESEED, 24)
GO


-- ----------------------------
-- Primary Key structure for table list_subject
-- ----------------------------
ALTER TABLE [dbo].[list_subject] ADD CONSTRAINT [PK__list_sub__3213E83FD5E620AD] PRIMARY KEY CLUSTERED ([id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Question
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Question]', RESEED, 2193)
GO


-- ----------------------------
-- Primary Key structure for table Question
-- ----------------------------
ALTER TABLE [dbo].[Question] ADD CONSTRAINT [PK__Question__2BD92477ADBFC513] PRIMARY KEY CLUSTERED ([id_question])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Subject_Assignments
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Subject_Assignments]', RESEED, 47)
GO


-- ----------------------------
-- Primary Key structure for table Subject_Assignments
-- ----------------------------
ALTER TABLE [dbo].[Subject_Assignments] ADD CONSTRAINT [PK_Subject_Assignments] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Teacher_Subjects
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Teacher_Subjects]', RESEED, 3)
GO


-- ----------------------------
-- Primary Key structure for table Teacher_Subjects
-- ----------------------------
ALTER TABLE [dbo].[Teacher_Subjects] ADD CONSTRAINT [PK_Teacher_Subjects] PRIMARY KEY CLUSTERED ([Id])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Teachers
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Teachers]', RESEED, 1001)
GO


-- ----------------------------
-- Primary Key structure for table Teachers
-- ----------------------------
ALTER TABLE [dbo].[Teachers] ADD CONSTRAINT [PK_Teachers] PRIMARY KEY CLUSTERED ([Id_Teacher])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Auto increment value for Users
-- ----------------------------
DBCC CHECKIDENT ('[dbo].[Users]', RESEED, 1000)
GO


-- ----------------------------
-- Primary Key structure for table Users
-- ----------------------------
ALTER TABLE [dbo].[Users] ADD CONSTRAINT [PK__Users__D03DEDCB1F1C05F8] PRIMARY KEY CLUSTERED ([Id_User])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)  
ON [PRIMARY]
GO


-- ----------------------------
-- Foreign Keys structure for table Exam_Approvals
-- ----------------------------
ALTER TABLE [dbo].[Exam_Approvals] ADD CONSTRAINT [FK_Exam_Approvals_list_exam] FOREIGN KEY ([exam_id]) REFERENCES [dbo].[list_exam] ([Id_Exam]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

ALTER TABLE [dbo].[Exam_Approvals] ADD CONSTRAINT [FK_Exam_Approvals_Teachers] FOREIGN KEY ([teacher_id]) REFERENCES [dbo].[Teachers] ([Id_Teacher]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

ALTER TABLE [dbo].[Exam_Approvals] ADD CONSTRAINT [FK_Exam_Approvals_Department_Heads] FOREIGN KEY ([head_id]) REFERENCES [dbo].[Department_Heads] ([Id_Head]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO


-- ----------------------------
-- Foreign Keys structure for table Subject_Assignments
-- ----------------------------
ALTER TABLE [dbo].[Subject_Assignments] ADD CONSTRAINT [FK_Subject_Assignments_Teachers] FOREIGN KEY ([teacher_id]) REFERENCES [dbo].[Teachers] ([Id_Teacher]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

ALTER TABLE [dbo].[Subject_Assignments] ADD CONSTRAINT [FK_Subject_Assignments_list_subject] FOREIGN KEY ([subject_id]) REFERENCES [dbo].[list_subject] ([id]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

ALTER TABLE [dbo].[Subject_Assignments] ADD CONSTRAINT [FK_Subject_Assignments_Department_Heads] FOREIGN KEY ([assigned_by]) REFERENCES [dbo].[Department_Heads] ([Id_Head]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO


-- ----------------------------
-- Foreign Keys structure for table Teacher_Subjects
-- ----------------------------
ALTER TABLE [dbo].[Teacher_Subjects] ADD CONSTRAINT [FK_Teacher_Subjects_Teachers] FOREIGN KEY ([teacher_id]) REFERENCES [dbo].[Teachers] ([Id_Teacher]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

ALTER TABLE [dbo].[Teacher_Subjects] ADD CONSTRAINT [FK_Teacher_Subjects_list_subject] FOREIGN KEY ([subject_id]) REFERENCES [dbo].[list_subject] ([id]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

ALTER TABLE [dbo].[Teacher_Subjects] ADD CONSTRAINT [FK_Teacher_Subjects_Department_Heads] FOREIGN KEY ([assigned_by]) REFERENCES [dbo].[Department_Heads] ([Id_Head]) ON DELETE NO ACTION ON UPDATE NO ACTION
GO

