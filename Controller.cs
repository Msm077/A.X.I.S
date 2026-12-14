using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace DBapplication
{
    public class AuthResult
    {
        public string Role;
        public int Id;
    }

    public class Controller
    {
        DBManager dbMan;

        public Controller()
        {
            dbMan = new DBManager();
        }


        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }




        public AuthResult Authenticate(string identifier, string password)
        {
            string[,] roles =
            {
                { "STUDENT",   "SID", "Email", "Student"   },
                { "TEACHER",   "TID", "Email", "Teacher"   },
                { "JUDGE",     "JID", "Email", "Judge"     },
                { "ORGANIZER", "OID", "Name",  "Organizer" },
                { "ADMIN",     "AID", "Name",  "Admin"     }
            };

            for (int i = 0; i < roles.GetLength(0); i++)
            {
                string query = "SELECT " + roles[i, 1] + " AS Id, PasswordHash FROM " + roles[i, 0] +
                               " WHERE " + roles[i, 2] + " = @id;";
                DataTable dt = dbMan.ExecuteReaderParam(query, new SqlParameter("@id", identifier));
                if (dt == null) continue;

                foreach (DataRow row in dt.Rows)
                {
                    if (PasswordMatches(password, row["PasswordHash"] as string))
                        return new AuthResult { Role = roles[i, 3], Id = Convert.ToInt32(row["Id"]) };
                }
            }
            return null;
        }

        public DataTable GetProjectList()
        {
            return dbMan.ExecuteReader("SELECT PID, Name FROM PROJECT ORDER BY Name;");
        }

        public DataTable GetJudgeList()
        {
            return dbMan.ExecuteReader("SELECT JID, Fname + ' ' + Lname AS FullName FROM JUDGE ORDER BY Fname;");
        }

        public DataTable GetTeamList()
        {
            string query = "SELECT T.Team_ID, 'Team ' + CAST(T.Team_ID AS VARCHAR(10)) + ' - ' + P.Name AS TeamName " +
                           "FROM TEAM T INNER JOIN PROJECT P ON P.Team_ID = T.Team_ID ORDER BY T.Team_ID;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetHallList()
        {
            string query = "SELECT Building, [Floor], Hall_No, Building + ' - Floor ' + CAST([Floor] AS VARCHAR(10)) + ' - ' + Hall_No AS HallName " +
                           "FROM HALL ORDER BY Building, [Floor], Hall_No;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetOrganizerList()
        {
            return dbMan.ExecuteReader("SELECT OID, Name FROM ORGANIZER ORDER BY Name;");
        }

        public DataTable GetJudgeAssignments()
        {
            string query = "SELECT P.Name AS [Project], J.Fname + ' ' + J.Lname AS [Judge], JS.Grade, JS.[Rank] " +
                           "FROM JUDGES JS INNER JOIN PROJECT P ON JS.PID = P.PID INNER JOIN JUDGE J ON JS.JID = J.JID " +
                           "ORDER BY P.Name, J.Fname;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetScheduleDetails()
        {
            string query = "SELECT S.Team_ID AS [Team], P.Name AS [Project], J.Fname + ' ' + J.Lname AS [Judge], " +
                           "S.Building, S.[Floor], S.Hall_No AS [Hall], CONVERT(VARCHAR(10), S.[Date], 120) AS [Date], S.Time_Slot AS [Time Slot] " +
                           "FROM SCHEDULE S INNER JOIN JUDGE J ON S.JID = J.JID INNER JOIN PROJECT P ON P.Team_ID = S.Team_ID " +
                           "ORDER BY S.[Date], S.Time_Slot, S.Team_ID;";
            return dbMan.ExecuteReader(query);
        }

        public int AddSchedule(int teamId, int judgeId, string building, int floor, string hallNo, DateTime date, string timeSlot)
        {
            string query = "INSERT INTO SCHEDULE (Team_ID, JID, Building, [Floor], Hall_No, [Date], Time_Slot) VALUES (" +
                           teamId + ", " + judgeId + ", '" + building.Replace("'", "''") + "', " + floor + ", '" +
                           hallNo.Replace("'", "''") + "', '" + date.ToString("yyyy-MM-dd") + "', '" + timeSlot.Replace("'", "''") + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int DeleteSchedule(int teamId, int judgeId, string building, int floor, string hallNo)
        {
            string query = "DELETE FROM SCHEDULE WHERE Team_ID = " + teamId + " AND JID = " + judgeId +
                           " AND Building = '" + building.Replace("'", "''") + "' AND [Floor] = " + floor +
                           " AND Hall_No = '" + hallNo.Replace("'", "''") + "';";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable GetPreparations()
        {
            string query = "SELECT O.Name AS [Organizer], PR.Building, PR.[Floor], PR.Hall_No AS [Hall] " +
                           "FROM PREPARE PR INNER JOIN ORGANIZER O ON PR.OID = O.OID " +
                           "ORDER BY PR.Building, PR.[Floor], PR.Hall_No, O.Name;";
            return dbMan.ExecuteReader(query);
        }

        public int AddPreparation(int organizerId, string building, int floor, string hallNo)
        {
            string query = "INSERT INTO PREPARE (Building, [Floor], Hall_No, OID) VALUES ('" + building.Replace("'", "''") + "', " +
                           floor + ", '" + hallNo.Replace("'", "''") + "', " + organizerId + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public int DeletePreparation(int organizerId, string building, int floor, string hallNo)
        {
            string query = "DELETE FROM PREPARE WHERE OID = " + organizerId + " AND Building = '" + building.Replace("'", "''") +
                           "' AND [Floor] = " + floor + " AND Hall_No = '" + hallNo.Replace("'", "''") + "';";
            return dbMan.ExecuteNonQuery(query);
        }

        public int InsertStudent(int sid, string fname, string lname, int age, string email, string password, string grade, string governorate, string street, string ceeb)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            string query = "INSERT INTO STUDENT (SID, Fname, Lname, Age, Email, PasswordHash, Grade, Governorate, Street, School_CEEB) "
                + "Values (" + sid + ",'" + fname + "','" + lname + "'," + age + ",'" + email + "','" + hash + "','" + grade + "','" + governorate + "','" + street + "','" + ceeb + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int InsertStudentPhone(int sid, string phone)
        {
            string query = "INSERT INTO STUDENT_PHONE (SID, Phone) Values (" + sid + ",'" + phone + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int AddAdmin(string name, string password)
        {
            string safeName = name.Replace("'", "''");
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            string query = "INSERT INTO ADMIN (Name, PasswordHash) VALUES ('" + safeName + "', '" + hash + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int ChangeAdminPassword(int adminId, string oldPassword, string newPassword)
        {
            DataTable dt = dbMan.ExecuteReader("SELECT PasswordHash FROM ADMIN WHERE AID = " + adminId + ";");
            if (dt == null || !PasswordMatches(oldPassword, dt.Rows[0]["PasswordHash"] as string)) return 0;

            string hash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            string query = "UPDATE ADMIN SET PasswordHash = '" + hash + "' WHERE AID = " + adminId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        private static bool PasswordMatches(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;

            if (stored.StartsWith("$2"))
            {
                try { return BCrypt.Net.BCrypt.Verify(password, stored); }
                catch { return false; }
            }

            using (SHA256 sha = SHA256.Create())
            {
                string hex = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(password))).Replace("-", "");
                return string.Equals(hex, stored, StringComparison.OrdinalIgnoreCase);
            }
        }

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
            string query = "SELECT * FROM JUDGE;";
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



        public int CountProjects()
        {
            string query = "SELECT COUNT(*) FROM PROJECT;";
            return (int)dbMan.ExecuteScalar(query);
        }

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

            return dbMan.ExecuteNonQuery(query);
        }
    }
}

