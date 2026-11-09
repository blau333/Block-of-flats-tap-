using System;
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
