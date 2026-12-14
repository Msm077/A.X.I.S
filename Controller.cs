using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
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
        S.Fname  AS [Leader First Name],
        S.Lname AS [Leader Last Name],
        P.Name AS [Project Name],
        TR.Fname AS [Supervisor First Name],
        TR.Lname AS [Supervisor Last Name],
        TR.Email AS [Supervisor Email],
        TR.Subject AS [Supervisor Subject]
    FROM JUDGES J
    INNER JOIN PROJECT P ON J.PID = P.PID
    INNER JOIN TEAM T ON P.Team_ID = T.Team_ID
    INNER JOIN STUDENT S ON T.Leader_SID = S.SID
    INNER JOIN TEACHER TR ON T.Supervisor_TID = TR.TID
    WHERE J.JID = {judgeId};";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetJudgeInfo(int judgeId)
        {
            string query = $@"
        SELECT 
            Fname AS [First Name],
            Lname AS [Last Name],
            Email ,
            Field ,
            Degree 
        FROM JUDGE
        WHERE JID = {judgeId};";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetFullSchedule()
        {
            string query = @"
        SELECT 
            S.Team_ID AS [Team ID],
            J.Fname AS [Judge First Name],
            J.Lname AS [Judge Last Name],
            S.Building,
            S.Floor,
            S.Hall_No ,
            S.Date,
            S.Time_Slot 
        FROM SCHEDULE S
        INNER JOIN JUDGE J ON S.JID = J.JID;";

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
        public int UpdateTeacherInfo(int teacherId, string email, string subject, string fname, string lname)
        {
            string emailVal = string.IsNullOrWhiteSpace(email) ? "NULL" : $"'{email.Replace("'", "''")}'";
            string subjectVal = string.IsNullOrWhiteSpace(subject) ? "NULL" : $"'{subject.Replace("'", "''")}'";
            string fnameVal = string.IsNullOrWhiteSpace(fname) ? "NULL" : $"'{fname.Replace("'", "''")}'";
            string lnameVal = string.IsNullOrWhiteSpace(lname) ? "NULL" : $"'{lname.Replace("'", "''")}'";


            string query = $@"
        UPDATE TEACHER
        SET Email = {emailVal},
            Subject = {subjectVal},
            Fname={fnameVal},
            Lname={lnameVal}
        WHERE TID = {teacherId};";

            return dbMan.ExecuteNonQuery(query);
        }
        public int AddTeacherPhone(int teacherId, string phone)
        {
            string safePhone = phone.Replace("'", "''").Trim();

            string query = $@"
        INSERT INTO TEACHER_PHONE (TID, Phone)
        VALUES ({teacherId}, '{safePhone}');";

            return dbMan.ExecuteNonQuery(query);
        }
        
        public DataTable GetTeamsProjects(int teacherId)
        {
            string query = $@"
        SELECT 
            T.Team_ID AS [Team ID],
            P.Name AS [Project Name],
            P.Field AS [Project Field],
            P.Type AS [Project Type],
            JS.Grade,
            JS.Rank,
            JS.Feedback
        FROM TEAM T
        INNER JOIN PROJECT P ON T.Team_ID = P.Team_ID
        INNER JOIN JUDGES JS ON P.PID = JS.PID
        WHERE T.Supervisor_TID = {teacherId};";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetTeacherTeams(int teacherId)
        {
            string query = $@"
           SELECT 
         T.Team_ID AS [Team ID],
         S.Fname  AS [Leader First Name],
         S.Lname AS [Leader Last Name],
         P.Name AS [Project Name]
       FROM TEAM T
       INNER JOIN STUDENT S ON T.Leader_SID = S.SID
       LEFT JOIN PROJECT P ON T.Team_ID = P.Team_ID
       WHERE T.Supervisor_TID = {teacherId};";

            return dbMan.ExecuteReader(query);
        }
        public int UpdateTeamNotes(int teacherId, int teamId,string Note)
        {
            string safeNote = Note.Replace("'", "''");

            string query = $@"
        UPDATE TEAM
        SET Notes = {Note}
        WHERE Supervisor_TID = {teacherId} AND Team_ID = {teamId};";

            return dbMan.ExecuteNonQuery(query);
        }
        public DataTable GetTeacherInfo(int teacherId)
        {
            string query = $@"
        SELECT 
            TID AS [Teacher ID],
            Fname AS [First Name],
            Lname AS [Last Name],
            TR.Lname AS [Last Name],
            Email ,
            Subject
        FROM TEACHER
        WHERE TID = {teacherId};";

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetTeacherTeamsJudgesInfo(int teacherId)
        {
            string query = $@"
    SELECT 
        T.Team_ID AS [Team ID],
        S.Fname  AS [Leader First Name],
        S.Lname AS [Leader Last Name],
        J.Fname AS [Judge First Name],
        J.Lname AS [Judge Last Name], 
        JG.Email AS [Judge Email],
        JG.Field AS [Judge Field],
        JG.Degree AS [Judge Degree],
      
    FROM TEAM T
    INNER JOIN STUDENT S ON T.Leader_SID = S.SID
    INNER JOIN JUDGES JS ON P.PID = JS.PID
    INNER JOIN JUDGE JG ON JS.JID = JG.JID
    WHERE T.Supervisor_TID = {teacherId};" ;

            return dbMan.ExecuteReader(query);
        }
        public DataTable GetUnassignedTeams()
        {
            string query = @"
        SELECT 
            T.Team_ID  
            FROM TEAM T
        WHERE T.Supervisor_TID IS NULL;";

            return dbMan.ExecuteReader(query);
        }

        public int AssignTeacherToTeam(int teamId, int teacherId)
        {
            string query = $@"
        UPDATE TEAM
        SET Supervisor_TID = {teacherId}
        WHERE Team_ID = {teamId} AND Supervisor_TID IS NULL;";

            return dbMan.ExecuteNonQuery(query);
        }
    }
}

