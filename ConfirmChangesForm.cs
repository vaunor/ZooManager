using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public class ConfirmChangesForm : Form
    {
        private TabControl tabControl1;
        private Button buttonOk;
        private Button buttonCancel;

        public ConfirmChangesForm(DataTable animals, DataTable feeding, DataTable medical, DataTable visitors)
        {
            InitializeComponent();

            // Добавляем вкладки
            AddTab("Животные", animals);
            AddTab("Кормления", feeding);
            AddTab("Осмотры", medical);
            AddTab("Посетители", visitors);
        }

        private void InitializeComponent()
        {
            this.Text = "Подтверждение изменений";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            tabControl1 = new TabControl
            {
                Dock = DockStyle.Top,
                Height = 480,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(tabControl1);

            // === Кнопка Подтвердить ===
            buttonOk = new Button
            {
                Text = "✅ Подтвердить",
                Size = new Size(160, 40),
                BackColor = Color.FromArgb(0, 153, 76),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(180, 500)
            };
            buttonOk.FlatAppearance.BorderSize = 0;
            buttonOk.Click += buttonOk_Click;
            this.Controls.Add(buttonOk);

            // === Кнопка Отмена ===
            buttonCancel = new Button
            {
                Text = "❌ Отмена",
                Size = new Size(160, 40),
                BackColor = Color.FromArgb(204, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(360, 500)
            };
            buttonCancel.FlatAppearance.BorderSize = 0;
            buttonCancel.Click += buttonCancel_Click;
            this.Controls.Add(buttonCancel);

            // === Легенда (объяснение цветов) ===
            // === Легенда (цветные квадраты) ===
            Panel legendPanel = new Panel
            {
                Location = new Point(540, 505),
                Size = new Size(300, 50),
                BackColor = Color.Transparent
            };
            this.Controls.Add(legendPanel);

            // Добавление одного элемента легенды (квадрат + подпись)
            void AddLegendItem(int x, Color color, string text)
            {
                Panel colorBox = new Panel
                {
                    BackColor = color,
                    Size = new Size(20, 20),
                    Location = new Point(x, 5),
                    BorderStyle = BorderStyle.FixedSingle
                };
                Label lbl = new Label
                {
                    Text = text,
                    Location = new Point(x + 25, 5),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10)
                };
                legendPanel.Controls.Add(colorBox);
                legendPanel.Controls.Add(lbl);
            }

            // Добавляем три подписи
            AddLegendItem(0, Color.FromArgb(200, 255, 200), "Добавлено");
            AddLegendItem(110, Color.FromArgb(255, 255, 200), "Изменено");
            AddLegendItem(230, Color.FromArgb(255, 200, 200), "Удалено");

        }

        private void AddTab(string title, DataTable table)
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = table,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // === Подсветка строк по типу изменений ===
            dgv.CellFormatting += (s, e) =>
            {
                if (dgv.Columns.Contains("ТипИзменения") && e.RowIndex >= 0)
                {
                    string changeType = dgv.Rows[e.RowIndex].Cells["ТипИзменения"].Value?.ToString();

                    if (changeType == "Добавлено")
                        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(200, 255, 200); // зелёный
                    else if (changeType == "Изменено")
                        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200); // жёлтый
                    else if (changeType == "Удалено")
                        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200); // красный
                }
            };

            TabPage tab = new TabPage(title);
            tab.Controls.Add(dgv);
            tabControl1.TabPages.Add(tab);
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
