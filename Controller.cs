using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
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


        public void TerminateConnection()
        {
            dbMan.CloseConnection();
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



        public DataTable GetStudent(int sid)
        {
            string query = "SELECT Fname, Lname, Age, Email, Grade, Governorate, Street "
                         + " FROM STUDENT WHERE SID = " + sid + ";";
            return dbMan.ExecuteReader(query);
        }
        public int CountEmailUsedByOthers(string email, int sid)
        {
            string query = "SELECT COUNT(*) FROM STUDENT WHERE Email = '" + email
                         + "' AND SID <> " + sid + ";";
            return (int)dbMan.ExecuteScalar(query);
        }

        public int UpdateStudent(int sid, string fn, string ln, int age, string email,
                         string grade, string gov, string street)
        {
            string govValue = gov == "" ? "NULL" : "'" + gov + "'";
            string streetValue = street == "" ? "NULL" : "'" + street + "'";

            string query = "UPDATE STUDENT SET "
                         + "Fname = '" + fn + "', "
                         + "Lname = '" + ln + "', "
                         + "Age = " + age + ", "
                         + "Email = '" + email + "', "
                         + "Grade = " + grade + ", "
                         + "Governorate = " + govValue + ", "
                         + "Street = " + streetValue + ""
                         + "WHERE SID = " + sid + ";";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable GetFullSchedule()
        {
            string query =
                "SELECT DISTINCT S.Team_ID AS [Team], "
              + "P.Name AS [Project], "
              + "S.Building AS [Building], S.[Floor] AS [Floor], S.Hall_No AS [Hall], "
              + "S.[Date] AS [Date], S.Time_Slot AS [Time], "
              + "SC.Name AS [School] "
              + "FROM SCHEDULE S "
              + "JOIN TEAM T ON T.Team_ID = S.Team_ID "
              + "JOIN STUDENT L ON L.SID = T.Leader_SID "           // the team leader
              + "JOIN SCHOOL SC ON SC.CEEB = L.School_CEEB "        // the leader's school
              + "LEFT JOIN PROJECT P ON P.Team_ID = S.Team_ID "     // LEFT: show teams with no project yet
              + "ORDER BY [Date], [Time], [Team];";
            return dbMan.ExecuteReader(query);
        }

        // ---------------------------------------------------------------
        // 2) STUDENT: the judges of the student's own team
        //    (name, field, email, degree). null if no judge is assigned yet.
        // ---------------------------------------------------------------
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

        // ---------------------------------------------------------------
        // 3) TEACHER: one row per supervised team, with up to 3 judges side by side.
        //    Result columns: Team, Project, Judge1, Judge2, Judge3
        //    Each judge cell has 4 lines: name / field / email / degree.
        //    The pivot (rows -> columns) is done here in C#, because SQL gives one row per judge.
        // ---------------------------------------------------------------
        public DataTable GetTeamsJudgesForTeacher(int tid)
        {
            // LEFT JOINs: a team with no judge yet still appears (its judge cells stay empty)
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

                // maximum 3 judges per team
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

        // Is this student the leader of a team?
        public bool IsLeader(int sid)
        {
            string query = "SELECT COUNT(*) FROM TEAM WHERE Leader_SID = " + sid + ";";
            return (int)dbMan.ExecuteScalar(query) > 0;
        }

        // Team mates: Name + Email (null if the team has no members)
        public DataTable GetTeamMembers(int teamId)
        {
            string query = "SELECT Fname + ' ' + Lname AS [Name], Email AS [Email] "
                         + "FROM STUDENT WHERE Team_ID = " + teamId + " ORDER BY SID;";
            return dbMan.ExecuteReader(query);
        }

        // ---------------------------------------------------------------
        // SUPERVISOR INFO  (one row per phone number, the form joins the phones)
        // ---------------------------------------------------------------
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

        // ---------------------------------------------------------------
        // PROJECT (the old description is NOT selected on purpose)
        // ---------------------------------------------------------------

        // The student's team project: Name, Field, Type (null if the team has no project)
        public DataTable GetProjectOfStudent(int sid)
        {
            string query = "SELECT P.PID, P.Name, P.Field, P.Type "
                         + "FROM PROJECT P JOIN STUDENT ST ON ST.Team_ID = P.Team_ID "
                         + "WHERE ST.SID = " + sid + ";";
            return dbMan.ExecuteReader(query);
        }

        // Updates the project of the student's own team.
        // Empty description box = keep the old description.
        public int UpdateProject(int sid, string name, string field, string type, string newDescription)
        {
            string fieldValue = field == "" ? "NULL" : "'" + field + "'";
            string typeValue = type == "" ? "NULL" : "'" + type + "'";
            string descPart = newDescription == ""
                                ? ""
                                : ", [Description] = '" + newDescription + "'";

            string query = "UPDATE PROJECT SET [Name] = '" + name + "', "
                         + "[Field] = " + fieldValue + ", "
                         + "[Type] = " + typeValue + descPart + " "
                         + "WHERE Team_ID = (SELECT Team_ID FROM STUDENT WHERE SID = " + sid + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        // ---------------------------------------------------------------
        // EVALUATION: only judges who already gave a grade (null = not available yet)
        // ---------------------------------------------------------------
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

        // ---------------------------------------------------------------
        // LEADER ONLY
        // ---------------------------------------------------------------

        // Team notes. Returns null if this student is not a leader, "" if there are no notes.
        public string GetTeamNotes(int leaderSid)
        {
            string query = "SELECT Notes FROM TEAM WHERE Leader_SID = " + leaderSid + ";";
            DataTable dt = dbMan.ExecuteReader(query);
            if (dt == null) return null;
            return dt.Rows[0]["Notes"].ToString();
        }

        // Students OF THE LEADER'S SCHOOL whose email OR full name ("Omar Khaled") equals the text
        // (a student from another school is simply not found)
        public DataTable FindStudentByNameOrEmail(int leaderSid, string text)
        {
            string t = text;
            string query = "SELECT SID, Fname, Lname, Team_ID FROM STUDENT "
                         + "WHERE (Email = '" + t + "' OR Fname + ' ' + Lname = '" + t + "') "
                         + "AND School_CEEB = (SELECT School_CEEB FROM STUDENT WHERE SID = " + leaderSid + ");";
            return dbMan.ExecuteReader(query);
        }

        // Same, but only inside the leader's own team (used to remove a member)
        public DataTable FindMemberOfLeaderTeam(int leaderSid, string text)
        {
            string t = text;
            string query = "SELECT SID, Fname, Lname FROM STUDENT "
                         + "WHERE (Email = '" + t + "' OR Fname + ' ' + Lname = '" + t + "') "
                         + "AND Team_ID = (SELECT Team_ID FROM TEAM WHERE Leader_SID = " + leaderSid + ");";
            return dbMan.ExecuteReader(query);
        }

        // Adds a student who has no team to the leader's team.
        // The checks are inside the SQL: nothing changes if leaderSid is not a leader,
        // or if the new student is from a different school than the leader.
        public int AddMemberToTeam(int leaderSid, int newSid)
        {
            string query = "UPDATE STUDENT "
                         + "SET Team_ID = (SELECT Team_ID FROM TEAM WHERE Leader_SID = " + leaderSid + ") "
                         + "WHERE SID = " + newSid + " AND Team_ID IS NULL "
                         + "AND School_CEEB = (SELECT School_CEEB FROM STUDENT WHERE SID = " + leaderSid + ") "
                         + "AND EXISTS (SELECT 1 FROM TEAM WHERE Leader_SID = " + leaderSid + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        // Removes a member from the leader's team (the leader himself can not be removed).
        public int RemoveMemberFromTeam(int leaderSid, int memberSid)
        {
            string query = "UPDATE STUDENT SET Team_ID = NULL "
                         + "WHERE SID = " + memberSid + " AND SID <> " + leaderSid + " "
                         + "AND Team_ID = (SELECT Team_ID FROM TEAM WHERE Leader_SID = " + leaderSid + ");";
            return dbMan.ExecuteNonQuery(query);
        }

        public int CreateTeam(int leaderSid, List<int> memberSids, string notes,
                              string name, string field, string type, string description)
        {
            string ids = leaderSid + ", " + string.Join(", ", memberSids);
            int count = memberSids.Count + 1;   // members + leader

            string query =
                "SET XACT_ABORT ON; "   // any SQL error undoes everything
              + "BEGIN TRANSACTION; "
              + "DECLARE @team INT = (SELECT ISNULL(MAX(Team_ID), 0) + 1 FROM TEAM WITH (UPDLOCK, HOLDLOCK)); "
              + "DECLARE @pid INT = (SELECT ISNULL(MAX(PID), 0) + 1 FROM PROJECT WITH (UPDLOCK, HOLDLOCK)); "
              + "DECLARE @ceeb CHAR(6) = (SELECT School_CEEB FROM STUDENT WHERE SID = " + leaderSid + "); "
              + "INSERT INTO TEAM (Team_ID, Leader_SID, Notes) "
              + "VALUES (@team, " + leaderSid + ", " + SqlText(notes) + "); "
              + "UPDATE STUDENT SET Team_ID = @team "
              + "WHERE SID IN (" + ids + ") AND Team_ID IS NULL AND School_CEEB = @ceeb; "
              // every student must have been added, otherwise cancel
              + "IF @@ROWCOUNT = " + count + " "
              + "BEGIN "
              + "INSERT INTO PROJECT (PID, Name, Field, Type, Team_ID, Description) "
              + "VALUES (@pid, " + SqlText(name) + ", " + SqlText(field) + ", " + SqlText(type)
              + ", @team, " + SqlText(description) + "); "
              + "COMMIT; SELECT @team; "
              + "END "
              + "ELSE BEGIN ROLLBACK; SELECT 0; END";

            object result = dbMan.ExecuteScalar(query);
            if (result == null || result == DBNull.Value) return 0;
            return Convert.ToInt32(result);
        }

        // Turns typed text into a safe SQL value ('text' or NULL)
        private static string SqlText(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "NULL";
            return "'" + value.Trim().Replace("'", "''") + "'";
        }


    }
}