using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

public class RegisterForm : Form
{
    TextBox tbUsername = new TextBox();
    TextBox tbPassword = new TextBox();
    ComboBox cbRole = new ComboBox();
    Button btnRegister = new Button();

    public RegisterForm()
    {
        this.Text = "Регистрация пользователя";
        this.Size = new Size(380, 300);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(245, 247, 250);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        Panel panel = new Panel
        {
            BackColor = Color.White,
            Size = new Size(320, 230),
            Location = new Point(30, 20),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(panel);

        Label lblTitle = new Label
        {
            Text = "Регистрация",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(90, 15),
            AutoSize = true
        };
        panel.Controls.Add(lblTitle);

        Label lblUser = new Label { Text = "Имя пользователя", Top = 60, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10) };
        tbUsername.SetBounds(150, 58, 150, 25);

        Label lblPass = new Label { Text = "Пароль", Top = 95, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10) };
        tbPassword.SetBounds(150, 93, 150, 25);
        tbPassword.UseSystemPasswordChar = true;

        Label lblRole = new Label { Text = "Должность", Top = 130, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10) };
        cbRole.SetBounds(150, 128, 150, 25);
        cbRole.Items.AddRange(new string[] { "Администратор", "Сотрудник", "Ветеринар" });

        btnRegister.Text = "Зарегистрировать";
        btnRegister.SetBounds(70, 170, 180, 35);
        btnRegister.BackColor = Color.FromArgb(51, 153, 255);
        btnRegister.ForeColor = Color.White;
        btnRegister.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.Click += BtnRegister_Click;

        panel.Controls.AddRange(new Control[] { lblUser, tbUsername, lblPass, tbPassword, lblRole, cbRole, btnRegister });
    }

    private void BtnRegister_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(tbUsername.Text) || string.IsNullOrWhiteSpace(tbPassword.Text) || string.IsNullOrWhiteSpace(cbRole.Text))
        {
            MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using (var conn = new SQLiteConnection("Data Source=zoo.db"))
        {
            conn.Open();
            var cmd = new SQLiteCommand("INSERT INTO Users (Role, Username, Password) VALUES (@r, @u, @p)", conn);
            cmd.Parameters.AddWithValue("@r", cbRole.Text);
            cmd.Parameters.AddWithValue("@u", tbUsername.Text);
            cmd.Parameters.AddWithValue("@p", tbPassword.Text);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("Пользователь успешно зарегистрирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch
            {
                MessageBox.Show("Ошибка: пользователь с таким именем уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
