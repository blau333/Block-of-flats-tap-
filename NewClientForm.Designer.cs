namespace WindowsFormsApplication1
{
    partial class NewClientForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblFio = new System.Windows.Forms.Label();
            this.txtFio = new System.Windows.Forms.TextBox();
            this.lblPasport = new System.Windows.Forms.Label();
            this.txtPasport = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblSource = new System.Windows.Forms.Label();
            this.cmbSource = new System.Windows.Forms.ComboBox();
            this.lblStage = new System.Windows.Forms.Label();
            this.cmbStage = new System.Windows.Forms.ComboBox();
            this.lblManager = new System.Windows.Forms.Label();
            this.txtManager = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblFio.AutoSize = true;
            this.lblFio.Location = new System.Drawing.Point(16, 19);
            this.lblFio.Name = "lblFio";
            this.lblFio.Text = "ФИО:";
            this.txtFio.Location = new System.Drawing.Point(110, 16);
            this.txtFio.Name = "txtFio";
            this.txtFio.Size = new System.Drawing.Size(240, 23);
            this.lblPasport.AutoSize = true;
            this.lblPasport.Location = new System.Drawing.Point(16, 53);
            this.lblPasport.Name = "lblPasport";
            this.lblPasport.Text = "Паспорт:";
            this.txtPasport.Location = new System.Drawing.Point(110, 50);
            this.txtPasport.Name = "txtPasport";
            this.txtPasport.Size = new System.Drawing.Size(240, 23);
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(16, 87);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Телефон:";
            this.txtPhone.Location = new System.Drawing.Point(110, 84);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(240, 23);
            this.lblSource.AutoSize = true;
            this.lblSource.Location = new System.Drawing.Point(16, 121);
            this.lblSource.Name = "lblSource";
            this.lblSource.Text = "Источник:";
            this.cmbSource.Location = new System.Drawing.Point(110, 118);
            this.cmbSource.Name = "cmbSource";
            this.cmbSource.Size = new System.Drawing.Size(240, 23);
            this.cmbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSource.Items.AddRange(new object[] { "Сайт", "Телефон", "Офис", "Реклама" });
            this.cmbSource.SelectedIndex = 0;
            this.lblStage.AutoSize = true;
            this.lblStage.Location = new System.Drawing.Point(16, 155);
            this.lblStage.Name = "lblStage";
            this.lblStage.Text = "Этап:";
            this.cmbStage.Location = new System.Drawing.Point(110, 152);
            this.cmbStage.Name = "cmbStage";
            this.cmbStage.Size = new System.Drawing.Size(240, 23);
            this.cmbStage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStage.Items.AddRange(new object[] { "Лид", "Бронь", "Оформление", "Продано" });
            this.cmbStage.SelectedIndex = 0;
            this.lblManager.AutoSize = true;
            this.lblManager.Location = new System.Drawing.Point(16, 189);
            this.lblManager.Name = "lblManager";
            this.lblManager.Text = "Менеджер:";
            this.txtManager.Location = new System.Drawing.Point(110, 186);
            this.txtManager.Name = "txtManager";
            this.txtManager.Size = new System.Drawing.Size(240, 23);
            this.btnOk.Location = new System.Drawing.Point(110, 228);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(115, 30);
            this.btnOk.Text = "Сохранить";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(235, 228);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(115, 30);
            this.btnCancel.Text = "Отмена";
            // NewClientForm
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(372, 278);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblFio, this.txtFio, this.lblPasport, this.txtPasport, this.lblPhone, this.txtPhone, this.lblSource, this.cmbSource, this.lblStage, this.cmbStage, this.lblManager, this.txtManager, this.btnOk, this.btnCancel });
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewClientForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Новый клиент";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFio;
        private System.Windows.Forms.TextBox txtFio;
        private System.Windows.Forms.Label lblPasport;
        private System.Windows.Forms.TextBox txtPasport;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cmbSource;
        private System.Windows.Forms.Label lblStage;
        private System.Windows.Forms.ComboBox cmbStage;
        private System.Windows.Forms.Label lblManager;
        private System.Windows.Forms.TextBox txtManager;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
