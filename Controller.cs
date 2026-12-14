using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Data.SqlClient;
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
                string query =
                    "SELECT " + roles[i, 1] + " AS Id, PasswordHash "
                  + "FROM " + roles[i, 0] + " "
                  + "WHERE " + roles[i, 2] + " = @id;";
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

        private static string SqlText(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "NULL";
            return "'" + value.Trim().Replace("'", "''") + "'";
        }

        public DataTable GetProjectList()
        {
            string query = "SELECT PID, Name FROM PROJECT ORDER BY Name;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetJudgeList()
        {
            string query = "SELECT JID, Fname + ' ' + Lname AS FullName FROM JUDGE ORDER BY Fname;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetTeamList()
        {
            string query =
                "SELECT T.Team_ID, 'Team ' + CAST(T.Team_ID AS VARCHAR(10)) + ' - ' + P.Name AS TeamName "
              + "FROM TEAM T "
              + "INNER JOIN PROJECT P ON P.Team_ID = T.Team_ID "
              + "ORDER BY T.Team_ID;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetHallList()
        {
            string query =
                "SELECT Building, [Floor], Hall_No, "
              + "Building + ' - Floor ' + CAST([Floor] AS VARCHAR(10)) + ' - ' + Hall_No AS HallName "
              + "FROM HALL "
              + "ORDER BY Building, [Floor], Hall_No;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetOrganizerList()
        {
            string query = "SELECT OID, Name FROM ORGANIZER ORDER BY Name;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetJudgeAssignments()
        {
            string query =
                "SELECT P.Name AS [Project], J.Fname + ' ' + J.Lname AS [Judge], JS.Grade, JS.[Rank] "
              + "FROM JUDGES JS "
              + "INNER JOIN PROJECT P ON JS.PID = P.PID "
              + "INNER JOIN JUDGE J ON JS.JID = J.JID "
              + "ORDER BY P.Name, J.Fname;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetScheduleDetails()
        {
            string query =
                "SELECT S.Team_ID AS [Team], P.Name AS [Project], J.Fname + ' ' + J.Lname AS [Judge], "
              + "S.Building, S.[Floor], S.Hall_No AS [Hall], "
              + "CONVERT(VARCHAR(10), S.[Date], 120) AS [Date], S.Time_Slot AS [Time Slot] "
              + "FROM SCHEDULE S "
              + "INNER JOIN JUDGE J ON S.JID = J.JID "
              + "INNER JOIN PROJECT P ON P.Team_ID = S.Team_ID "
              + "ORDER BY S.[Date], S.Time_Slot, S.Team_ID;";
            return dbMan.ExecuteReader(query);
        }

        public int AddSchedule(int teamId, int judgeId, string building, int floor, string hallNo, DateTime date, string timeSlot)
        {
            string query =
                "INSERT INTO SCHEDULE (Team_ID, JID, Building, [Floor], Hall_No, [Date], Time_Slot) "
              + "VALUES (" + teamId + ", " + judgeId + ", '" + building.Replace("'", "''") + "', " + floor + ", '"
              + hallNo.Replace("'", "''") + "', '" + date.ToString("yyyy-MM-dd") + "', '" + timeSlot.Replace("'", "''") + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int DeleteSchedule(int teamId, int judgeId, string building, int floor, string hallNo)
        {
            string query =
                "DELETE FROM SCHEDULE "
              + "WHERE Team_ID = " + teamId + " AND JID = " + judgeId + " "
              + "AND Building = '" + building.Replace("'", "''") + "' "
              + "AND [Floor] = " + floor + " "
              + "AND Hall_No = '" + hallNo.Replace("'", "''") + "';";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable GetPreparations()
        {
            string query =
                "SELECT O.Name AS [Organizer], PR.Building, PR.[Floor], PR.Hall_No AS [Hall] "
              + "FROM PREPARE PR "
              + "INNER JOIN ORGANIZER O ON PR.OID = O.OID "
              + "ORDER BY PR.Building, PR.[Floor], PR.Hall_No, O.Name;";
            return dbMan.ExecuteReader(query);
        }

        public int AddPreparation(int organizerId, string building, int floor, string hallNo)
        {
            string query =
                "INSERT INTO PREPARE (Building, [Floor], Hall_No, OID) "
              + "VALUES ('" + building.Replace("'", "''") + "', " + floor + ", '" + hallNo.Replace("'", "''") + "', " + organizerId + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public int DeletePreparation(int organizerId, string building, int floor, string hallNo)
        {
            string query =
                "DELETE FROM PREPARE "
              + "WHERE OID = " + organizerId + " "
              + "AND Building = '" + building.Replace("'", "''") + "' "
              + "AND [Floor] = " + floor + " "
              + "AND Hall_No = '" + hallNo.Replace("'", "''") + "';";
            return dbMan.ExecuteNonQuery(query);
        }

        public int InsertStudent(int sid, string fname, string lname, int age, string email, string password, string grade, string governorate, string street, string ceeb)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            string query =
                "INSERT INTO STUDENT (SID, Fname, Lname, Age, Email, PasswordHash, Grade, Governorate, Street, School_CEEB) "
              + "VALUES (" + sid + ", '" + fname + "', '" + lname + "', " + age + ", '" + email + "', '" + hash + "', '"
              + grade + "', '" + governorate + "', '" + street + "', '" + ceeb + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int InsertStudentPhone(int sid, string phone)
        {
            string query = "INSERT INTO STUDENT_PHONE (SID, Phone) VALUES (" + sid + ", '" + phone + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int AddAdmin(string name, string password)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            string query = "INSERT INTO ADMIN (Name, PasswordHash) VALUES ('" + name.Replace("'", "''") + "', '" + hash + "');";
            return dbMan.ExecuteNonQuery(query);
        }

        public int ChangeAdminPassword(int adminId, string oldPassword, string newPassword)
        {
            string selectQuery = "SELECT PasswordHash FROM ADMIN WHERE AID = " + adminId + ";";
            DataTable dt = dbMan.ExecuteReader(selectQuery);
            if (dt == null || !PasswordMatches(oldPassword, dt.Rows[0]["PasswordHash"] as string)) return 0;

            string hash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            string query = "UPDATE ADMIN SET PasswordHash = '" + hash + "' WHERE AID = " + adminId + ";";
            return dbMan.ExecuteNonQuery(query);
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
            string query =
                "SELECT A.Award_Name, A.Value, P.Name "
              + "FROM AWARD A "
              + "JOIN PROJECT P ON A.PID = P.PID;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable SelectResults()
        {
            string query =
                "SELECT P.Name, AVG(J.Grade) AS Average "
              + "FROM JUDGES J "
              + "JOIN PROJECT P ON J.PID = P.PID "
              + "GROUP BY P.Name "
              + "ORDER BY Average DESC;";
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
            string query =
                "UPDATE HALL SET Capacity = " + capacity + " "
              + "WHERE Building = '" + building + "' AND [Floor] = " + floor + " AND Hall_No = '" + hallNo + "';";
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
            string query =
                "SELECT P.PID AS [Project ID], P.Name AS [Project Name], P.Team_ID AS [Team ID], "
              + "P.Field, P.Type, P.Description "
              + "FROM PROJECT P "
              + "INNER JOIN JUDGES J ON P.PID = J.PID "
              + "WHERE J.JID = " + judgeId + ";";
            return dbMan.ExecuteReader(query);
        }

        public int UpdateJudgeEvaluation(int judgeId, int projectId, decimal grade, string feedback, int rank)
        {
            string query =
                "UPDATE JUDGES "
              + "SET Grade = " + grade + ", "
              + "Feedback = '" + feedback.Replace("'", "''") + "', "
              + "[Rank] = " + rank + " "
              + "WHERE JID = " + judgeId + " AND PID = " + projectId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable GetJudgeTeams(int judgeId)
        {
            string query =
                "SELECT T.Team_ID AS [Team ID], T.Leader_SID AS [Leader ID], P.Name AS [Project Name], "
              + "TR.Fname AS [Supervisor First Name], TR.Lname AS [Supervisor Last Name], "
              + "TR.Email AS [Supervisor Email], TR.Subject AS [Supervisor Subject] "
              + "FROM JUDGES J "
              + "INNER JOIN PROJECT P ON J.PID = P.PID "
              + "INNER JOIN TEAM T ON P.Team_ID = T.Team_ID "
              + "INNER JOIN TEACHER TR ON T.Supervisor_TID = TR.TID "
              + "WHERE J.JID = " + judgeId + ";";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetJudgeInfo(int judgeId)
        {
            string query =
                "SELECT JID AS [Judge ID], Fname AS [First Name], Lname AS [Last Name], Email, Field, Degree "
              + "FROM JUDGE "
              + "WHERE JID = " + judgeId + ";";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetFullSchedule(int judgeId)
        {
            string query =
                "SELECT S.Team_ID, S.Building, S.[Floor], S.Hall_No AS [Hall No], S.[Date], S.Time_Slot AS [Time Slot] "
              + "FROM SCHEDULE S "
              + "INNER JOIN JUDGE J ON S.JID = J.JID "
              + "WHERE J.JID = " + judgeId + ";";
            return dbMan.ExecuteReader(query);
        }

        public int UpdateJudgeInfo(int judgeId, string email, string field, string degree, string fname, string lname)
        {
            string query =
                "UPDATE JUDGE "
              + "SET Email = " + SqlText(email) + ", "
              + "Field = " + SqlText(field) + ", "
              + "Degree = " + SqlText(degree) + ", "
              + "Fname = " + SqlText(fname) + ", "
              + "Lname = " + SqlText(lname) + " "
              + "WHERE JID = " + judgeId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public int AddJudgePhone(int judgeId, string phone)
        {
            string query = "INSERT INTO JUDGE_PHONE (JID, Phone) VALUES (" + judgeId + ", " + SqlText(phone) + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable GetStudent(int sid)
        {
            string query =
                "SELECT Fname, Lname, Age, Email, Grade, Governorate, Street "
              + "FROM STUDENT "
              + "WHERE SID = " + sid + ";";
            return dbMan.ExecuteReader(query);
        }

        public int CountEmailUsedByOthers(string email, int sid)
        {
            string query = "SELECT COUNT(*) FROM STUDENT WHERE Email = '" + email + "' AND SID <> " + sid + ";";
            return (int)dbMan.ExecuteScalar(query);
        }

        public int UpdateStudent(int sid, string fn, string ln, int age, string email,
                                 string grade, string gov, string street)
        {
            string govValue = gov == "" ? "NULL" : "'" + gov + "'";
            string streetValue = street == "" ? "NULL" : "'" + street + "'";

            string query =
                "UPDATE STUDENT SET "
              + "Fname = '" + fn + "', "
              + "Lname = '" + ln + "', "
              + "Age = " + age + ", "
              + "Email = '" + email + "', "
              + "Grade = " + grade + ", "
              + "Governorate = " + govValue + ", "
              + "Street = " + streetValue + " "
              + "WHERE SID = " + sid + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        // The whole exhibition schedule (one row per team). Column names match the grid in Exhibition schedule
        public DataTable GetFullSchedule()
        {
            string query =
                "SELECT DISTINCT S.Team_ID AS [Team], P.Name AS [Project], "
              + "S.Building AS [Building], S.[Floor] AS [Floor], S.Hall_No AS [Hall], "
              + "S.[Date] AS [Date], S.Time_Slot AS [Time], SC.Name AS [School] "
              + "FROM SCHEDULE S "
              + "JOIN TEAM T ON T.Team_ID = S.Team_ID "
              + "JOIN STUDENT L ON L.SID = T.Leader_SID "
              + "JOIN SCHOOL SC ON SC.CEEB = L.School_CEEB "
              + "LEFT JOIN PROJECT P ON P.Team_ID = S.Team_ID "
              + "ORDER BY [Date], [Time], [Team];";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetJudgesOfStudentTeam(int sid)
        {
            string query =
                "SELECT DISTINCT J.JID, J.Fname, J.Lname, J.Field, J.Email, J.Degree "
              + "FROM STUDENT ST "
              + "JOIN SCHEDULE S ON S.Team_ID = ST.Team_ID "
              + "JOIN JUDGE J ON J.JID = S.JID "
              + "WHERE ST.SID = " + sid + " "
              + "ORDER BY J.JID;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetTeamsJudgesForTeacher(int tid)
        {
            string query =
                "SELECT DISTINCT T.Team_ID, P.Name AS ProjectName, "
              + "J.JID, J.Fname, J.Lname, J.Field, J.Email, J.Degree "
              + "FROM TEAM T "
              + "LEFT JOIN PROJECT P ON P.Team_ID = T.Team_ID "
              + "LEFT JOIN SCHEDULE S ON S.Team_ID = T.Team_ID "
              + "LEFT JOIN JUDGE J ON J.JID = S.JID "
              + "WHERE T.Supervisor_TID = " + tid + " "
              + "ORDER BY T.Team_ID, J.JID;";

            DataTable raw = dbMan.ExecuteReader(query);
            if (raw == null) return null;

            DataTable result = new DataTable();
            result.Columns.Add("Team", typeof(int));
            result.Columns.Add("Project", typeof(string));
            result.Columns.Add("Judge1", typeof(string));
            result.Columns.Add("Judge2", typeof(string));
            result.Columns.Add("Judge3", typeof(string));

            DataRow current = null;
            int currentTeam = -1;
            int judgeCount = 0;

            foreach (DataRow r in raw.Rows)
            {
                int team = Convert.ToInt32(r["Team_ID"]);

                if (current == null || team != currentTeam)
                {
                    current = result.NewRow();
                    current["Team"] = team;
                    current["Project"] = r["ProjectName"].ToString();
                    result.Rows.Add(current);
                    currentTeam = team;
                    judgeCount = 0;
                }

                if (r["JID"] != DBNull.Value && judgeCount < 3)
                {
                    judgeCount++;
                    current["Judge" + judgeCount] =
                        r["Fname"] + " " + r["Lname"] + Environment.NewLine
                      + r["Field"] + Environment.NewLine
                      + r["Email"] + Environment.NewLine
                      + r["Degree"];
                }
            }

            return result;
        }

        public int GetTeamIdOfStudent(int sid)
        {
            string query = "SELECT Team_ID FROM STUDENT WHERE SID = " + sid + ";";
            object result = dbMan.ExecuteScalar(query);
            if (result == null || result == DBNull.Value) return 0;
            return Convert.ToInt32(result);
        }

        public bool IsLeader(int sid)
        {
            string query = "SELECT COUNT(*) FROM TEAM WHERE Leader_SID = " + sid + ";";
            return (int)dbMan.ExecuteScalar(query) > 0;
        }

        public DataTable GetTeamMembers(int teamId)
        {
            string query =
                "SELECT Fname + ' ' + Lname AS [Name], Email AS [Email] "
              + "FROM STUDENT "
              + "WHERE Team_ID = " + teamId + " "
              + "ORDER BY SID;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetSupervisor(int sid)
        {
            string query =
                "SELECT TE.Fname, TE.Lname, TE.Email, TE.Subject, SC.Name AS SchoolName, TP.Phone "
              + "FROM STUDENT ST "
              + "JOIN TEAM T ON T.Team_ID = ST.Team_ID "
              + "JOIN TEACHER TE ON TE.TID = T.Supervisor_TID "
              + "JOIN SCHOOL SC ON SC.CEEB = TE.School_CEEB "
              + "LEFT JOIN TEACHER_PHONE TP ON TP.TID = TE.TID "
              + "WHERE ST.SID = " + sid + " "
              + "ORDER BY TP.Phone;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetProjectOfStudent(int sid)
        {
            string query =
                "SELECT P.PID, P.Name, P.Field, P.Type "
              + "FROM PROJECT P "
              + "JOIN STUDENT ST ON ST.Team_ID = P.Team_ID "
              + "WHERE ST.SID = " + sid + ";";
            return dbMan.ExecuteReader(query);
        }

        public int UpdateProject(int sid, string name, string field, string type, string newDescription)
        {
            string fieldValue = field == "" ? "NULL" : "'" + field + "'";
            string typeValue = type == "" ? "NULL" : "'" + type + "'";
            string descPart = newDescription == "" ? "" : ", [Description] = '" + newDescription + "'";

            string query =
                "UPDATE PROJECT SET "
              + "[Name] = '" + name + "', "
              + "[Field] = " + fieldValue + ", "
              + "[Type] = " + typeValue + descPart + " "
              + "WHERE Team_ID = (SELECT Team_ID FROM STUDENT WHERE SID = " + sid + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable GetEvaluationOfStudentTeam(int sid)
        {
            string query =
                "SELECT J.Fname, J.Lname, JS.Grade, JS.Feedback "
              + "FROM STUDENT ST "
              + "JOIN PROJECT P ON P.Team_ID = ST.Team_ID "
              + "JOIN JUDGES JS ON JS.PID = P.PID "
              + "JOIN JUDGE J ON J.JID = JS.JID "
              + "WHERE ST.SID = " + sid + " AND JS.Grade IS NOT NULL "
              + "ORDER BY J.JID;";
            return dbMan.ExecuteReader(query);
        }

        public string GetTeamNotes(int leaderSid)
        {
            string query = "SELECT Notes FROM TEAM WHERE Leader_SID = " + leaderSid + ";";
            DataTable dt = dbMan.ExecuteReader(query);
            if (dt == null) return null;
            return dt.Rows[0]["Notes"].ToString();
        }

        public DataTable FindStudentByNameOrEmail(int leaderSid, string text)
        {
            string query =
                "SELECT SID, Fname, Lname, Team_ID "
              + "FROM STUDENT "
              + "WHERE (Email = '" + text + "' OR Fname + ' ' + Lname = '" + text + "') "
              + "AND School_CEEB = (SELECT School_CEEB FROM STUDENT WHERE SID = " + leaderSid + ");";
            return dbMan.ExecuteReader(query);
        }

        public DataTable FindMemberOfLeaderTeam(int leaderSid, string text)
        {
            string query =
                "SELECT SID, Fname, Lname "
              + "FROM STUDENT "
              + "WHERE (Email = '" + text + "' OR Fname + ' ' + Lname = '" + text + "') "
              + "AND Team_ID = (SELECT Team_ID FROM TEAM WHERE Leader_SID = " + leaderSid + ");";
            return dbMan.ExecuteReader(query);
        }

        public int AddMemberToTeam(int leaderSid, int newSid)
        {
            string query =
                "UPDATE STUDENT "
              + "SET Team_ID = (SELECT Team_ID FROM TEAM WHERE Leader_SID = " + leaderSid + ") "
              + "WHERE SID = " + newSid + " AND Team_ID IS NULL "
              + "AND School_CEEB = (SELECT School_CEEB FROM STUDENT WHERE SID = " + leaderSid + ") "
              + "AND EXISTS (SELECT 1 FROM TEAM WHERE Leader_SID = " + leaderSid + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        // ================= TEAMS (student side) =================

        // 0 when the student has no team
        public int GetTeamIdOfStudent(int sid)
        {
            object o = dbMan.ExecuteScalar("SELECT Team_ID FROM STUDENT WHERE SID = " + sid + ";");
            return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
        }

        public bool IsLeader(int sid)
        {
            object o = dbMan.ExecuteScalar("SELECT COUNT(*) FROM TEAM WHERE Leader_SID = " + sid + ";");
            return o != null && o != DBNull.Value && Convert.ToInt32(o) > 0;
        }

        public DataTable GetTeamMembers(int teamId)
        {
            string query =
                "SELECT Fname + ' ' + Lname AS [Name], Email "
              + "FROM STUDENT "
              + "WHERE Team_ID = " + teamId + " "
              + "ORDER BY Fname, Lname;";
            return dbMan.ExecuteReader(query);
        }

        public int RemoveMemberFromTeam(int leaderSid, int memberSid)
        {
            string query =
                "UPDATE STUDENT SET Team_ID = NULL "
              + "WHERE SID = " + memberSid + " AND SID <> " + leaderSid + " "
              + "AND Team_ID = (SELECT Team_ID FROM TEAM WHERE Leader_SID = " + leaderSid + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        // Creates the team and its project, puts the leader and members in the team. Returns the Team_ID (0 = failed)
        public int CreateTeam(int leaderSid, List<int> members, string notes,
                              string projectName, string field, string type, string description)
        {
            int teamId = Convert.ToInt32(dbMan.ExecuteScalar("SELECT ISNULL(MAX(Team_ID), 0) + 1 FROM TEAM;"));
            int projectId = Convert.ToInt32(dbMan.ExecuteScalar("SELECT ISNULL(MAX(PID), 0) + 1 FROM PROJECT;"));

            string query =
                "INSERT INTO TEAM (Team_ID, Leader_SID, Notes) VALUES (" + teamId + ", " + leaderSid + ", " + SqlText(notes) + ");";
            if (dbMan.ExecuteNonQuery(query) == 0) return 0;

            string ids = leaderSid.ToString();
            foreach (int m in members) ids += ", " + m;
            dbMan.ExecuteNonQuery("UPDATE STUDENT SET Team_ID = " + teamId + " WHERE SID IN (" + ids + ");");

            query =
                "INSERT INTO PROJECT (PID, [Name], [Field], [Type], [Description], Team_ID) VALUES ("
              + projectId + ", " + SqlText(projectName) + ", " + SqlText(field) + ", "
              + SqlText(type) + ", " + SqlText(description) + ", " + teamId + ");";
            dbMan.ExecuteNonQuery(query);

            return teamId;
        }

        // ================= TEACHER =================

        public DataTable GetTeacherInfo(int teacherId)
        {
            string query =
                "SELECT TID AS [Teacher ID], Fname AS [First Name], Lname AS [Last Name], Email, Subject "
              + "FROM TEACHER "
              + "WHERE TID = " + teacherId + ";";
            return dbMan.ExecuteReader(query);
        }

        public int UpdateTeacherInfo(int teacherId, string fname, string lname, string email, string subject)
        {
            string query =
                "UPDATE TEACHER "
              + "SET Fname = " + SqlText(fname) + ", "
              + "Lname = " + SqlText(lname) + ", "
              + "Email = " + SqlText(email) + ", "
              + "Subject = " + SqlText(subject) + " "
              + "WHERE TID = " + teacherId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public int AddTeacherPhone(int teacherId, string phone)
        {
            string query = "INSERT INTO TEACHER_PHONE (TID, Phone) VALUES (" + teacherId + ", " + SqlText(phone) + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        // Teams that have no supervisor yet (fills the "Add Team" combo box)
        public DataTable GetUnassignedTeams()
        {
            string query = "SELECT Team_ID FROM TEAM WHERE Supervisor_TID IS NULL ORDER BY Team_ID;";
            return dbMan.ExecuteReader(query);
        }

        public int AssignTeacherToTeam(int teamId, int teacherId)
        {
            string query =
                "UPDATE TEAM SET Supervisor_TID = " + teacherId + " "
              + "WHERE Team_ID = " + teamId + " AND Supervisor_TID IS NULL;";
            return dbMan.ExecuteNonQuery(query);
        }

        // The grid needs a "Team ID" column (the Add Note button reads it)
        public DataTable GetTeacherTeams(int teacherId)
        {
            string query =
                "SELECT T.Team_ID AS [Team ID], T.Leader_SID AS [Leader ID], T.Notes AS [Notes] "
              + "FROM TEAM T "
              + "WHERE T.Supervisor_TID = " + teacherId + " "
              + "ORDER BY T.Team_ID;";
            return dbMan.ExecuteReader(query);
        }

        public DataTable GetTeamsProjects(int teacherId)
        {
            string query =
                "SELECT T.Team_ID AS [Team ID], P.PID AS [Project ID], P.Name AS [Project Name], "
              + "P.Field, P.Type, P.Description "
              + "FROM TEAM T "
              + "INNER JOIN PROJECT P ON P.Team_ID = T.Team_ID "
              + "WHERE T.Supervisor_TID = " + teacherId + " "
              + "ORDER BY T.Team_ID;";
            return dbMan.ExecuteReader(query);
        }

        // Adds the note after the existing notes; only works for a team this teacher supervises
        public int UpdateTeamNotes(int teacherId, int teamId, string note)
        {
            string text = SqlText(note);
            string query =
                "UPDATE TEAM SET Notes = CASE WHEN Notes IS NULL OR Notes = '' THEN " + text + " "
              + "ELSE Notes + CHAR(13) + CHAR(10) + " + text + " END "
              + "WHERE Team_ID = " + teamId + " AND Supervisor_TID = " + teacherId + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        // Teacher form grid: every judge scheduled for the teacher's teams
        public DataTable GetTeacherTeamsJudgesInfo(int teacherId)
        {
            string query =
                "SELECT DISTINCT T.Team_ID AS [Team ID], P.Name AS [Project Name], "
              + "J.Fname + ' ' + J.Lname AS [Judge], J.Field AS [Judge Field], "
              + "J.Email AS [Judge Email], J.Degree AS [Judge Degree] "
              + "FROM TEAM T "
              + "LEFT JOIN PROJECT P ON P.Team_ID = T.Team_ID "
              + "INNER JOIN SCHEDULE S ON S.Team_ID = T.Team_ID "
              + "INNER JOIN JUDGE J ON J.JID = S.JID "
              + "WHERE T.Supervisor_TID = " + teacherId + " "
              + "ORDER BY T.Team_ID;";
            return dbMan.ExecuteReader(query);
        }

        // Exhibition schedule form (teacher): one row per team with up to 3 judges in Judge1..Judge3
        public DataTable GetTeamsJudgesForTeacher(int teacherId)
        {
            string query =
                "SELECT T.Team_ID AS [Team], P.Name AS [Project], "
              + "MAX(CASE WHEN JD.rn = 1 THEN JD.FullName END) AS [Judge1], "
              + "MAX(CASE WHEN JD.rn = 2 THEN JD.FullName END) AS [Judge2], "
              + "MAX(CASE WHEN JD.rn = 3 THEN JD.FullName END) AS [Judge3] "
              + "FROM TEAM T "
              + "LEFT JOIN PROJECT P ON P.Team_ID = T.Team_ID "
              + "LEFT JOIN ( "
              + "    SELECT X.Team_ID, X.Fname + ' ' + X.Lname AS FullName, "
              + "           ROW_NUMBER() OVER (PARTITION BY X.Team_ID ORDER BY X.JID) AS rn "
              + "    FROM (SELECT DISTINCT S.Team_ID, J.JID, J.Fname, J.Lname "
              + "          FROM SCHEDULE S INNER JOIN JUDGE J ON J.JID = S.JID) X "
              + ") JD ON JD.Team_ID = T.Team_ID "
              + "WHERE T.Supervisor_TID = " + teacherId + " "
              + "GROUP BY T.Team_ID, P.Name "
              + "ORDER BY T.Team_ID;";
            return dbMan.ExecuteReader(query);
        }

    }
}