using DBapplication;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace A.X.I.S
{
    public class Reports : Form
    {
        // title, query (first column = chart label), numeric column to chart
        static readonly string[,] List =
        {
            {"Overview: totals", "SELECT 'Schools' AS Item, COUNT(*) AS Total FROM SCHOOL UNION ALL SELECT 'Teachers', COUNT(*) FROM TEACHER UNION ALL SELECT 'Students', COUNT(*) FROM STUDENT UNION ALL SELECT 'Teams', COUNT(*) FROM TEAM UNION ALL SELECT 'Projects', COUNT(*) FROM PROJECT UNION ALL SELECT 'Judges', COUNT(*) FROM JUDGE UNION ALL SELECT 'Sponsors', COUNT(*) FROM SPONSOR", "Total"},
            {"Overview: top 3 projects", "SELECT TOP 3 p.Name AS Project, CAST(AVG(j.Grade) AS DECIMAL(5,2)) AS Avg_Grade FROM PROJECT p JOIN JUDGES j ON j.PID = p.PID WHERE j.Grade IS NOT NULL GROUP BY p.PID, p.Name ORDER BY Avg_Grade DESC", "Avg_Grade"},
            {"Overview: money", "SELECT 'Sponsorship' AS Item, ISNULL(SUM(Contribution_Amount),0) AS Amount, CAST(AVG(Contribution_Amount) AS DECIMAL(12,2)) AS Average FROM SPONSOR UNION ALL SELECT 'Awards', ISNULL(SUM(Value),0), CAST(AVG(Value) AS DECIMAL(12,2)) FROM AWARD", "Amount"},
            {"Overview: evaluation progress", "SELECT CASE WHEN Grade IS NULL THEN 'Pending' ELSE 'Graded' END AS Status, COUNT(*) AS Evaluations FROM JUDGES GROUP BY CASE WHEN Grade IS NULL THEN 'Pending' ELSE 'Graded' END", "Evaluations"},
            {"Projects: grades", "SELECT p.Name AS Project, COUNT(j.Grade) AS Grades, CAST(AVG(j.Grade) AS DECIMAL(5,2)) AS Avg_Grade, MIN(j.Grade) AS Lowest, MAX(j.Grade) AS Highest FROM PROJECT p LEFT JOIN JUDGES j ON j.PID = p.PID GROUP BY p.PID, p.Name ORDER BY Avg_Grade DESC", "Avg_Grade"},
            {"Projects: by field", "SELECT p.Field, COUNT(DISTINCT p.PID) AS Projects, CAST(AVG(j.Grade) AS DECIMAL(5,2)) AS Avg_Grade FROM PROJECT p LEFT JOIN JUDGES j ON j.PID = p.PID GROUP BY p.Field ORDER BY Projects DESC", "Projects"},
            {"Teams: members", "SELECT 'Team ' + CAST(t.Team_ID AS VARCHAR(10)) AS Team, COUNT(s.SID) AS Members FROM TEAM t LEFT JOIN STUDENT s ON s.Team_ID = t.Team_ID GROUP BY t.Team_ID", "Members"},
            {"Judges: workload", "SELECT j.Fname + ' ' + j.Lname AS Judge, COUNT(d.PID) AS Projects, CAST(AVG(d.Grade) AS DECIMAL(5,2)) AS Avg_Grade_Given FROM JUDGE j LEFT JOIN JUDGES d ON d.JID = j.JID GROUP BY j.JID, j.Fname, j.Lname", "Projects"},
            {"Schools: participation", "SELECT sc.Name AS School, COUNT(s.SID) AS Students, COUNT(DISTINCT s.Team_ID) AS Teams, CAST(AVG(CAST(s.Age AS DECIMAL(5,2))) AS DECIMAL(5,2)) AS Avg_Age FROM SCHOOL sc LEFT JOIN STUDENT s ON s.School_CEEB = sc.CEEB GROUP BY sc.CEEB, sc.Name", "Students"},
            {"Students: by governorate", "SELECT ISNULL(Governorate,'Unknown') AS Governorate, COUNT(*) AS Students FROM STUDENT GROUP BY Governorate ORDER BY Students DESC", "Students"},
            {"Teachers: supervision", "SELECT t.Fname + ' ' + t.Lname AS Teacher, COUNT(m.Team_ID) AS Teams FROM TEACHER t LEFT JOIN TEAM m ON m.Supervisor_TID = t.TID GROUP BY t.TID, t.Fname, t.Lname", "Teams"},
            {"Halls: usage", "SELECT h.Building + ' ' + h.Hall_No AS Hall, h.Capacity, COUNT(DISTINCT CONCAT(s.Team_ID, '|', s.[Date], '|', s.Time_Slot)) AS Sessions FROM HALL h LEFT JOIN SCHEDULE s ON s.Building = h.Building AND s.[Floor] = h.[Floor] AND s.Hall_No = h.Hall_No GROUP BY h.Building, h.[Floor], h.Hall_No, h.Capacity", "Sessions"},
            {"Sponsors: contributions", "SELECT s.Name AS Sponsor, s.Contribution_Type, s.Contribution_Amount, COUNT(a.Award_Name) AS Awards, ISNULL(SUM(a.Value),0) AS Awards_Value FROM SPONSOR s LEFT JOIN AWARD a ON a.Sponsor_ID = s.Sponsor_ID GROUP BY s.Sponsor_ID, s.Name, s.Contribution_Type, s.Contribution_Amount", "Contribution_Amount"}
        };

        readonly Controller controller = new Controller();
        readonly ListBox menu = new ListBox { Left = 15, Top = 15, Width = 220, Height = 590, IntegralHeight = false };
        readonly DataGridView grid = new DataGridView
        {
            Left = 250, Top = 15, Width = 735, Height = 250, ReadOnly = true, AllowUserToAddRows = false,
            RowHeadersVisible = false, BackgroundColor = Color.White,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        readonly Chart chart = new Chart { Left = 250, Top = 280, Width = 735, Height = 325 };

        public Reports()
        {
            Text = "A.X.I.S | Statistics Reports";
            ClientSize = new Size(1000, 620);
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(245, 247, 250);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            chart.ChartAreas.Add(new ChartArea());
            chart.ChartAreas[0].AxisX.Interval = 1;
            chart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            Controls.AddRange(new Control[] { menu, grid, chart });

            for (int i = 0; i < List.GetLength(0); i++) menu.Items.Add(List[i, 0]);
            menu.SelectedIndexChanged += (s, e) => ShowReport(menu.SelectedIndex);
            Load += (s, e) => menu.SelectedIndex = 0;
            FormClosed += (s, e) => controller.TerminateConnection();
        }

        void ShowReport(int i)
        {
            try
            {
                DataTable dt = controller.AdminQuery(List[i, 1]);
                grid.DataSource = dt;
                chart.Series.Clear();
                chart.Titles.Clear();
                chart.Titles.Add(List[i, 0]);
                var series = new Series { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true,
                    Color = Color.FromArgb(75, 190, 220) };
                foreach (DataRow r in dt.Rows)
                    series.Points.AddXY(r[0].ToString(), r[List[i, 2]] == DBNull.Value ? 0 : Convert.ToDouble(r[List[i, 2]]));
                chart.Series.Add(series);
            }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
        }
    }
}
