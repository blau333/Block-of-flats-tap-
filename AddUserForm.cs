using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    // Окно «Добавить сотрудника» (вкладка «Администрирование»)
    public class AddUserForm : Form
    {
        private readonly TextBox txtLogin = new TextBox();
        private readonly TextBox txtName = new TextBox();
        private readonly ComboBox cmbRole = new ComboBox();
        private readonly TextBox txtPass = new TextBox();
        private readonly TextBox txtPass2 = new TextBox();

        public string LoginName { get { return txtLogin.Text.Trim(); } }
        public string FullName { get { return txtName.Text.Trim(); } }
        public string Role { get { return cmbRole.Text; } }
        public string Password { get { return txtPass.Text; } }

        public AddUserForm()
        {
            Text = "Новый сотрудник";
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(248, 250, 252);
            ForeColor = Color.FromArgb(51, 65, 85);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(372, 290);

            AddRow("Логин:", txtLogin, 16);
            AddRow("ФИО:", txtName, 50);

            Label lr = new Label(); lr.Text = "Роль:"; lr.AutoSize = true; lr.Location = new Point(16, 123);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(Session.Roles);
            cmbRole.SelectedIndex = 0;
            cmbRole.Location = new Point(130, 120);
            cmbRole.Size = new Size(220, 23);
            cmbRole.FlatStyle = FlatStyle.Flat;
            Controls.Add(lr); Controls.Add(cmbRole);
            lr.ForeColor = Color.FromArgb(71, 85, 105);

            AddRow("Пароль:", txtPass, 154);
            AddRow("Повтор пароля:", txtPass2, 188);
            txtPass.UseSystemPasswordChar = true;
            txtPass2.UseSystemPasswordChar = true;

            Button ok = new Button(); ok.Text = "Добавить"; ok.Location = new Point(130, 238); ok.Size = new Size(105, 30);
            StyleButton(ok, true);
            ok.Click += OkClick;
            Button cancel = new Button(); cancel.Text = "Отмена"; cancel.Location = new Point(245, 238); cancel.Size = new Size(105, 30);
            cancel.DialogResult = DialogResult.Cancel;
            StyleButton(cancel, false);
            Controls.Add(ok); Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;
        }

        private void AddRow(string caption, TextBox box, int y)
        {
            Label l = new Label();
            l.Text = caption;
            l.AutoSize = true;
            l.Location = new Point(16, y + 3);
            l.ForeColor = Color.FromArgb(71, 85, 105);
            box.Location = new Point(130, y);
            box.Size = new Size(220, 23);
            box.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(l);
            Controls.Add(box);
        }

        private static void StyleButton(Button button, bool primary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = primary ? Color.FromArgb(37, 99, 235) : Color.FromArgb(241, 245, 249);
            button.ForeColor = primary ? Color.White : Color.FromArgb(51, 65, 85);
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.MouseOverBackColor = primary
                ? Color.FromArgb(29, 78, 216)
                : Color.FromArgb(226, 232, 240);
        }

        private void OkClick(object sender, EventArgs e)
        {
            if (LoginName.Length < 3 || LoginName.Contains(" "))
            { MessageBox.Show("Логин: минимум 3 символа, без пробелов.", "Внимание!"); return; }
            if (FullName.Length == 0)
            { MessageBox.Show("Введите ФИО сотрудника.", "Внимание!"); return; }
            if (Password.Length < 8)
            { MessageBox.Show("Пароль должен быть не короче 8 символов.", "Внимание!"); return; }
            if (Password != txtPass2.Text)
            { MessageBox.Show("Пароли не совпадают.", "Внимание!"); return; }
            DialogResult = DialogResult.OK;
        }
    }
}
