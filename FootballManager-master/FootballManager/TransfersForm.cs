using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FootballManager
{
    public partial class TransfersForm : Form
    {
        private TransfersRepository _transfersRepo = new TransfersRepository();
        private ComboBox cboHistoryFilter;

        private ComboBox comboPlayers, comboToClub;
        private TextBox txtCurrentClub, txtFee;
        private DataGridView gridHistory;
        private Button btnTransfer;

        private int currentClubId = 0;

        public TransfersForm()
        {
            InitializeComponent();
            SetupUI();
            LoadPlayers();
            LoadClubs();
            LoadTransferHistory();
            Theme.Apply(this);
        }

        private void SetupUI()
        {
            this.Text = "Трансферен център";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Лява част - Извършване на трансфер
            Label lblTitle = new Label() { Text = "Нов Трансфер", Location = new Point(20, 20), Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true };
            this.Controls.Add(lblTitle);

            Label lblP = new Label() { Text = "Избери Играч:", Location = new Point(20, 60), AutoSize = true };
            comboPlayers = new ComboBox() { Location = new Point(20, 85), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            comboPlayers.SelectedIndexChanged += ComboPlayers_SelectedIndexChanged;
            this.Controls.Add(lblP); this.Controls.Add(comboPlayers);

            Label lblOld = new Label() { Text = "Текущ Отбор (От):", Location = new Point(20, 130), AutoSize = true };
            txtCurrentClub = new TextBox() { Location = new Point(20, 155), Width = 250, ReadOnly = true, BackColor = Color.WhiteSmoke };
            this.Controls.Add(lblOld); this.Controls.Add(txtCurrentClub);

            Label lblNew = new Label() { Text = "Нов Отбор (Към):", Location = new Point(20, 200), AutoSize = true };
            comboToClub = new ComboBox() { Location = new Point(20, 225), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(lblNew); this.Controls.Add(comboToClub);

            Label lblFee = new Label() { Text = "Трансферна сума (€):", Location = new Point(20, 270), AutoSize = true };
            txtFee = new TextBox() { Location = new Point(20, 295), Width = 150, Text = "0" };
            this.Controls.Add(lblFee); this.Controls.Add(txtFee);

            btnTransfer = new Button() { Text = "ПОДПИШИ", Location = new Point(20, 350), Width = 250, Height = 50, BackColor = Color.LightGreen, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnTransfer.Click += BtnTransfer_Click;
            this.Controls.Add(btnTransfer);

            // Дясна част - История
            Label lblHist = new Label() { Text = "История на трансферите", Location = new Point(320, 20), Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true };
            this.Controls.Add(lblHist);

            Label lblFilterHist = new Label() { Text = "Филтър по клуб:", Location = new Point(320, 65), AutoSize = true };
            cboHistoryFilter = new ComboBox() { Location = new Point(430, 62), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cboHistoryFilter.SelectedIndexChanged += (s, e) => LoadTransferHistory();

            this.Controls.Add(lblFilterHist);
            this.Controls.Add(cboHistoryFilter);

            gridHistory = new DataGridView()
            {
                Location = new Point(320, 105),
                Size = new Size(540, 430),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(gridHistory);
        }

        private void LoadPlayers()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    string sql = "SELECT PlayerId, CONCAT(FirstName, ' ', LastName) as FullName, CurrentClubId FROM Players WHERE IsActive = 1 ORDER BY LastName";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboPlayers.DataSource = dt;
                    comboPlayers.DisplayMember = "FullName";
                    comboPlayers.ValueMember = "PlayerId";
                }
            }
            catch (Exception ex) { MessageBox.Show("Грешка при зареждане на играчи: " + ex.Message); }
        }

        private void LoadClubs()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT ClubId, Name FROM Clubs ORDER BY Name", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboToClub.DataSource = dt;
                    comboToClub.DisplayMember = "Name";
                    comboToClub.ValueMember = "ClubId";

                    DataTable dtFilter = dt.Copy();
                    DataRow row = dtFilter.NewRow();
                    row["ClubId"] = DBNull.Value;
                    row["Name"] = "-- Всички клубове --";
                    dtFilter.Rows.InsertAt(row, 0);

                    cboHistoryFilter.DataSource = dtFilter;
                    cboHistoryFilter.DisplayMember = "Name";
                    cboHistoryFilter.ValueMember = "ClubId";
                }
            }
            catch (Exception ex) { MessageBox.Show("Грешка при зареждане на клубове: " + ex.Message); }
        }

        private void LoadTransferHistory()
        {
            try
            {
                int? filterClubId = null;
                if (cboHistoryFilter != null && cboHistoryFilter.SelectedValue != null && cboHistoryFilter.SelectedValue != DBNull.Value)
                {
                    if (int.TryParse(cboHistoryFilter.SelectedValue.ToString(), out int parsedId))
                    {
                        filterClubId = parsedId;
                    }
                }

                gridHistory.DataSource = _transfersRepo.GetTransferHistory(filterClubId);
            }
            catch (Exception ex) { MessageBox.Show("Грешка при зареждане на история: " + ex.Message); }
        }

        private void ComboPlayers_SelectedIndexChanged(object sender, EventArgs e)
        {
            // ЗАЩИТА: Проверяваме дали SelectedItem въобще съществува в момента
            if (comboPlayers.SelectedItem == null) return;

            if (comboPlayers.SelectedItem is DataRowView row)
            {
                var val = row["CurrentClubId"];

                if (val != DBNull.Value)
                {
                    currentClubId = Convert.ToInt32(val);

                    using (SqlConnection conn = Db.GetConnection())
                    {
                        SqlCommand cmd = new SqlCommand("SELECT Name FROM Clubs WHERE ClubId=@id", conn);
                        cmd.Parameters.AddWithValue("@id", currentClubId);
                        txtCurrentClub.Text = cmd.ExecuteScalar()?.ToString();
                    }
                }
                else
                {
                    currentClubId = 0;
                    txtCurrentClub.Text = "Свободен агент";
                }
            }
        }

        private void BtnTransfer_Click(object sender, EventArgs e)
        {
            if (comboPlayers.SelectedValue == null || comboToClub.SelectedValue == null)
            {
                MessageBox.Show("Избери играч и нов отбор!"); return;
            }

            // ПОПРАВКА: Безопасно преобразуване на ID-тата към числа
            if (!int.TryParse(comboPlayers.SelectedValue.ToString(), out int playerId) ||
                !int.TryParse(comboToClub.SelectedValue.ToString(), out int newClubId))
            {
                return;
            }

            decimal fee = 0;
            decimal.TryParse(txtFee.Text, out fee);

            if (currentClubId == newClubId)
            {
                MessageBox.Show("Играчът вече е в този клуб! Избери друг.", "Грешка"); return;
            }

            try
            {
                Transfer t = new Transfer
                {
                    PlayerId = playerId,
                    FromClubId = currentClubId == 0 ? (int?)null : currentClubId,
                    ToClubId = newClubId,
                    TransferFee = fee,
                    TransferDate = DateTime.Now
                };

                _transfersRepo.ExecuteTransfer(t);

                MessageBox.Show("Трансферът е успешен!");

                LoadTransferHistory();
                LoadPlayers();

                txtCurrentClub.Clear();
                txtFee.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при трансфера: " + ex.Message);
            }
        }
    }
}