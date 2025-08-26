-- ===== Seed dữ liệu cơ bản =====

-- 1. Roles
INSERT INTO Roles (Name) VALUES
('Admin'),
('Doctor'),
('Patient');

-- 2. Specializations
INSERT INTO Specializations (Name) VALUES
(N'Nội tổng quát'),
(N'Sản khoa'),
(N'Da liễu');

-- 3. Services
INSERT INTO Services (Name, DurationInMinutes, Price) VALUES
(N'Khám tổng quát', 30, 200000),
(N'Khám da liễu', 20, 180000),
(N'Tư vấn chuyên sâu', 60, 400000);

-- 4. Users (PasswordHash chỉ là placeholder)
INSERT INTO Users (FullName, Email, PasswordHash, IsActive, CreatedAt) VALUES
(N'System Admin', 'admin@clinic.local', 'HASHED_ADMIN', 1, GETDATE()),
(N'BS. Nguyễn Văn Minh', 'dr.minh@clinic.local', 'HASHED_DOCTOR', 1 ,GETDATE()),
(N'Bệnh nhân Demo', 'patient.demo@clinic.local', 'HASHED_PATIENT', 1 ,GETDATE());

-- 5. UserRoles
INSERT INTO UserRoles (UserId, RoleId) VALUES
(2, 1),
(3, 2),
(4, 3);

-- 6. Doctors
INSERT INTO Doctors (UserId, SpecializationId, ExperienceYears, Gender, Bio) VALUES
(3, 1, 5, 1, N'Bác sĩ nội tổng quát'); 
-- Gender: 1 = Male, 0 = Female

-- 7. Patients
INSERT INTO Patients (UserId, Gender) VALUES
(4, 0); 
-- Gender: 0 = Female, 1 = Male
