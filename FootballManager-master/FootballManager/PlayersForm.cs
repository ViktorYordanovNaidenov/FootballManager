using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FootballManager
{

    public partial class PlayersForm : Form
    {
        private PlayersRepository _playersRepo = new PlayersRepository();
        // Създаваме си променливи за новите филтри
        private ComboBox cboClubFilter, cboPositionFilter;
        private TextBox txtSearchName;
        // Контроли
        private DataGridView gridPlayers;
        private TextBox txtFirstName, txtLastName, txtNation, txtKitNum;
        private ComboBox comboPosition, comboClub;
        private DateTimePicker dateBirth;
        private CheckBox chkActive;
        private Button btnSave, btnDelete, btnClear;

        private int selectedPlayerId = 0;

        public PlayersForm()
        {
            InitializeComponent();
            SetupUI();
            LoadClubsIntoCombo(); // Зареждаме клубовете в падащото меню
            LoadPlayers();        // Зареждаме играчите в таблицата
            Theme.Apply(this);
        }

        private void SetupUI()
        {
            this.Text = "Картотека на Футболисти";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            int y = 20;
            // Име и Фамилия
            Label lblFirst = new Label() { Text = "Име:", Location = new Point(20, y), AutoSize = true };
            txtFirstName = new TextBox() { Location = new Point(20, y + 25), Width = 150 };

            Label lblLast = new Label() { Text = "Фамилия:", Location = new Point(180, y), AutoSize = true };
            txtLastName = new TextBox() { Location = new Point(180, y + 25), Width = 150 };

            // Позиция (Падащо меню)
            Label lblPos = new Label() { Text = "Позиция:", Location = new Point(340, y), AutoSize = true };
            comboPosition = new ComboBox() { Location = new Point(340, y + 25), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            comboPosition.Items.AddRange(new string[] { "GK", "DF", "MF", "FW" }); // GK=Вратар, DF=Защитник...

            // Националност
            Label lblNat = new Label() { Text = "Националност:", Location = new Point(450, y), AutoSize = true };
            txtNation = new TextBox() { Location = new Point(450, y + 25), Width = 100 };

            // Клуб (Падащо меню - ще се пълни от базата)
            Label lblClub = new Label() { Text = "Клуб:", Location = new Point(560, y), AutoSize = true };
            comboClub = new ComboBox() { Location = new Point(560, y + 25), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };

            // Номер на фланелка
            Label lblKit = new Label() { Text = "Номер:", Location = new Point(720, y), AutoSize = true };
            txtKitNum = new TextBox() { Location = new Point(720, y + 25), Width = 50 };

            y += 60;
            // Дата на раждане
            Label lblDob = new Label() { Text = "Рождена дата:", Location = new Point(20, y), AutoSize = true };
            dateBirth = new DateTimePicker() { Location = new Point(20, y + 25), Width = 200, Format = DateTimePickerFormat.Short };

            // Активен ли е?
            chkActive = new CheckBox() { Text = "Активен състезател", Location = new Point(240, y + 25), Checked = true, AutoSize = true };

            // Бутони
            btnSave = new Button() { Text = "ЗАПИШИ", Location = new Point(600, y + 20), Width = 100, Height = 35, BackColor = Color.LightGreen };
            btnSave.Click += BtnSave_Click;

            btnDelete = new Button() { Text = "ИЗТРИЙ", Location = new Point(710, y + 20), Width = 100, Height = 35, BackColor = Color.Salmon, Enabled = false };
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button() { Text = "Изчисти", Location = new Point(820, y + 20), Width = 60, Height = 35 };
            btnClear.Click += (s, e) => ClearForm();
            // --- НОВИ КОНТРОЛИ ЗА ФИЛТРИРАНЕ ---
            // --- НОВИ КОНТРОЛИ ЗА ФИЛТРИРАНЕ (ИЗБУТАНИ НАДОЛУ НА Y=155) ---
            Label lblFilterClub = new Label() { Text = "Филтър Клуб:", Location = new Point(20, 155), AutoSize = true };
            cboClubFilter = new ComboBox() { Location = new Point(110, 152), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            cboClubFilter.SelectedIndexChanged += (s, e) => LoadPlayers();

            Label lblFilterPos = new Label() { Text = "Филтър Позиция:", Location = new Point(260, 155), AutoSize = true };
            cboPositionFilter = new ComboBox() { Location = new Point(370, 152), Width = 80, DropDownStyle = ComboBoxStyle.DropDownList };
            cboPositionFilter.Items.AddRange(new string[] { "Всички", "GK", "DF", "MF", "FW" });
            cboPositionFilter.SelectedIndex = 0;
            cboPositionFilter.SelectedIndexChanged += (s, e) => LoadPlayers();

            Label lblSearch = new Label() { Text = "Търси Име:", Location = new Point(470, 155), AutoSize = true };
            txtSearchName = new TextBox() { Location = new Point(550, 152), Width = 120 };
            txtSearchName.TextChanged += (s, e) => LoadPlayers();

            this.Controls.Add(lblFilterClub); this.Controls.Add(cboClubFilter);
            this.Controls.Add(lblFilterPos); this.Controls.Add(cboPositionFilter);
            this.Controls.Add(lblSearch); this.Controls.Add(txtSearchName);

            // --- ТАБЛИЦА (ИЗБУТАНА НАДОЛУ НА Y=195) ---
            gridPlayers = new DataGridView()
            {
                Location = new Point(20, 195), // Даваме място на филтрите над нея
                Size = new Size(840, 350),     // Намаляваме леко височината, за да не излиза от екрана
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false
            };
            gridPlayers.CellClick += GridPlayers_CellClick;
            // Добавяне на контролите
            this.Controls.Add(lblFirst); this.Controls.Add(txtFirstName);
            this.Controls.Add(lblLast); this.Controls.Add(txtLastName);
            this.Controls.Add(lblPos); this.Controls.Add(comboPosition);
            this.Controls.Add(lblNat); this.Controls.Add(txtNation);
            this.Controls.Add(lblClub); this.Controls.Add(comboClub);
            this.Controls.Add(lblKit); this.Controls.Add(txtKitNum);
            this.Controls.Add(lblDob); this.Controls.Add(dateBirth);
            this.Controls.Add(chkActive);
            this.Controls.Add(btnSave); this.Controls.Add(btnDelete); this.Controls.Add(btnClear);
            this.Controls.Add(gridPlayers);
        }

        // Зареждаме списъка с клубове за падащото меню
        private void LoadClubsIntoCombo()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT ClubId, Name FROM Clubs ORDER BY Name", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // 1. Добавяме празен ред "Без клуб" (Свободен агент) най-отгоре
                    DataRow row = dt.NewRow();
                    row["ClubId"] = DBNull.Value;
                    row["Name"] = "-- Свободен агент --";
                    dt.Rows.InsertAt(row, 0);

                    // 2. Правим копие на таблицата за филтъра
                    DataTable dtFilter = dt.Copy();
                    dtFilter.Rows[0]["Name"] = "Всички клубове"; // За филтъра опцията е "Всички"

                    // 3. Закачаме оригиналната таблица към менюто за добавяне/редакция
                    comboClub.DataSource = dt;
                    comboClub.DisplayMember = "Name";
                    comboClub.ValueMember = "ClubId";

                    // 4. Закачаме копието към филтъра
                    cboClubFilter.DataSource = dtFilter;
                    cboClubFilter.DisplayMember = "Name";
                    cboClubFilter.ValueMember = "ClubId";
                }
            }
            catch (Exception ex) { MessageBox.Show("Грешка при зареждане на клубове: " + ex.Message); }
        }

        private void LoadPlayers()
        {
            try
            {
                // Взимаме стойностите от филтрите по безопасен начин
                int? filterClubId = null;

                if (cboClubFilter != null && cboClubFilter.SelectedValue != null)
                {
                    // TryParse ще се провали безопасно, ако стойността е DataRowView, 
                    // и ще се изпълни успешно чак когато WinForms зареди реалните ID-та
                    if (int.TryParse(cboClubFilter.SelectedValue.ToString(), out int parsedId))
                    {
                        filterClubId = parsedId;
                    }
                }

                // Подсигуряваме се, че и останалите контроли са инициализирани
                string filterPos = cboPositionFilter?.SelectedItem?.ToString();
                string search = txtSearchName?.Text;

                // Подаваме ги на репото
                gridPlayers.DataSource = _playersRepo.GetPlayers(filterClubId, filterPos, search);

                // Скриваме ID колоните
                if (gridPlayers.Columns.Contains("PlayerId")) gridPlayers.Columns["PlayerId"].Visible = false;
                if (gridPlayers.Columns.Contains("CurrentClubId")) gridPlayers.Columns["CurrentClubId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на играчите: " + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // --- ВАЛИДАЦИИ (Изискване по задание) ---
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || txtFirstName.Text.Length < 3 ||
                string.IsNullOrWhiteSpace(txtLastName.Text) || txtLastName.Text.Length < 3)
            {
                MessageBox.Show("Името и Фамилията са задължителни и трябва да са поне 3 символа!"); return;
            }

            if (comboPosition.SelectedItem == null)
            {
                MessageBox.Show("Избери позиция!"); return;
            }

            // Валидация за възраст (пример: между 15 и 45 години)
            int age = DateTime.Now.Year - dateBirth.Value.Year;
            if (age < 15 || age > 45)
            {
                MessageBox.Show("Възрастта на играча трябва да е между 15 и 45 години!"); return;
            }

            try
            {
                int? clubId = null;
                if (comboClub.SelectedValue != DBNull.Value && comboClub.SelectedValue != null)
                    clubId = Convert.ToInt32(comboClub.SelectedValue);

                int kit;
                int? kitNumber = int.TryParse(txtKitNum.Text, out kit) ? kit : (int?)null;

                // Сглобяваме DTO обекта
                Player p = new Player
                {
                    PlayerId = selectedPlayerId,
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Position = comboPosition.SelectedItem.ToString(),
                    Nationality = txtNation.Text,
                    BirthDate = dateBirth.Value,
                    CurrentClubId = clubId,
                    KitNumber = kitNumber,
                    IsActive = chkActive.Checked
                };

                if (selectedPlayerId == 0)
                    _playersRepo.AddPlayer(p);
                else
                    _playersRepo.UpdatePlayer(p);

                MessageBox.Show("Играчът е записан успешно!");
                LoadPlayers();
                ClearForm();
            }
            catch (Exception ex) { MessageBox.Show("Грешка при запис: " + ex.Message); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPlayerId == 0) return;
            if (MessageBox.Show("Изтриване на играча?", "Потвърди", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    _playersRepo.DeletePlayer(selectedPlayerId);
                    LoadPlayers();
                    ClearForm();
                }
                catch (Exception ex) { MessageBox.Show("Грешка (може би играчът има статистика в мачове): " + ex.Message); }
            }
        }

        private void GridPlayers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < gridPlayers.Rows.Count)
            {
                var row = gridPlayers.Rows[e.RowIndex];
                if (row.Cells["PlayerId"].Value == DBNull.Value) return;

                selectedPlayerId = Convert.ToInt32(row.Cells["PlayerId"].Value);

                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtNation.Text = row.Cells["Nationality"].Value.ToString();
                txtKitNum.Text = row.Cells["KitNumber"].Value.ToString();

                if (row.Cells["Position"].Value != DBNull.Value)
                    comboPosition.SelectedItem = row.Cells["Position"].Value.ToString();

                if (row.Cells["BirthDate"].Value != DBNull.Value)
                    dateBirth.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);

                chkActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

                // Нагласяне на Клуба в ComboBox-а
                if (row.Cells["CurrentClubId"].Value != DBNull.Value)
                    comboClub.SelectedValue = row.Cells["CurrentClubId"].Value;
                else
                    comboClub.SelectedIndex = 0; // Свободен агент

                btnSave.Text = "ПРОМЕНИ";
                btnSave.BackColor = Color.Yellow;
                btnDelete.Enabled = true;
            }
        }

        private void ClearForm()
        {
            txtFirstName.Clear(); txtLastName.Clear(); txtNation.Clear(); txtKitNum.Clear();
            comboPosition.SelectedIndex = -1;
            comboClub.SelectedIndex = -1;
            dateBirth.Value = DateTime.Now;
            selectedPlayerId = 0;
            btnSave.Text = "ЗАПИШИ";
            btnSave.BackColor = Color.LightGreen;
            btnDelete.Enabled = false;
        }
    }
}