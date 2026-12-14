
CREATE DATABASE AXIS;
GO
USE AXIS;
GO

IF OBJECT_ID('FK_TEAM_LEADER', 'F') IS NOT NULL
    ALTER TABLE TEAM DROP CONSTRAINT FK_TEAM_LEADER;
GO

DROP TABLE IF EXISTS PREPARE;
DROP TABLE IF EXISTS SCHEDULE;
DROP TABLE IF EXISTS JUDGES;
DROP TABLE IF EXISTS AWARD;

DROP TABLE IF EXISTS SPONSOR_PHONE;
DROP TABLE IF EXISTS JUDGE_PHONE;
DROP TABLE IF EXISTS STUDENT_PHONE;
DROP TABLE IF EXISTS TEACHER_PHONE;
DROP TABLE IF EXISTS ORGANIZER_PHONE;


DROP TABLE IF EXISTS ORGANIZER;
DROP TABLE IF EXISTS HALL;
DROP TABLE IF EXISTS SPONSOR;
DROP TABLE IF EXISTS JUDGE;
DROP TABLE IF EXISTS PROJECT;
DROP TABLE IF EXISTS STUDENT;
DROP TABLE IF EXISTS TEAM;
DROP TABLE IF EXISTS TEACHER;
DROP TABLE IF EXISTS SCHOOL;
DROP TABLE IF EXISTS ADMIN;
GO
CREATE TABLE ADMIN (
    AID          INT          IDENTITY(1,1) PRIMARY KEY,
    Name         VARCHAR(60)  NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL
);
GO

INSERT INTO ADMIN (Name, PasswordHash) VALUES
('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9');
GO

CREATE TABLE SCHOOL (
    CEEB            CHAR(6)       PRIMARY KEY,
    Name            VARCHAR(100)  NOT NULL,
    Type            VARCHAR(30),
    Governorate     VARCHAR(50),
    Administration  VARCHAR(50)
);

CREATE TABLE TEACHER (
    TID          INT           PRIMARY KEY,
    Fname        VARCHAR(30)   NOT NULL,
    Lname        VARCHAR(30)   NOT NULL,
    Email        VARCHAR(100)  NOT NULL UNIQUE,
    Subject      VARCHAR(50),
    School_CEEB  CHAR(6)       NOT NULL,
    PasswordHash VARCHAR(255),
    FOREIGN KEY (School_CEEB) REFERENCES SCHOOL(CEEB)
);

CREATE TABLE TEACHER_PHONE (
    TID    INT          NOT NULL,
    Phone  VARCHAR(15)  NOT NULL UNIQUE,
    PRIMARY KEY (TID, Phone),
    FOREIGN KEY (TID) REFERENCES TEACHER(TID) ON DELETE CASCADE
);

CREATE TABLE TEAM (
    Team_ID         INT           PRIMARY KEY,
    Leader_SID      INT           NOT NULL UNIQUE,
    Supervisor_TID  INT           NULL,
    Notes           VARCHAR(255),
    FOREIGN KEY (Supervisor_TID) REFERENCES TEACHER(TID)
);

CREATE TABLE STUDENT (
    SID          INT           PRIMARY KEY,
    Fname        VARCHAR(30)   NOT NULL,
    Lname        VARCHAR(30)   NOT NULL,
    Age          INT           CHECK (Age BETWEEN 7 AND 20),
    Email        VARCHAR(100)  NOT NULL UNIQUE,
    Grade        VARCHAR(100),
    Governorate  VARCHAR(50),
    Street       VARCHAR(100),
    School_CEEB  CHAR(6)       NOT NULL,
    Team_ID      INT           NULL,
    PasswordHash VARCHAR(255),
    FOREIGN KEY (School_CEEB) REFERENCES SCHOOL(CEEB),
    FOREIGN KEY (Team_ID)     REFERENCES TEAM(Team_ID)
);

CREATE TABLE STUDENT_PHONE (
    SID    INT          NOT NULL,
    Phone  VARCHAR(15)  NOT NULL UNIQUE,
    PRIMARY KEY (SID, Phone),
    FOREIGN KEY (SID) REFERENCES STUDENT(SID) ON DELETE CASCADE
);

CREATE TABLE PROJECT (
    PID         INT           PRIMARY KEY,
    Name        VARCHAR(100)  NOT NULL,
    Field       VARCHAR(50),
    Type        VARCHAR(30),
    Team_ID     INT           NOT NULL UNIQUE,  
    Description VARCHAR(255),
    FOREIGN KEY (Team_ID) REFERENCES TEAM(Team_ID)
);

CREATE TABLE JUDGE (
    JID          INT           PRIMARY KEY,
    Email        VARCHAR(100)  NOT NULL UNIQUE,
    Field        VARCHAR(50),
    Degree       VARCHAR(30),
    Fname        VARCHAR(30)   NOT NULL,
    Lname        VARCHAR(30)   NOT NULL,
    PasswordHash VARCHAR(255)
);

CREATE TABLE JUDGE_PHONE (
    JID    INT          NOT NULL,
    Phone  VARCHAR(15)  NOT NULL UNIQUE,
    PRIMARY KEY (JID, Phone),
    FOREIGN KEY (JID) REFERENCES JUDGE(JID) ON DELETE CASCADE
);

CREATE TABLE JUDGES (                              
    PID       INT           NOT NULL,
    JID       INT           NOT NULL,
    Grade     DECIMAL(5,2)  CHECK (Grade BETWEEN 0 AND 100),
    Feedback  VARCHAR(255),
    Rank      INT,
    PRIMARY KEY (PID, JID),
    FOREIGN KEY (PID) REFERENCES PROJECT(PID),
    FOREIGN KEY (JID) REFERENCES JUDGE(JID)
);

CREATE TABLE SPONSOR (
    Sponsor_ID           INT            PRIMARY KEY,
    Name                 VARCHAR(100)   NOT NULL,
    Email                VARCHAR(100)   NOT NULL UNIQUE,
    Contribution_Type    VARCHAR(30),
    Contribution_Amount  DECIMAL(12,2)  CHECK (Contribution_Amount >= 0)
);

CREATE TABLE SPONSOR_PHONE (
    Sponsor_ID  INT          NOT NULL,
    Phone       VARCHAR(15)  NOT NULL UNIQUE,
    PRIMARY KEY (Sponsor_ID, Phone),
    FOREIGN KEY (Sponsor_ID) REFERENCES SPONSOR(Sponsor_ID) ON DELETE CASCADE
);

CREATE TABLE AWARD (
    Award_Name  VARCHAR(50)    PRIMARY KEY,
    Value       DECIMAL(10,2)  CHECK (Value >= 0),
    PID         INT            NOT NULL UNIQUE,     
    Sponsor_ID  INT,                               
    FOREIGN KEY (PID)        REFERENCES PROJECT(PID),
    FOREIGN KEY (Sponsor_ID) REFERENCES SPONSOR(Sponsor_ID)
);

CREATE TABLE HALL (
    Building  VARCHAR(30)  NOT NULL,
    Floor     INT          NOT NULL,
    Hall_No   VARCHAR(10)  NOT NULL,
    Capacity  INT          CHECK (Capacity > 0),
    PRIMARY KEY (Building, Floor, Hall_No)
);

CREATE TABLE SCHEDULE (                            
    Team_ID    INT          NOT NULL,
    JID        INT          NOT NULL,
    Building   VARCHAR(30)  NOT NULL,
    Floor      INT          NOT NULL,
    Hall_No    VARCHAR(10)  NOT NULL,
    Date       DATE         NOT NULL,
    Time_Slot  VARCHAR(20)  NOT NULL,
    PRIMARY KEY (Team_ID, JID, Building, Floor, Hall_No),
    FOREIGN KEY (Team_ID) REFERENCES TEAM(Team_ID),
    FOREIGN KEY (JID)     REFERENCES JUDGE(JID),
    FOREIGN KEY (Building, Floor, Hall_No) REFERENCES HALL(Building, Floor, Hall_No)
);

CREATE TABLE ORGANIZER (
    OID           INT           PRIMARY KEY,
    Name          VARCHAR(60)   NOT NULL,
    Role          VARCHAR(50),
    Organization  VARCHAR(100),
    PasswordHash  VARCHAR(255)
);

CREATE TABLE ORGANIZER_PHONE (
    OID    INT          NOT NULL,
    Phone  VARCHAR(15)  NOT NULL UNIQUE,
    PRIMARY KEY (OID, Phone),
    FOREIGN KEY (OID) REFERENCES ORGANIZER(OID) ON DELETE CASCADE
);

CREATE TABLE PREPARE (                             
    Building  VARCHAR(30)  NOT NULL,
    Floor     INT          NOT NULL,
    Hall_No   VARCHAR(10)  NOT NULL,
    OID       INT          NOT NULL,
    PRIMARY KEY (Building, Floor, Hall_No, OID),
    FOREIGN KEY (Building, Floor, Hall_No) REFERENCES HALL(Building, Floor, Hall_No),
    FOREIGN KEY (OID) REFERENCES ORGANIZER(OID)
);
GO

INSERT INTO SCHOOL VALUES
('561001', 'Maadi STEM School',               'STEM',          'Cairo',      'Maadi'),
('561002', 'October STEM School',             'STEM',          'Giza',       '6th of October'),
('561003', 'Alexandria Language School',      'Language',      'Alexandria', 'Sidi Gaber'),
('561004', 'Mansoura International School',   'International', 'Dakahlia',   'Mansoura'),
('561005', 'Sharkia STEM School',             'STEM',          'Sharkia',    'Zagazig');

INSERT INTO TEACHER (TID, Fname, Lname, Email, Subject, School_CEEB) VALUES
(101, 'Ahmed',  'Fathy',   'ahmed.fathy@maadistem.edu.eg',    'Physics',          '561001'),
(102, 'Mona',   'Saeed',   'mona.saeed@octoberstem.edu.eg',   'Biology',          '561002'),
(103, 'Hany',   'Adel',    'hany.adel@alexlang.edu.eg',       'Chemistry',        '561003'),
(104, 'Rania',  'Mostafa', 'rania.mostafa@mansourais.edu.eg', 'Computer Science', '561004'),
(105, 'Karim',  'Nabil',   'karim.nabil@maadistem.edu.eg',    'Mathematics',      '561001'),
(106, 'Dina',   'Mahmoud', 'dina.mahmoud@sharkiastem.edu.eg', 'Engineering',      '561005');

INSERT INTO TEACHER_PHONE VALUES
(101, '01001234567'), (101, '01223456789'),
(102, '01112345678'),
(103, '01556789012'),
(104, '01098765432'),
(105, '01234567890'),
(106, '01144556677');

INSERT INTO TEAM VALUES
(1, 1001, 101,  'Prototype ready; needs final testing'),
(2, 1004, 102,  'Strong literature review'),
(3, 1007, 103,  NULL),
(4, 1010, 104,  'Project idea approved'),
(5, 1013, 105,  'Poster still in progress'),
(6, 1015, 106,  'Hardware components ordered'),
(7, 1018, NULL, 'Looking for a supervisor'); 

INSERT INTO STUDENT (SID, Fname, Lname, Age, Email, Grade, Governorate, Street, School_CEEB, Team_ID) VALUES
(1001, 'Omar',    'Khaled',   17, 'omar.khaled@maadistem.edu.eg',      '11', 'Cairo',      '9 Road 233',          '561001', 1),
(1002, 'Nour',    'Hassan',   16, 'nour.hassan@maadistem.edu.eg',      '10', 'Cairo',      '15 Road 9',           '561001', 1),
(1003, 'Youssef', 'Tarek',    17, 'youssef.tarek@maadistem.edu.eg',    '11', 'Cairo',      '4 Lasilky St',        '561001', 1),
(1004, 'Mariam',  'Adel',     18, 'mariam.adel@octoberstem.edu.eg',    '12', 'Giza',       '22 Central Axis',     '561002', 2),
(1005, 'Ali',     'Mahmoud',  17, 'ali.mahmoud@octoberstem.edu.eg',    '11', 'Giza',       '7 Gamal Abdel Nasser','561002', 2),
(1006, 'Salma',   'Fouad',    16, 'salma.fouad@octoberstem.edu.eg',    '10', 'Giza',       '3 Mehwar St',         '561002', 2),
(1007, 'Hana',    'Sherif',   17, 'hana.sherif@alexlang.edu.eg',       '11', 'Alexandria', '18 Fouad St',         '561003', 3),
(1008, 'Mostafa', 'Ibrahim',  18, 'mostafa.ibrahim@alexlang.edu.eg',   '12', 'Alexandria', '41 Port Said St',     '561003', 3),
(1009, 'Laila',   'Samir',    15, 'laila.samir@mansourais.edu.eg',     '9',  'Dakahlia',   '12 Gomhoria St',      '561004', 4),
(1010, 'Adham',   'Ashraf',   16, 'adham.ashraf@mansourais.edu.eg',    '10', 'Dakahlia',   '5 El Galaa St',       '561004', 4),
(1011, 'Farida',  'Nasser',   16, 'farida.nasser@mansourais.edu.eg',   '10', 'Dakahlia',   '30 Saad Zaghloul',    '561004', 4),
(1012, 'Ziad',    'Hamdy',    17, 'ziad.hamdy@maadistem.edu.eg',       '11', 'Cairo',      '2 Road 82',           '561001', 5),
(1013, 'Malak',   'Wael',     18, 'malak.wael@maadistem.edu.eg',       '12', 'Cairo',      '11 Road 105',         '561001', 5),
(1014, 'Seif',    'Ayman',    17, 'seif.ayman@maadistem.edu.eg',       '11', 'Cairo',      '6 Road 7',            '561001', 5),
(1015, 'Kareem',  'Reda',     17, 'kareem.reda@sharkiastem.edu.eg',    '11', 'Sharkia',    '14 Tolba Oweida St',  '561005', 6),
(1016, 'Jana',    'Hossam',   16, 'jana.hossam@sharkiastem.edu.eg',    '10', 'Sharkia',    '8 El Qawmia St',      '561005', 6),
(1017, 'Tarek',   'Magdy',    18, 'tarek.magdy@sharkiastem.edu.eg',    '12', 'Sharkia',    '21 University St',    '561005', 6),
(1018, 'Habiba',  'Essam',    17, 'habiba.essam@octoberstem.edu.eg',   '11', 'Giza',       '10 El Hosary Sq',     '561002', 7),
(1019, 'Yassin',  'Amr',      16, 'yassin.amr@octoberstem.edu.eg',     '10', 'Giza',       '5 Motamayez Dist',    '561002', 7),
(1020, 'Rawan',   'Tamer',    17, 'rawan.tamer@octoberstem.edu.eg',    '11', 'Giza',       '19 Sheikh Zayed',     '561002', 7),
(1021, 'Marwan',  'Osama',    16, 'marwan.osama@alexlang.edu.eg',      '10', 'Alexandria', '12 Smouha St',        '561003', 3),
(1022, 'Nadine',  'Sameh',    17, 'nadine.sameh@maadistem.edu.eg',     '11', 'Cairo',      '8 Degla Maadi',       '561001', NULL),
(1023, 'Bilal',   'Hesham',   16, 'bilal.hesham@mansourais.edu.eg',    '10', 'Dakahlia',   '17 Toriel St',        '561004', NULL),
(1024, 'Sandra',  'Maged',    18, 'sandra.maged@sharkiastem.edu.eg',   '12', 'Sharkia',    '3 Zagazig Center',    '561005', NULL);

INSERT INTO STUDENT_PHONE VALUES
(1001, '01011112222'), (1001, '01211112222'),
(1002, '01033334444'),
(1003, '01155556666'),
(1004, '01077778888'), (1004, '01277778888'),
(1005, '01099990000'),
(1006, '01512121212'),
(1007, '01034343434'),
(1008, '01156565656'),
(1009, '01078787878'),
(1010, '01290909090'),
(1011, '01013579135'),
(1012, '01124682468'),
(1013, '01011223344'), (1013, '01511223344'),
(1014, '01299887766'),
(1015, '01066778899'),
(1016, '01122334455'),
(1017, '01288776655'),
(1018, '01599887766'),
(1019, '01044332211'),
(1020, '01177889900'),
(1021, '01255443322');

INSERT INTO PROJECT VALUES
(1, 'Smart Irrigation System',           'Environmental Engineering', 'Hardware', 1, 'Automated soil moisture sensing system that optimizes water usage in agriculture.'),
(2, 'Bacteria-Based Plastic Degradation','Microbiology',              'Research', 2, 'Investigating specific bacterial strains capable of breaking down polyethylene waste.'),
(3, 'Low-Cost Water Desalination',       'Chemistry',                 'Research', 3, 'Developing an affordable membrane filtration method to convert seawater into potable water.'),
(4, 'Arabic Sign Language Translator',   'Computer Science',          'Software', 4, 'Real-time computer vision application that translates Arabic sign language gestures into text and speech.'),
(5, 'Solar-Powered Cold Storage',        'Energy',                    'Hardware', 5, 'Off-grid refrigeration unit powered by solar panels to preserve agricultural produce in remote areas.'),
(6, 'Smart Water Vacuum',                'Environmental Engineering', 'Hardware', 6, 'Autonomous floating robot for collecting surface plastic waste in the Nile river.'),
(7, 'AI Early Wildfire Detection',       'Computer Science',          'Software', 7, 'Machine learning thermal imaging system to detect forest and agricultural fires early.');

INSERT INTO JUDGE (JID, Fname, Lname, Email, Field, Degree) VALUES
(201, 'Samir',  'Lotfy',   'samir.lotfy@cu.edu.eg',     'Computer Science',       'PhD'),
(202, 'Heba',   'Mansour', 'heba.mansour@aun.edu.eg',   'Biology',                'PhD'),
(203, 'Omar',   'Gamal',   'omar.gamal@nu.edu.eg',      'Mechanical Engineering', 'MSc'),
(204, 'Laila',  'Fawzy',   'laila.fawzy@alexu.edu.eg',  'Chemistry',              'PhD'),
(205, 'Tamer',  'Shawky',  'tamer.shawky@guc.edu.eg',   'Environmental Engineering','PhD');

INSERT INTO JUDGE_PHONE VALUES
(201, '01001010101'),
(202, '01102020202'), (202, '01202020202'),
(203, '01503030303'),
(204, '01004040404'),
(205, '01105050505');

INSERT INTO JUDGES VALUES
(1, 201, 85.00, 'Good use of sensors; improve power consumption', 2),
(1, 203, 88.00, 'Well-built prototype', 2),
(2, 202, 91.00, 'Excellent lab results', 1),
(2, 204, 87.00, 'Clear methodology', 2),
(3, 203, 82.00, 'Good design; scale it up', 3),
(3, 204, 79.00, 'Needs more test samples', 4),
(4, 201, 94.00, 'Outstanding model accuracy', 1),
(4, 202, 90.00, 'Great social impact', 1),
(5, 201, 80.00, 'Add a cost analysis', 3),
(5, 203, 84.00, 'Efficient cooling design', 3),
(6, 205, 89.50, 'Very practical mechanical design for Nile cleanup', 2),
(7, 201, NULL,  NULL, NULL);

INSERT INTO SPONSOR VALUES
(401, 'NileTech Solutions',        'contact@niletech.com',      'Cash',      100000.00),
(402, 'Delta Energy Co.',          'csr@deltaenergy.com',       'Equipment',  40000.00),
(403, 'Cairo Science Foundation',  'info@cairoscience.org',     'Cash',       60000.00);

INSERT INTO SPONSOR_PHONE VALUES
(401, '0225551000'),
(402, '0225552000'), (402, '01005552000'),
(403, '0225553000');

INSERT INTO AWARD VALUES
('First Place',      50000.00, 4, 401),
('Second Place',     30000.00, 2, 403),
('Third Place',      15000.00, 1, 401),
('Best Innovation',  10000.00, 5, 402);

INSERT INTO HALL VALUES
('Main',  1, 'H101', 40),
('Main',  1, 'H102', 30),
('Annex', 2, 'A201', 25);

INSERT INTO SCHEDULE VALUES
(1, 201, 'Main',  1, 'H101', '2026-12-20', '09:00-09:30'),
(1, 203, 'Main',  1, 'H101', '2026-12-20', '09:00-09:30'),
(2, 202, 'Main',  1, 'H102', '2026-12-20', '09:00-09:30'),
(2, 204, 'Main',  1, 'H102', '2026-12-20', '09:00-09:30'),
(3, 203, 'Annex', 2, 'A201', '2026-12-20', '10:00-10:30'),
(3, 204, 'Annex', 2, 'A201', '2026-12-20', '10:00-10:30'),
(4, 201, 'Main',  1, 'H101', '2026-12-21', '09:00-09:30'),
(4, 202, 'Main',  1, 'H101', '2026-12-21', '09:00-09:30'),
(5, 201, 'Main',  1, 'H102', '2026-12-21', '10:00-10:30'),
(5, 203, 'Main',  1, 'H102', '2026-12-21', '10:00-10:30'),
(6, 205, 'Annex', 2, 'A201', '2026-12-21', '11:00-11:30'),
(7, 201, 'Main',  1, 'H101', '2026-12-21', '11:30-12:00');

INSERT INTO ORGANIZER (OID, Name, Role, Organization) VALUES
(301, 'Nadia Hassan',   'Event Manager',          'Ministry of Education'),
(302, 'Youssef Ali',    'Logistics Coordinator',  'Ministry of Education'),
(303, 'Salma Ibrahim',  'Volunteer Lead',         'Science Club Egypt');

INSERT INTO ORGANIZER_PHONE VALUES
(301, '01006060606'),
(302, '01107070707'), (302, '01207070707'),
(303, '01508080808');

INSERT INTO PREPARE VALUES
('Main',  1, 'H101', 301),
('Main',  1, 'H101', 302),
('Main',  1, 'H102', 302),
('Annex', 2, 'A201', 302);

-- Circular FK between TEAM and STUDENT
ALTER TABLE TEAM
    ADD CONSTRAINT FK_TEAM_LEADER FOREIGN KEY (Leader_SID) REFERENCES STUDENT(SID);
GO

CREATE TRIGGER trg_MaxTeamsPerTeacher
ON TEAM
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT Supervisor_TID
        FROM TEAM
        WHERE Supervisor_TID IS NOT NULL
          AND Supervisor_TID IN (SELECT DISTINCT Supervisor_TID FROM inserted WHERE Supervisor_TID IS NOT NULL)
        GROUP BY Supervisor_TID
        HAVING COUNT(*) > 3
    )
    BEGIN
        RAISERROR ('This teacher has already reached the maximum limit of 3 teams.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

CREATE TRIGGER trg_MaxProjectsPerJudge
ON JUDGES
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT JID
        FROM JUDGES
        WHERE JID IN (SELECT DISTINCT JID FROM inserted)
        GROUP BY JID
        HAVING COUNT(*) > 5
    )
    BEGIN
        RAISERROR ('This judge has already reached the maximum limit of 5 projects.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO
CREATE TRIGGER trg_MaxJudgesPerProject
ON JUDGES
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (
        SELECT PID
        FROM JUDGES
        WHERE PID IN (SELECT DISTINCT PID FROM inserted)
        GROUP BY PID
        HAVING COUNT(*) > 3 
    )
    BEGIN
        RAISERROR ('This project has already reached the maximum limit of 3 judges.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

USE AXIS;
GO

/* Statistics Part:
1.Detailed Reports  */

-- 1. Average grade of each project
SELECT p.PID, p.Name AS Project, AVG(j.Grade) AS Avg_Grade
FROM PROJECT p
LEFT JOIN JUDGES j ON j.PID = p.PID
GROUP BY p.PID, p.Name
ORDER BY Avg_Grade DESC;

-- 2. Number of members in each team
SELECT Team_ID, COUNT(*) AS Members
FROM STUDENT
WHERE Team_ID IS NOT NULL
GROUP BY Team_ID;

-- 3. Number of projects and average grade given by each judge
SELECT j.JID, j.Fname + ' ' + j.Lname AS Judge,
       COUNT(jd.PID) AS Projects, AVG(jd.Grade) AS Avg_Grade_Given
FROM JUDGE j
LEFT JOIN JUDGES jd ON jd.JID = j.JID
GROUP BY j.JID, j.Fname, j.Lname;

-- 4. Number of students in each school
SELECT s.Name AS School, COUNT(st.SID) AS Students
FROM SCHOOL s
LEFT JOIN STUDENT st ON st.School_CEEB = s.CEEB
GROUP BY s.Name;

/* 2.Managerial Reports  */

-- 1. Overall totals
SELECT
    (SELECT COUNT(*) FROM SCHOOL)  AS Schools,
    (SELECT COUNT(*) FROM STUDENT) AS Students,
    (SELECT COUNT(*) FROM TEAM)    AS Teams,
    (SELECT COUNT(*) FROM PROJECT) AS Projects,
    (SELECT COUNT(*) FROM JUDGE)   AS Judges,
    (SELECT COUNT(*) FROM SPONSOR) AS Sponsors;

-- 2. Top 3 projects
SELECT TOP 3 p.Name AS Project, AVG(j.Grade) AS Avg_Grade
FROM PROJECT p
JOIN JUDGES j ON j.PID = p.PID
GROUP BY p.Name
ORDER BY Avg_Grade DESC;

-- 3. Total sponsorship and total awards value
SELECT (SELECT SUM(Contribution_Amount) FROM SPONSOR) AS Total_Sponsorship,
       (SELECT SUM(Value) FROM AWARD)                 AS Total_Awards;

       -- 4. Average sponsorship amount
SELECT AVG(Contribution_Amount) AS Avg_Sponsorship
FROM SPONSOR;


-- 5. Number of students in each governorate
SELECT Governorate, COUNT(*) AS Students
FROM STUDENT
GROUP BY Governorate;

USE AXIS;
GO

DECLARE @DefaultHash VARCHAR(255) = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';

UPDATE TEACHER
SET PasswordHash = @DefaultHash
WHERE PasswordHash IS NULL;

UPDATE STUDENT
SET PasswordHash = @DefaultHash
WHERE PasswordHash IS NULL;

UPDATE JUDGE
SET PasswordHash = @DefaultHash
WHERE PasswordHash IS NULL;

UPDATE ORGANIZER
SET PasswordHash = @DefaultHash
WHERE PasswordHash IS NULL;
GO