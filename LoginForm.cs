using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp2;

public class LoginForm : Form
{
    private ComboBox cbRole;
    private TextBox tbUsername;
    private TextBox tbPassword;
    private Button btnLogin, btnRegister, btnChangePassword;
    private Label lblTitle;

    public LoginForm()
    {
        this.Text = "Zoo Manager — Авторизация";
        this.Size = new Size(420, 420);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.FromArgb(245, 247, 250);

        // === Основная панель (карточка входа) ===
        Panel panel = new Panel
        {
            BackColor = Color.White,
            Size = new Size(340, 320),
            Location = new Point(40, 40),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(panel);

        // === Заголовок ===
        lblTitle = new Label
        {
            Text = "Вход в систему",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(95, 20)
        };
        panel.Controls.Add(lblTitle);

        // === Расположение элементов ===
        int labelX = 30;
        int inputX = 130;
        int topStart = 80;
        int step = 45;

        // === Роль ===
        Label lblRole = new Label
        {
            Text = "Роль:",
            Font = new Font("Segoe UI", 10),
            Location = new Point(labelX, topStart),
            AutoSize = true
        };
        cbRole = new ComboBox
        {
            Location = new Point(inputX, topStart - 3),
            Width = 170,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10)
        };
        cbRole.Items.AddRange(new string[] { "Администратор", "Сотрудник", "Ветеринар" });
        cbRole.SelectedIndex = 0;

        // === Логин ===
        Label lblUser = new Label
        {
            Text = "Логин:",
            Font = new Font("Segoe UI", 10),
            Location = new Point(labelX, topStart + step),
            AutoSize = true
        };
        tbUsername = new TextBox
        {
            Location = new Point(inputX, topStart + step - 3),
            Width = 170,
            Font = new Font("Segoe UI", 10)
        };

        // === Пароль ===
        Label lblPass = new Label
        {
            Text = "Пароль:",
            Font = new Font("Segoe UI", 10),
            Location = new Point(labelX, topStart + step * 2),
            AutoSize = true
        };
        tbPassword = new TextBox
        {
            Location = new Point(inputX, topStart + step * 2 - 3),
            Width = 170,
            Font = new Font("Segoe UI", 10),
            UseSystemPasswordChar = true
        };

        // === Кнопка "Войти" ===
        btnLogin = new Button
        {
            Text = "Войти",
            Location = new Point(70, topStart + step * 3 + 10),
            Size = new Size(200, 35),
            BackColor = Color.FromArgb(51, 153, 255),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat
        };
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Click += BtnLogin_Click;

        // === Кнопки нижнего ряда ===
        btnRegister = new Button
        {
            Text = "Регистрация",
            Location = new Point(25, topStart + step * 4 + 20),
            Size = new Size(130, 35),
            BackColor = Color.FromArgb(100, 200, 100),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat
        };
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.Click += (s, e) => new RegisterForm().ShowDialog();

        btnChangePassword = new Button
        {
            Text = "Сменить пароль",
            Location = new Point(170, topStart + step * 4 + 20),
            Size = new Size(150, 35),
            BackColor = Color.FromArgb(255, 170, 0),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat
        };
        btnChangePassword.FlatAppearance.BorderSize = 0;
        btnChangePassword.Click += (s, e) => new ChangePasswordForm().ShowDialog();

        // === Добавляем элементы на панель ===
        panel.Controls.AddRange(new Control[]
        {
            lblRole, cbRole,
            lblUser, tbUsername,
            lblPass, tbPassword,
            btnLogin, btnRegister, btnChangePassword
        });

        EnsureUsersTableExists();
    }

    // === Проверка и создание таблицы пользователей ===
    private void EnsureUsersTableExists()
    {
        using (var conn = new SQLiteConnection("Data Source=zoo.db"))
        {
            conn.Open();

            string createTableSql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Role TEXT NOT NULL,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL
                );";
            new SQLiteCommand(createTableSql, conn).ExecuteNonQuery();
            new SQLiteCommand("INSERT OR IGNORE INTO Users (Role, Username, Password) VALUES ('Администратор','admin','1234');", conn).ExecuteNonQuery();
        }
    }

    // === Обработка входа ===
    private void BtnLogin_Click(object sender, EventArgs e)
    {
        string username = tbUsername.Text.Trim();
        string password = tbPassword.Text;
        string role = cbRole.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using (var conn = new SQLiteConnection("Data Source=zoo.db"))
        {
            conn.Open();
            var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p AND Role=@r", conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@r", role);

            long found = (long)cmd.ExecuteScalar();
            if (found > 0)
            {
                MessageBox.Show("Добро пожаловать, " + username + "!", "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                new MainForm().ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин, пароль или роль", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
