using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace DBapplication
{
    public class Controller
    {
        DBManager dbMan;

        public Controller()
        {
            dbMan = new DBManager();
        }

<<<<<<< Updated upstream

=======
>>>>>>> Stashed changes
        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }

<<<<<<< Updated upstream



=======
>>>>>>> Stashed changes
        public DataTable SelectAllSchools()
        {
            string query = "SELECT * FROM SCHOOL;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectAllProjects()
        {
            string query = "SELECT * FROM PROJECT;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectProjectsByField(string field)
        {
            string query = "SELECT * FROM PROJECT WHERE Field = '" + field + "';";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectAllJudges()
        {
            string query = "SELECT JID, Fname, Lname, Email, Field, Degree FROM JUDGE;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectAllHalls()
        {
            string query = "SELECT * FROM HALL;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectSchedule()
        {
            string query = "SELECT * FROM SCHEDULE;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectWinners()
        {
            string query = "SELECT A.Award_Name, A.Value, P.Name " +
                           "FROM AWARD A JOIN PROJECT P ON A.PID = P.PID;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectResults()
        {
            string query = "SELECT P.Name, AVG(J.Grade) AS Average " +
                           "FROM JUDGES J JOIN PROJECT P ON J.PID = P.PID " +
                           "GROUP BY P.Name " +
                           "ORDER BY Average DESC;";
            return dbMan.ExecuteReader(query);
        }

        public int InsertSchool(string ceeb, string name, string type, string gov, string admin)
        {
            string query = "INSERT INTO SCHOOL VALUES ('" + ceeb + "', '" + name + "', '" + type + "', '" + gov + "', '" + admin + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int InsertJudge(string jid, string email, string field, string degree)
        {
            string query = "INSERT INTO JUDGE VALUES (" + jid + ", '" + email + "', '" + field + "', '" + degree + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int AssignJudge(string pid, string jid)
        {
            string query = "INSERT INTO JUDGES (PID, JID) VALUES (" + pid + ", " + jid + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public int UpdateHallCapacity(string building, string floor, string hallNo, string capacity)
        {
            string query = "UPDATE HALL SET Capacity = " + capacity +
                           " WHERE Building = '" + building + "' AND Floor = " + floor + " AND Hall_No = '" + hallNo + "';";
            return dbMan.ExecuteNonQuery(query);
        }

        public int DeleteAssignment(string pid, string jid)
        {
            string query = "DELETE FROM JUDGES WHERE PID = " + pid + " AND JID = " + jid + ";";
            return dbMan.ExecuteNonQuery(query);
        }

<<<<<<< Updated upstream


=======
>>>>>>> Stashed changes
        public int CountProjects()
        {
            string query = "SELECT COUNT(*) FROM PROJECT;";
            return (int)dbMan.ExecuteScalar(query);
        }

<<<<<<< Updated upstream
        public DataTable GetJudgeProjects(int judgeId)
        {
            string query = $@"
        SELECT 
            P.PID AS [Project ID],
            P.Name AS [Project Name],
            P.Team_ID AS [Team ID],
            P.Field,
            P.Type,
            P.Description
        FROM PROJECT P
        INNER JOIN JUDGES J ON P.PID = J.PID
        WHERE J.JID = {judgeId};";

            return dbMan.ExecuteReader(query);
        }
        public int UpdateJudgeEvaluation(int judgeId, int projectId, decimal grade, string feedback, int rank)
        {
            string safeFeedback = feedback.Replace("'", "''");

            string query = $@"
        UPDATE JUDGES
        SET Grade = {grade},
            Feedback = '{safeFeedback}',
            Rank = {rank}
        WHERE JID = {judgeId} AND PID = {projectId};";

            return dbMan.ExecuteNonQuery(query);
        }
        public DataTable GetJudgeTeams(int judgeId)
        {
            string query = $@"
        SELECT 
            T.Team_ID AS [Team ID],
            T.Leader_SID AS [Leader ID],
            P.Name AS [Project Name],
            TR.Fname AS [Supervisor First Name],
            TR.Lname AS [Supervisor Last Name],
            TR.Email AS [Supervisor Email],
            TR.Subject AS [Supervisor Subject]
        FROM JUDGES J
        INNER JOIN PROJECT P ON J.PID = P.PID
        INNER JOIN TEAM T ON P.Team_ID = T.Team_ID
        INNER JOIN TEACHER TR ON T.Supervisor_TID = TR.TID
        WHERE J.JID = {judgeId};";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetJudgeInfo(int judgeId)
        {
            string query = $@"
        SELECT 
            JID AS [Judge ID],
            FName AS [First Name],
            Lname AS [Supervisor First Name],
            TR.Lname AS [Last Name],
            Email ,
            Field ,
            Degree 
        FROM JUDGE
        WHERE JID = {judgeId};";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetFullSchedule(int judgeId)
        {
            string query = $@"
            SELECT 
                S.Team_ID ,
                S.Building,
                S.Floor,
                S.Hall_No AS ,
                S.Date,
                S.Time_Slot AS 
            FROM SCHEDULE S
            INNER JOIN JUDGE J ON S.JID = J.JID
             WHERE J.JID = {judgeId};";


            return dbMan.ExecuteReader(query);

        }
        public int UpdateJudgeInfo(int judgeId, string email, string field, string degree, string fname, string lname)
        {
            string emailVal = string.IsNullOrWhiteSpace(email) ? "NULL" : $"'{email.Replace("'", "''")}'";
            string fieldVal = string.IsNullOrWhiteSpace(field) ? "NULL" : $"'{field.Replace("'", "''")}'";
            string degreeVal = string.IsNullOrWhiteSpace(degree) ? "NULL" : $"'{degree.Replace("'", "''")}'";
            string fnameVal = string.IsNullOrWhiteSpace(fname) ? "NULL" : $"'{fname.Replace("'", "''")}'";
            string lnameVal = string.IsNullOrWhiteSpace(lname) ? "NULL" : $"'{lname.Replace("'", "''")}'";


            string query = $@"
        UPDATE JUDGE
        SET Email = {emailVal},
            Field = {fieldVal},
            Degree = {degreeVal},
            Fname={fnameVal},
            Lname={lnameVal}
        WHERE JID = {judgeId};";

            return dbMan.ExecuteNonQuery(query);
        }
        public int AddJudgePhone(int judgeId, string phone)
        {
            string safePhone = phone.Replace("'", "''").Trim();

            string query = $@"
        INSERT INTO JUDGE_PHONE (JID, Phone)
        VALUES ({judgeId}, '{safePhone}');";

=======
        public string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public DataTable AuthenticateUser(string identifier, string password)
        {
            string passwordHash = HashPassword(password);

            string studentQuery = "SELECT 'Student' AS Role, SID AS UserId, Fname, Lname, Email, Team_ID, School_CEEB " +
                                  "FROM STUDENT WHERE Email = '" + identifier + "' AND PasswordHash = '" + passwordHash + "';";
            DataTable dt = dbMan.ExecuteReader(studentQuery);
            if (dt != null && dt.Rows.Count > 0) return dt;

            string teacherQuery = "SELECT 'Teacher' AS Role, TID AS UserId, Fname, Lname, Email, School_CEEB " +
                                  "FROM TEACHER WHERE Email = '" + identifier + "' AND PasswordHash = '" + passwordHash + "';";
            dt = dbMan.ExecuteReader(teacherQuery);
            if (dt != null && dt.Rows.Count > 0) return dt;

            string judgeQuery = "SELECT 'Judge' AS Role, JID AS UserId, Fname, Lname, Email, Field " +
                                "FROM JUDGE WHERE Email = '" + identifier + "' AND PasswordHash = '" + passwordHash + "';";
            dt = dbMan.ExecuteReader(judgeQuery);
            if (dt != null && dt.Rows.Count > 0) return dt;

            if (int.TryParse(identifier, out int oid))
            {
                string organizerQuery = "SELECT 'Organizer' AS Role, OID AS UserId, Name AS Fname, '' AS Lname, Role AS ExtraRole " +
                                        "FROM ORGANIZER WHERE OID = " + oid + " AND PasswordHash = '" + passwordHash + "';";
                dt = dbMan.ExecuteReader(organizerQuery);
                if (dt != null && dt.Rows.Count > 0) return dt;
            }

            return null;
        }

        public bool IsStudentEmailTaken(string email)
        {
            string checkQuery = "SELECT COUNT(*) FROM STUDENT WHERE Email = '" + email + "';";
            object result = dbMan.ExecuteScalar(checkQuery);
            return result != null && Convert.ToInt32(result) > 0;
        }

        public bool IsTeacherEmailTaken(string email)
        {
            string checkQuery = "SELECT COUNT(*) FROM TEACHER WHERE Email = '" + email + "';";
            object result = dbMan.ExecuteScalar(checkQuery);
            return result != null && Convert.ToInt32(result) > 0;
        }

        public bool IsJudgeEmailTaken(string email)
        {
            string checkQuery = "SELECT COUNT(*) FROM JUDGE WHERE Email = '" + email + "';";
            object result = dbMan.ExecuteScalar(checkQuery);
            return result != null && Convert.ToInt32(result) > 0;
        }

        public int GetNextStudentId()
        {
            object result = dbMan.ExecuteScalar("SELECT ISNULL(MAX(SID), 1000) + 1 FROM STUDENT;");
            return Convert.ToInt32(result);
        }

        public int GetNextTeacherId()
        {
            object result = dbMan.ExecuteScalar("SELECT ISNULL(MAX(TID), 100) + 1 FROM TEACHER;");
            return Convert.ToInt32(result);
        }

        public int GetNextJudgeId()
        {
            object result = dbMan.ExecuteScalar("SELECT ISNULL(MAX(JID), 200) + 1 FROM JUDGE;");
            return Convert.ToInt32(result);
        }

        public int GetNextOrganizerId()
        {
            object result = dbMan.ExecuteScalar("SELECT ISNULL(MAX(OID), 300) + 1 FROM ORGANIZER;");
            return Convert.ToInt32(result);
        }

        public string GetDefaultSchoolCEEB()
        {
            DataTable dt = dbMan.ExecuteReader("SELECT TOP 1 CEEB FROM SCHOOL ORDER BY CEEB;");
            if (dt != null && dt.Rows.Count > 0)
            {
                return dt.Rows[0]["CEEB"].ToString();
            }
            return null;
        }

        public int GetDefaultSupervisorTID()
        {
            DataTable dt = dbMan.ExecuteReader("SELECT TOP 1 TID FROM TEACHER ORDER BY TID;");
            if (dt != null && dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["TID"]);
            }
            return -1;
        }

        public int GetOrCreateTeamForNewStudent(int sid, int supervisorTid)
        {
            object maxTeamObj = dbMan.ExecuteScalar("SELECT ISNULL(MAX(Team_ID), 0) + 1 FROM TEAM;");
            int nextTeamId = Convert.ToInt32(maxTeamObj);

            string insertTeam = "INSERT INTO TEAM (Team_ID, Leader_SID, Supervisor_TID, Notes) " +
                                "VALUES (" + nextTeamId + ", " + sid + ", " + supervisorTid + ", 'Auto-created on sign up');";
            int rows = dbMan.ExecuteNonQuery(insertTeam);
            return rows > 0 ? nextTeamId : -1;
        }

        public int RegisterStudent(
            string fname,
            string lname,
            string age,
            string email,
            string phone,
            string grade,
            string governorate,
            string street,
            string schoolCeeb,
            string password)
        {
            int supervisorTid = GetDefaultSupervisorTID();

            if (string.IsNullOrEmpty(schoolCeeb) || supervisorTid == -1)
            {
                MessageBox.Show("Missing reference SCHOOL or TEACHER data in database.",
                    "Database Setup Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return -1;
            }
            int studentId = GetNextStudentId();
            dbMan.ExecuteNonQuery("ALTER TABLE TEAM NOCHECK CONSTRAINT FK_TEAM_LEADER;");

            int teamId = GetOrCreateTeamForNewStudent(studentId, supervisorTid);
            if (teamId == -1)
            {
                dbMan.ExecuteNonQuery("ALTER TABLE TEAM WITH CHECK CHECK CONSTRAINT FK_TEAM_LEADER;");
                return -1;
            }

            string passwordHash = HashPassword(password);

            string insertStudent = "INSERT INTO STUDENT " +
                                   "(SID, Fname, Lname, Age, Email, PasswordHash, Grade, Governorate, Street, School_CEEB, Team_ID) " +
                                   "VALUES (" + studentId + ", '" + fname + "', '" + lname + "', " + age + ", '" +
                                   email + "', '" + passwordHash + "', '" + grade + "', '" + governorate + "', '" +
                                   street + "', '" + schoolCeeb + "', " + teamId + ");";

            int inserted = dbMan.ExecuteNonQuery(insertStudent);

            dbMan.ExecuteNonQuery("ALTER TABLE TEAM WITH CHECK CHECK CONSTRAINT FK_TEAM_LEADER;");

            if (inserted > 0 && !string.IsNullOrWhiteSpace(phone))
            {
                string insertPhone = "INSERT INTO STUDENT_PHONE (SID, Phone) VALUES (" + studentId + ", '" + phone.Trim() + "');";
                dbMan.ExecuteNonQuery(insertPhone);
            }

            return inserted > 0 ? studentId : -1;
        }

        public int RegisterTeacher(
            string fname,
            string lname,
            string email,
            string phone,
            string subject,
            string schoolCeeb,
            string password)
        {
            if (string.IsNullOrEmpty(schoolCeeb))
            {
                MessageBox.Show("Missing reference SCHOOL data in database.",
                    "Database Setup Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return -1;
            }

            int teacherId = GetNextTeacherId();
            string passwordHash = HashPassword(password);

            string insertTeacher = "INSERT INTO TEACHER (TID, Fname, Lname, Email, PasswordHash, Subject, School_CEEB) " +
                                   "VALUES (" + teacherId + ", '" + fname + "', '" + lname + "', '" + email + "', '" +
                                   passwordHash + "', '" + subject + "', '" + schoolCeeb + "');";

            int inserted = dbMan.ExecuteNonQuery(insertTeacher);

            if (inserted > 0 && !string.IsNullOrWhiteSpace(phone))
            {
                string insertPhone = "INSERT INTO TEACHER_PHONE (TID, Phone) VALUES (" + teacherId + ", '" + phone.Trim() + "');";
                dbMan.ExecuteNonQuery(insertPhone);
            }

            return inserted > 0 ? teacherId : -1;
        }

        public int RegisterJudge(
            string fname,
            string lname,
            string email,
            string phone,
            string field,
            string degree,
            string password)
        {
            int judgeId = GetNextJudgeId();
            string passwordHash = HashPassword(password);

            string insertJudge = "INSERT INTO JUDGE (JID, Fname, Lname, Email, PasswordHash, Field, Degree) " +
                                 "VALUES (" + judgeId + ", '" + fname + "', '" + lname + "', '" + email + "', '" +
                                 passwordHash + "', '" + field + "', '" + degree + "');";

            int inserted = dbMan.ExecuteNonQuery(insertJudge);

            if (inserted > 0 && !string.IsNullOrWhiteSpace(phone))
            {
                string insertPhone = "INSERT INTO JUDGE_PHONE (JID, Phone) VALUES (" + judgeId + ", '" + phone.Trim() + "');";
                dbMan.ExecuteNonQuery(insertPhone);
            }

            return inserted > 0 ? judgeId : -1;
        }

        public int RegisterOrganizer(
            string name,
            string phone,
            string role,
            string organization,
            string password)
        {
            int organizerId = GetNextOrganizerId();
            string passwordHash = HashPassword(password);

            string insertOrganizer = "INSERT INTO ORGANIZER (OID, Name, PasswordHash, Role, Organization) " +
                                     "VALUES (" + organizerId + ", '" + name + "', '" + passwordHash + "', '" +
                                     role + "', '" + organization + "');";

            int inserted = dbMan.ExecuteNonQuery(insertOrganizer);

            if (inserted > 0 && !string.IsNullOrWhiteSpace(phone))
            {
                string insertPhone = "INSERT INTO ORGANIZER_PHONE (OID, Phone) VALUES (" + organizerId + ", '" + phone.Trim() + "');";
                dbMan.ExecuteNonQuery(insertPhone);
            }

            return inserted > 0 ? organizerId : -1;
        }

        public int GetNextTeamId()
        {
            object result = dbMan.ExecuteScalar("SELECT ISNULL(MAX(Team_ID), 0) + 1 FROM TEAM;");
            return Convert.ToInt32(result);
        }

        public int GetNextSponsorId()
        {
            object result = dbMan.ExecuteScalar("SELECT ISNULL(MAX(Sponsor_ID), 400) + 1 FROM SPONSOR;");
            return Convert.ToInt32(result);
        }

        public DataTable SelectAllTeams()
        {
            string query = "SELECT * FROM TEAM;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectAllStudents()
        {
            string query = "SELECT SID, Fname, Lname, Age, Email, Grade, School_CEEB, Team_ID FROM STUDENT;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectAllTeachers()
        {
            string query = "SELECT TID, Fname, Lname, Email, Subject, School_CEEB FROM TEACHER;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectAllSponsors()
        {
            string query = "SELECT * FROM SPONSOR;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectAllAwards()
        {
            string query = "SELECT * FROM AWARD;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectAllAssignments()
        {
            string query = "SELECT * FROM JUDGES;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectHallOrganizers()
        {
            string query = "SELECT P.Building, P.Floor, P.Hall_No, O.OID, O.Name " +
                           "FROM PREPARE P JOIN ORGANIZER O ON P.OID = O.OID " +
                           "ORDER BY P.Building, P.Floor, P.Hall_No;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectFinalRanking()
        {
            string query = "SELECT RANK() OVER (ORDER BY AVG(J.Grade) DESC) AS FinalRank, " +
                           "P.PID, P.Name AS Project, T.Team_ID, S.Name AS School, " +
                           "AVG(J.Grade) AS AverageScore, A.Award_Name AS Award " +
                           "FROM JUDGES J JOIN PROJECT P ON J.PID = P.PID " +
                           "JOIN TEAM T ON P.Team_ID = T.Team_ID " +
                           "JOIN STUDENT ST ON T.Leader_SID = ST.SID " +
                           "JOIN SCHOOL S ON ST.School_CEEB = S.CEEB " +
                           "LEFT JOIN AWARD A ON A.PID = P.PID " +
                           "WHERE J.Grade IS NOT NULL " +
                           "GROUP BY P.PID, P.Name, T.Team_ID, S.Name, A.Award_Name " +
                           "ORDER BY FinalRank, P.PID;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectSchoolAverages()
        {
            string query = "SELECT S.Name AS School, AVG(J.Grade) AS AverageScore " +
                           "FROM JUDGES J JOIN PROJECT P ON J.PID = P.PID " +
                           "JOIN TEAM T ON P.Team_ID = T.Team_ID " +
                           "JOIN STUDENT ST ON T.Leader_SID = ST.SID " +
                           "JOIN SCHOOL S ON ST.School_CEEB = S.CEEB " +
                           "WHERE J.Grade IS NOT NULL " +
                           "GROUP BY S.Name " +
                           "ORDER BY AverageScore DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectMostAwardedSchools()
        {
            string query = "SELECT S.Name AS School, COUNT(A.Award_Name) AS Awards, SUM(A.Value) AS TotalValue " +
                           "FROM AWARD A JOIN PROJECT P ON A.PID = P.PID " +
                           "JOIN TEAM T ON P.Team_ID = T.Team_ID " +
                           "JOIN STUDENT ST ON T.Leader_SID = ST.SID " +
                           "JOIN SCHOOL S ON ST.School_CEEB = S.CEEB " +
                           "GROUP BY S.Name " +
                           "ORDER BY Awards DESC, TotalValue DESC;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectTeamsPerHall()
        {
            string query = "SELECT Building, Floor, Hall_No, COUNT(DISTINCT Team_ID) AS Teams " +
                           "FROM SCHEDULE " +
                           "GROUP BY Building, Floor, Hall_No " +
                           "ORDER BY Teams DESC;";
            return dbMan.ExecuteReader(query);
        }

        public int InsertTeam(string leaderSid, string supervisorTid, string notes)
        {
            int teamId = GetNextTeamId();
            string query = "INSERT INTO TEAM (Team_ID, Leader_SID, Supervisor_TID, Notes) " +
                           "VALUES (" + teamId + ", " + leaderSid + ", " + supervisorTid + ", '" + notes + "');";
            int inserted = dbMan.ExecuteNonQuery(query);

            if (inserted > 0)
            {
                dbMan.ExecuteNonQuery("UPDATE STUDENT SET Team_ID = " + teamId + " WHERE SID = " + leaderSid + ";");
            }

            return inserted > 0 ? teamId : -1;
        }

        public int InsertSponsor(string name, string email, string phone, string type, string amount)
        {
            int sponsorId = GetNextSponsorId();
            string query = "INSERT INTO SPONSOR (Sponsor_ID, Name, Email, Contribution_Type, Contribution_Amount) " +
                           "VALUES (" + sponsorId + ", '" + name + "', '" + email + "', '" + type + "', " + amount + ");";
            int inserted = dbMan.ExecuteNonQuery(query);

            if (inserted > 0 && !string.IsNullOrWhiteSpace(phone))
            {
                string insertPhone = "INSERT INTO SPONSOR_PHONE (Sponsor_ID, Phone) VALUES (" + sponsorId + ", '" + phone.Trim() + "');";
                dbMan.ExecuteNonQuery(insertPhone);
            }

            return inserted > 0 ? sponsorId : -1;
        }

        public int InsertAward(string name, string value, string pid, string sponsorId)
        {
            string sponsor = string.IsNullOrWhiteSpace(sponsorId) ? "NULL" : sponsorId;
            string query = "INSERT INTO AWARD (Award_Name, Value, PID, Sponsor_ID) " +
                           "VALUES ('" + name + "', " + value + ", " + pid + ", " + sponsor + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public int InsertHall(string building, string floor, string hallNo, string capacity)
        {
            string query = "INSERT INTO HALL (Building, Floor, Hall_No, Capacity) " +
                           "VALUES ('" + building + "', " + floor + ", '" + hallNo + "', " + capacity + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public int DeleteHall(string building, string floor, string hallNo)
        {
            string query = "DELETE FROM HALL WHERE Building = '" + building + "' AND Floor = " + floor + " AND Hall_No = '" + hallNo + "';";
            return dbMan.ExecuteNonQuery(query);
        }

        public int AssignOrganizerToHall(string building, string floor, string hallNo, string oid)
        {
            string query = "INSERT INTO PREPARE (Building, Floor, Hall_No, OID) " +
                           "VALUES ('" + building + "', " + floor + ", '" + hallNo + "', " + oid + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public bool IsScheduleConflict(string teamId, string jid, string building, string floor, string hallNo, string date, string timeSlot)
        {
            string query = "SELECT COUNT(*) FROM SCHEDULE " +
                           "WHERE Date = '" + date + "' AND Time_Slot = '" + timeSlot + "' AND (" +
                           "JID = " + jid + " OR " +
                           "(Team_ID = " + teamId + " AND NOT (Building = '" + building + "' AND Floor = " + floor + " AND Hall_No = '" + hallNo + "')) OR " +
                           "(Building = '" + building + "' AND Floor = " + floor + " AND Hall_No = '" + hallNo + "' AND Team_ID <> " + teamId + "));";
            object result = dbMan.ExecuteScalar(query);
            return result != null && Convert.ToInt32(result) > 0;
        }

        public int InsertSchedule(string teamId, string jid, string building, string floor, string hallNo, string date, string timeSlot)
        {
            string query = "INSERT INTO SCHEDULE (Team_ID, JID, Building, Floor, Hall_No, Date, Time_Slot) " +
                           "VALUES (" + teamId + ", " + jid + ", '" + building + "', " + floor + ", '" + hallNo + "', '" + date + "', '" + timeSlot + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int DeleteSchedule(string teamId, string jid, string building, string floor, string hallNo)
        {
            string query = "DELETE FROM SCHEDULE WHERE Team_ID = " + teamId + " AND JID = " + jid +
                           " AND Building = '" + building + "' AND Floor = " + floor + " AND Hall_No = '" + hallNo + "';";
>>>>>>> Stashed changes
            return dbMan.ExecuteNonQuery(query);
        }
    }
}
