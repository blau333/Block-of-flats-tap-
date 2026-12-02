using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public class AddApartmentForm : Form
    {
        private readonly NumericUpDown numAptNo = new NumericUpDown();
        private readonly NumericUpDown numFloor = new NumericUpDown();
        private readonly NumericUpDown numArea = new NumericUpDown();
        private readonly ComboBox cmbStatus = new ComboBox();
        private readonly ComboBox cmbOwner = new ComboBox();

        private class OwnerItem
        {
            public int? Id { get; set; }
            public string Name { get; set; }
            public override string ToString() { return Name; }
        }

        private class StatusItem
        {
            public AptStatus Value { get; set; }
            public string Name { get; set; }
            public override string ToString() { return Name; }
        }

        public int AptNo { get { return (int)numAptNo.Value; } }
        public int FloorNo { get { return (int)numFloor.Value; } }
        public double AreaM2 { get { return (double)numArea.Value; } }
        public AptStatus Status { get { return ((StatusItem)cmbStatus.SelectedItem).Value; } }
        public int? ClientId { get { return ((OwnerItem)cmbOwner.SelectedItem).Id; } }

        public AddApartmentForm(List<Client> clients, int nextAptNo, int maxFloor, Apartment existing = null)
        {
            Text = existing == null ? "Новая квартира" : "Изменить квартиру № " + existing.Number;
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(248, 250, 252);
            ForeColor = Color.FromArgb(51, 65, 85);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(372, 290);

            numAptNo.Minimum = 1;
            numAptNo.Maximum = 9999;
            numAptNo.Value = existing != null ? existing.Number : Math.Max(1, nextAptNo);
            AddRow("Номер квартиры:", numAptNo, 16);

            numFloor.Minimum = 1;
            numFloor.Maximum = Math.Max(1, maxFloor);
            numFloor.Value = existing != null ? Math.Min(existing.Floor, (int)numFloor.Maximum) : 1;
            AddRow("Номер этажа:", numFloor, 52);

            numArea.Minimum = 10;
            numArea.Maximum = 500;
            numArea.DecimalPlaces = 1;
            numArea.Value = existing != null ? (decimal)existing.Area : 45;
            AddRow("Площадь, м²:", numArea, 88);

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Items.Add(new StatusItem { Value = AptStatus.Free, Name = "Свободно" });
            cmbStatus.Items.Add(new StatusItem { Value = AptStatus.Booked, Name = "Бронь" });
            cmbStatus.Items.Add(new StatusItem { Value = AptStatus.Process, Name = "Оформление" });
            cmbStatus.Items.Add(new StatusItem { Value = AptStatus.Sold, Name = "Продано" });
            cmbStatus.SelectedIndex = existing != null ? (int)existing.Status : 0;
            AddRow("Статус:", cmbStatus, 124);

            cmbOwner.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOwner.FlatStyle = FlatStyle.Flat;
            cmbOwner.Items.Add(new OwnerItem { Id = null, Name = "— Нет владельца —" });
            int selectedOwnerIdx = 0;
            for (int i = 0; i < clients.Count; i++)
            {
                cmbOwner.Items.Add(new OwnerItem { Id = clients[i].Id, Name = clients[i].Name });
                if (existing != null && existing.ClientId == clients[i].Id)
                    selectedOwnerIdx = i + 1;
            }
            cmbOwner.SelectedIndex = selectedOwnerIdx;
            AddRow("Владелец:", cmbOwner, 160);

            Button ok = new Button();
            ok.Text = existing == null ? "Добавить" : "Сохранить";
            ok.Location = new Point(130, 224);
            ok.Size = new Size(105, 32);
            StyleButton(ok, true);
            ok.Click += OkClick;

            Button cancel = new Button();
            cancel.Text = "Отмена";
            cancel.Location = new Point(245, 224);
            cancel.Size = new Size(105, 32);
            cancel.DialogResult = DialogResult.Cancel;
            StyleButton(cancel, false);

            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;
        }

        private void AddRow(string caption, Control input, int y)
        {
            Label l = new Label();
            l.Text = caption;
            l.AutoSize = true;
            l.Location = new Point(16, y + 3);
            l.ForeColor = Color.FromArgb(71, 85, 105);
            input.Location = new Point(130, y);
            input.Size = new Size(220, 24);
            Controls.Add(l);
            Controls.Add(input);
        }

        private static void StyleButton(Button button, bool primary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = primary ? Color.FromArgb(37, 99, 235) : Color.FromArgb(241, 245, 249);
            button.ForeColor = primary ? Color.White : Color.FromArgb(51, 65, 85);
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }

        private void OkClick(object sender, EventArgs e)
        {
            if (Status != AptStatus.Free && !ClientId.HasValue)
            {
                MessageBox.Show("Для статуса «" + cmbStatus.Text + "» выберите владельца.", "Внимание!");
                return;
            }
            if (Status == AptStatus.Free && ClientId.HasValue)
            {
                MessageBox.Show("У свободной квартиры не может быть владельца.", "Внимание!");
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}