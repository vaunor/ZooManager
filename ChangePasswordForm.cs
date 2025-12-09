using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

public class ChangePasswordForm : Form
{
    TextBox tbUsername = new TextBox();
    TextBox tbOldPass = new TextBox();
    TextBox tbNewPass = new TextBox();
    Button btnChange = new Button();

    public ChangePasswordForm()
    {
        this.Text = "Смена пароля";
        this.Size = new Size(380, 280);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(245, 247, 250);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        Panel panel = new Panel
        {
            BackColor = Color.White,
            Size = new Size(320, 200),
            Location = new Point(30, 25),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(panel);

        Label lblTitle = new Label
        {
            Text = "Изменение пароля",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            Location = new Point(60, 10),
            AutoSize = true
        };
        panel.Controls.Add(lblTitle);

        Label lblUser = new Label { Text = "Имя пользователя", Top = 50, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10) };
        tbUsername.SetBounds(150, 48, 150, 25);

        Label lblOld = new Label { Text = "Старый пароль", Top = 85, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10) };
        tbOldPass.SetBounds(150, 83, 150, 25);
        tbOldPass.UseSystemPasswordChar = true;

        Label lblNew = new Label { Text = "Новый пароль", Top = 120, Left = 10, AutoSize = true, Font = new Font("Segoe UI", 10) };
        tbNewPass.SetBounds(150, 118, 150, 25);
        tbNewPass.UseSystemPasswordChar = true;

        btnChange.Text = "Изменить";
        btnChange.SetBounds(90, 155, 140, 35);
        btnChange.BackColor = Color.FromArgb(51, 153, 255);
        btnChange.ForeColor = Color.White;
        btnChange.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        btnChange.FlatStyle = FlatStyle.Flat;
        btnChange.FlatAppearance.BorderSize = 0;
        btnChange.Click += BtnChange_Click;

        panel.Controls.AddRange(new Control[] { lblUser, tbUsername, lblOld, tbOldPass, lblNew, tbNewPass, btnChange });
    }

    private void BtnChange_Click(object sender, EventArgs e)
    {
        using (var conn = new SQLiteConnection("Data Source=zoo.db"))
        {
            conn.Open();

            var check = new SQLiteCommand("SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p", conn);
            check.Parameters.AddWithValue("@u", tbUsername.Text);
            check.Parameters.AddWithValue("@p", tbOldPass.Text);
            long found = (long)check.ExecuteScalar();

            if (found == 0)
            {
                MessageBox.Show("Неверные данные.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var update = new SQLiteCommand("UPDATE Users SET Password=@n WHERE Username=@u", conn);
            update.Parameters.AddWithValue("@n", tbNewPass.Text);
            update.Parameters.AddWithValue("@u", tbUsername.Text);
            update.ExecuteNonQuery();

            MessageBox.Show("Пароль успешно изменён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
