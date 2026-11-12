using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    // Окно добавления клиента (данные потом сохраняются в таблицу Clients)
    public partial class NewClientForm : Form
    {
        public string Fio { get { return txtFio.Text.Trim(); } }
        public string Pasport { get { return txtPasport.Text.Trim(); } }
        public string Phone { get { return txtPhone.Text.Trim(); } }
        public string Source { get { return cmbSource.Text; } }
        public string Stage { get { return cmbStage.Text; } }
        public string Manager { get { return txtManager.Text.Trim(); } }

        public NewClientForm()
        {
            InitializeComponent();
            BackColor = Color.FromArgb(248, 250, 252);
            foreach (Control control in Controls)
            {
                Label label = control as Label;
                if (label != null) label.ForeColor = Color.FromArgb(71, 85, 105);

                TextBox textBox = control as TextBox;
                if (textBox != null) textBox.BorderStyle = BorderStyle.FixedSingle;

                ComboBox comboBox = control as ComboBox;
                if (comboBox != null) comboBox.FlatStyle = FlatStyle.Flat;
            }

            StyleButton(btnOk, true);
            StyleButton(btnCancel, false);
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

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (Fio.Length == 0)
            {
                MessageBox.Show("Введите ФИО клиента.", "Внимание!");
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
