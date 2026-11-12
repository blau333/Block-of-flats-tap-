using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    // Окно входа сотрудника (создаётся в коде, без дизайнера)
    public class LoginForm : Form
    {
        private readonly TextBox txtLogin = new TextBox();
        private readonly TextBox txtPass = new TextBox();
        private readonly CheckBox chkShow = new CheckBox();
        private readonly Button btnLogin = new Button();
        private readonly Label lblError = new Label();
        private int _fails;
        private DateTime _lockUntil = DateTime.MinValue;

        public LoginForm()
        {
            Text = "Вход в систему";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(248, 250, 252);
            ForeColor = Color.FromArgb(51, 65, 85);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(360, 304);

            Panel head = new Panel();
            head.Dock = DockStyle.Top;
            head.Height = 70;
            head.BackColor = Color.FromArgb(22, 34, 55);
            Label title = new Label();
            title.AutoSize = true;
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            title.Text = "АИС «Продажа квартир»\nЖК «Tap»";
            title.Location = new Point(20, 12);
            head.Controls.Add(title);

            Label l1 = new Label(); l1.Text = "Логин:"; l1.AutoSize = true; l1.Location = new Point(24, 90);
            l1.ForeColor = Color.FromArgb(71, 85, 105);
            txtLogin.Location = new Point(24, 110); txtLogin.Size = new Size(312, 27);
            txtLogin.BorderStyle = BorderStyle.FixedSingle;
            Label l2 = new Label(); l2.Text = "Пароль:"; l2.AutoSize = true; l2.Location = new Point(24, 144);
            l2.ForeColor = Color.FromArgb(71, 85, 105);
            txtPass.Location = new Point(24, 164); txtPass.Size = new Size(312, 27);
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.UseSystemPasswordChar = true;

            chkShow.Text = "Показать пароль";
            chkShow.AutoSize = true;
            chkShow.Location = new Point(24, 194);
            chkShow.ForeColor = Color.FromArgb(71, 85, 105);
            chkShow.CheckedChanged += delegate { txtPass.UseSystemPasswordChar = !chkShow.Checked; };

            lblError.ForeColor = Color.Firebrick;
            lblError.Location = new Point(24, 220);
            lblError.Size = new Size(312, 36);

            btnLogin.Text = "Войти";
            btnLogin.Location = new Point(24, 260);
            btnLogin.Size = new Size(312, 32);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.BackColor = Color.FromArgb(37, 99, 235);
            btnLogin.ForeColor = Color.White;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnLogin.Click += DoLogin;

            Controls.AddRange(new Control[] { head, l1, txtLogin, l2, txtPass, chkShow, lblError, btnLogin });
            AcceptButton = btnLogin;
        }

        private void DoLogin(object sender, EventArgs e)
        {
            if (DateTime.Now < _lockUntil)
            {
                lblError.Text = "Слишком много попыток. Подождите " +
                    (int)Math.Ceiling((_lockUntil - DateTime.Now).TotalSeconds) + " с.";
                return;
            }
            string login = txtLogin.Text.Trim();
            if (login.Length == 0 || txtPass.Text.Length == 0)
            {
                lblError.Text = "Введите логин и пароль.";
                return;
            }

            StaffUser user;
            try { user = Session.TryLogin(login, txtPass.Text); }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка базы данных: " + ex.Message;
                return;
            }

            if (user == null)
            {
                _fails++;
                txtPass.Clear();
                if (_fails >= 5)
                {
                    _fails = 0;
                    _lockUntil = DateTime.Now.AddSeconds(30);
                    lblError.Text = "Слишком много попыток. Подождите 30 с.";
                }
                else
                {
                    lblError.Text = "Неверный логин или пароль (либо учётная запись заблокирована).";
                }
                txtPass.Focus();
                return;
            }

            Session.Current = user;
            DialogResult = DialogResult.OK;
        }
    }
}
