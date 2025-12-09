using System;
using System.Collections.Generic;     
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;                     
using System.Windows.Forms;


namespace WindowsFormsApp2
{
    public partial class MainForm : Form
    {
        string dbPath = "Data Source=zoo.db";
        // Добавлен комментарий для демонстрации работы с Git

        private DataGridView dgvAnimals = new DataGridView();
        private DataGridView dgvFeeding = new DataGridView();
        private DataGridView dgvMedical = new DataGridView();
        private DataGridView dgvVisitors = new DataGridView();

        DataTable originalAnimals;
        DataTable originalFeeding;
        DataTable originalMedical;
        DataTable originalVisitors;

        Button btnSave;

        public MainForm()
        {
            InitializeComponent();
            this.Text = "Zoo Manager — Панель управления";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // === Основное меню (вкладки) ===
            TabControl tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Padding = new Point(10, 5)
            };

            tabControl.TabPages.Add(CreateAnimalsTab());
            tabControl.TabPages.Add(CreateFeedingTab());
            tabControl.TabPages.Add(CreateMedicalTab());
            tabControl.TabPages.Add(CreateVisitorsTab());
            this.Controls.Add(tabControl);

            // === Кнопка "Сохранить изменения" ===
            btnSave = new Button
            {
                Text = "💾 Сохранить изменения",
                Height = 45,
                Dock = DockStyle.Bottom,
                BackColor = Color.FromArgb(51, 153, 255),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // === Загрузка данных ===
            LoadAllData();

            // Создаём копии для сравнения изменений
            originalAnimals = GetTableCopy(dgvAnimals);
            originalFeeding = GetTableCopy(dgvFeeding);
            originalMedical = GetTableCopy(dgvMedical);
            originalVisitors = GetTableCopy(dgvVisitors);
        }

        // === Создание вкладок ===
        private TabPage CreateAnimalsTab()
        {
            TabPage tab = new TabPage("🐾 Животные");
            dgvAnimals = CreateStyledGrid();
            dgvAnimals.ColumnCount = 5;
            dgvAnimals.Columns[0].Name = "Name";
            dgvAnimals.Columns[1].Name = "Species";
            dgvAnimals.Columns[2].Name = "Age";
            dgvAnimals.Columns[3].Name = "Cage";
            dgvAnimals.Columns[4].Name = "Status";
            dgvAnimals.Columns[0].HeaderText = "Имя";
            dgvAnimals.Columns[1].HeaderText = "Вид";
            dgvAnimals.Columns[2].HeaderText = "Возраст";
            dgvAnimals.Columns[3].HeaderText = "Вольер";
            dgvAnimals.Columns[4].HeaderText = "Состояние";
            dgvAnimals.RowValidating += dgv_RowValidating;
            dgvAnimals.CellEndEdit += dgv_CellEndEdit;

            Button btnDelete = CreateDeleteButton(dgvAnimals);
            tab.Controls.Add(dgvAnimals);
            tab.Controls.Add(btnDelete);
            return tab;
        }

        private TabPage CreateFeedingTab()
        {
            TabPage tab = new TabPage("🥩 Кормления");
            dgvFeeding = CreateStyledGrid();
            dgvFeeding.Columns.Add("Animal", "Животное");
            dgvFeeding.Columns.Add("Food", "Корм");
            dgvFeeding.Columns.Add(new CalendarColumn() { Name = "FeedTime", HeaderText = "Время" });
            dgvFeeding.RowValidating += dgv_RowValidating;
            dgvFeeding.CellEndEdit += dgv_CellEndEdit;

            Button btnDelete = CreateDeleteButton(dgvFeeding);
            tab.Controls.Add(dgvFeeding);
            tab.Controls.Add(btnDelete);
            return tab;
        }

        private TabPage CreateMedicalTab()
        {
            TabPage tab = new TabPage("🩺 Осмотры");
            dgvMedical = CreateStyledGrid();
            dgvMedical.Columns.Add("Animal", "Животное");
            dgvMedical.Columns.Add(new CalendarColumn() { Name = "CheckDate", HeaderText = "Дата" });
            dgvMedical.Columns.Add("Health", "Состояние");
            dgvMedical.RowValidating += dgv_RowValidating;
            dgvMedical.CellEndEdit += dgv_CellEndEdit;

            Button btnDelete = CreateDeleteButton(dgvMedical);
            tab.Controls.Add(dgvMedical);
            tab.Controls.Add(btnDelete);
            return tab;
        }

        private TabPage CreateVisitorsTab()
        {
            TabPage tab = new TabPage("👥 Посетители");
            dgvVisitors = CreateStyledGrid();
            dgvVisitors.Columns.Add(new CalendarColumn() { Name = "VisitDate", HeaderText = "Дата" });
            dgvVisitors.Columns.Add("Count", "Количество");
            dgvVisitors.RowValidating += dgv_RowValidating;
            dgvVisitors.CellEndEdit += dgv_CellEndEdit;

            Button btnDelete = CreateDeleteButton(dgvVisitors);
            tab.Controls.Add(dgvVisitors);
            tab.Controls.Add(btnDelete);
            return tab;
        }

        // === Настройка внешнего вида таблицы ===
        private DataGridView CreateStyledGrid()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Segoe UI", 10),
                BackgroundColor = Color.White,
                GridColor = Color.LightGray
            };

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 250);
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        // === Кнопка удаления строки ===
        private Button CreateDeleteButton(DataGridView dgv)
        {
            Button btn = new Button
            {
                Text = "🗑 Удалить выбранную строку",
                Dock = DockStyle.Bottom,
                Height = 35,
                BackColor = Color.FromArgb(255, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count > 0)
                    dgv.Rows.Remove(dgv.SelectedRows[0]);
            };
            return btn;
        }

        // === Кнопка "Сохранить изменения" ===
        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Проверка на незаполненные ячейки
            foreach (var dgv in new[] { dgvAnimals, dgvFeeding, dgvMedical, dgvVisitors })
            {
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()))
                        {
                            MessageBox.Show("Заполните все ячейки перед сохранением!",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
            }

            // Сравнение изменений
            var changedAnimals = CompareTables(originalAnimals, dgvAnimals);
            var changedFeeding = CompareTables(originalFeeding, dgvFeeding);
            var changedMedical = CompareTables(originalMedical, dgvMedical);
            var changedVisitors = CompareTables(originalVisitors, dgvVisitors);

            if (changedAnimals.Rows.Count == 0 &&
                changedFeeding.Rows.Count == 0 &&
                changedMedical.Rows.Count == 0 &&
                changedVisitors.Rows.Count == 0)
            {
                MessageBox.Show("Нет изменений для сохранения");
                return;
            }

            // === Показ формы подтверждения ===
            ConfirmChangesForm frm = new ConfirmChangesForm(
                changedAnimals, changedFeeding, changedMedical, changedVisitors);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                SaveAllData();
                MessageBox.Show("Изменения успешно сохранены!",
                    "Сохранено", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Обновляем исходные таблицы
                originalAnimals = GetTableCopy(dgvAnimals);
                originalFeeding = GetTableCopy(dgvFeeding);
                originalMedical = GetTableCopy(dgvMedical);
                originalVisitors = GetTableCopy(dgvVisitors);
            }
            else
            {
                MessageBox.Show("Сохранение отменено пользователем.",
                    "Отмена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // === Загрузка/сохранение данных ===
        private void LoadAllData()
        {
            LoadTable("Animals", dgvAnimals);
            LoadTable("Feeding", dgvFeeding);
            LoadTable("Medical", dgvMedical);
            LoadTable("Visitors", dgvVisitors);
        }

        private void SaveAllData()
        {
            SaveTable("Animals", dgvAnimals, "Name, Species, Age, Cage, Status");
            SaveTable("Feeding", dgvFeeding, "Animal, Food, FeedTime");
            SaveTable("Medical", dgvMedical, "Animal, CheckDate, Health");
            SaveTable("Visitors", dgvVisitors, "VisitDate, Count");
        }

        private void LoadTable(string name, DataGridView dgv)
        {
            try
            {
                using (var conn = new SQLiteConnection(dbPath))
                {
                    conn.Open();
                    string fields = string.Join(", ", GetColumns(dgv));
                    var cmd = new SQLiteCommand($"SELECT {fields} FROM {name}", conn);
                    var r = cmd.ExecuteReader();
                    dgv.Rows.Clear();

                    while (r.Read())
                    {
                        object[] vals = new object[dgv.ColumnCount];
                        for (int i = 0; i < dgv.ColumnCount; i++)
                            vals[i] = r[i];
                        dgv.Rows.Add(vals);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки таблицы {name}:\n{ex.Message}");
            }
        }

        private void SaveTable(string name, DataGridView dgv, string columns)
        {
            try
            {
                using (var conn = new SQLiteConnection(dbPath))
                {
                    conn.Open();
                    new SQLiteCommand($"DELETE FROM {name}", conn).ExecuteNonQuery();

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var cmd = new SQLiteCommand(
                            $"INSERT INTO {name} ({columns}) VALUES ({GenerateParams(columns)})", conn);
                        string[] cols = columns.Split(',');
                        for (int i = 0; i < cols.Length; i++)
                            cmd.Parameters.AddWithValue("@" + cols[i].Trim(), row.Cells[i].Value ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения таблицы {name}:\n{ex.Message}");
            }
        }

        private string[] GetColumns(DataGridView dgv)
        {
            string[] res = new string[dgv.ColumnCount];
            for (int i = 0; i < dgv.ColumnCount; i++)
                res[i] = dgv.Columns[i].Name;
            return res;
        }

        private string GenerateParams(string columns)
        {
            var c = columns.Split(',');
            for (int i = 0; i < c.Length; i++)
                c[i] = "@" + c[i].Trim();
            return string.Join(",", c);
        }

        // === Копирование таблицы ===
        private DataTable GetTableCopy(DataGridView dgv)
        {
            DataTable dt = new DataTable();
            foreach (DataGridViewColumn col in dgv.Columns)
                dt.Columns.Add(col.Name);

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                DataRow r = dt.NewRow();
                for (int i = 0; i < dgv.ColumnCount; i++)
                    r[i] = row.Cells[i].Value ?? "";
                dt.Rows.Add(r);
            }
            return dt;
        }

        // === Сравнение таблиц (определение изменений) ===
        private DataTable CompareTables(DataTable oldDt, DataGridView newDgv)
        {
            DataTable changes = oldDt.Clone();
            changes.Columns.Add("ТипИзменения");

            // Список старых строк в виде строк для удобного сравнения
            List<string> oldRows = new List<string>();
            foreach (DataRow r in oldDt.Rows)
                oldRows.Add(string.Join("|", r.ItemArray.Select(v => v?.ToString() ?? "")));

            // Список новых строк
            List<string> newRows = new List<string>();
            foreach (DataGridViewRow row in newDgv.Rows)
            {
                if (row.IsNewRow) continue;
                string s = string.Join("|", row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? ""));
                newRows.Add(s);
            }

            // === Добавленные или изменённые строки ===
            for (int i = 0; i < newRows.Count; i++)
            {
                string newRow = newRows[i];
                if (!oldRows.Contains(newRow))
                {
                    // Проверим, есть ли похожая строка с тем же индексом — тогда это "Изменено"
                    bool isChanged = i < oldRows.Count && oldRows[i] != newRow;

                    DataRow r = changes.NewRow();
                    string[] parts = newRow.Split('|');
                    for (int c = 0; c < oldDt.Columns.Count; c++)
                        r[c] = c < parts.Length ? parts[c] : "";
                    r["ТипИзменения"] = isChanged ? "Изменено" : "Добавлено";
                    changes.Rows.Add(r);
                }
            }

            // === Удалённые строки ===
            foreach (string oldRow in oldRows)
            {
                if (!newRows.Contains(oldRow))
                {
                    DataRow r = changes.NewRow();
                    string[] parts = oldRow.Split('|');
                    for (int c = 0; c < oldDt.Columns.Count; c++)
                        r[c] = c < parts.Length ? parts[c] : "";
                    r["ТипИзменения"] = "Удалено";
                    changes.Rows.Add(r);
                }
            }

            return changes;
        }



        // === Проверка заполнения всех ячеек строки ===
        private void dgv_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            var row = dgv.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            bool invalid = false;
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()))
                {
                    cell.Style.BackColor = Color.MistyRose;
                    invalid = true;
                }
                else
                {
                    cell.Style.BackColor = Color.White;
                }
            }

            if (invalid)
            {
                row.ErrorText = "Все поля должны быть заполнены!";
                e.Cancel = true;
                MessageBox.Show("Заполните все поля перед добавлением строки!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                row.ErrorText = string.Empty;
            }
        }

        private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            dgv.Rows[e.RowIndex].ErrorText = "";
            dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.BackColor = Color.White;
        }
    }
}
