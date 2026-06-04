using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FootballManager
{
    public partial class StatsForm : Form
    {
        private DataGridView gridStats;

        public StatsForm()
        {
            // Изтриваме InitializeComponent(); ако дава грешка, тъй като правим ръчен UI
            SetupUI();
            LoadTopScorers();
            Theme.Apply(this);
        }

        private void SetupUI()
        {
            this.Text = "Топ Голмайстори";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label()
            {
                Text = "ТОП 10 ГОЛМАЙСТОРИ",
                Location = new Point(20, 20),
                Font = new Font("Arial", 14, FontStyle.Bold),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            gridStats = new DataGridView()
            {
                Location = new Point(20, 60),
                Size = new Size(540, 360),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(gridStats);
        }

        private void LoadTopScorers()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    // ПРАВИЛНАТА ЗАЯВКА: Сортираме по COUNT(g.GoalId), а не по 'Голове' в кавички!
                    string sql = @"
                        SELECT TOP 10 
                            CONCAT(p.FirstName, ' ', p.LastName) AS [Играч], 
                            c.Name AS [Клуб], 
                            COUNT(g.GoalId) AS [Голове]
                        FROM Goals g
                        JOIN Players p ON g.PlayerId = p.PlayerId
                        LEFT JOIN Clubs c ON p.CurrentClubId = c.ClubId
                        GROUP BY p.FirstName, p.LastName, c.Name
                        ORDER BY COUNT(g.GoalId) DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gridStats.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на статистика: " + ex.Message);
            }
        }
    }
}