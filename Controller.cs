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
    }
}

