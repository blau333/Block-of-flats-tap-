using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class MainForm : Form
    {
        private readonly List<Apartment> _apartments = new List<Apartment>();
        private readonly Dictionary<Apartment, Button> _cells = new Dictionary<Apartment, Button>();
        private List<Client> _clients = new List<Client>();
        private Apartment _selected;

        private static readonly Dictionary<AptStatus, Color> Colors = new Dictionary<AptStatus, Color>
        {
            { AptStatus.Free,    Color.FromArgb(22, 163, 74) },
            { AptStatus.Booked,  Color.FromArgb(245, 158, 11) },
            { AptStatus.Process, Color.FromArgb(37, 99, 235) },
            { AptStatus.Sold,    Color.FromArgb(156, 163, 175) }
        };

        private static readonly Dictionary<AptStatus, string> Names = new Dictionary<AptStatus, string>
        {
            { AptStatus.Free, "Свободно" }, { AptStatus.Booked, "Бронь" },
            { AptStatus.Process, "Оформление" }, { AptStatus.Sold, "Продано" }
        };

        public MainForm()
        {
            InitializeComponent();
            ApplyVisualTheme();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                Db.EnsureDatabase();
                LoadClients();
                LoadApartments();
                BuildChessboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть базу SQLite:\n" + ex.Message, "Внимание!");
            }
            dgvUsers.DataSource = new List<AppUser>
            {
                new AppUser { User = "Иванов И. И.",  Role = "Менеджер",      State = "Активен" },
                new AppUser { User = "Сидоров П. П.", Role = "Руководитель",  State = "Активен" },
                new AppUser { User = "Орлова А. А.",  Role = "Юрист",         State = "Активен" },
                new AppUser { User = "admin",         Role = "Администратор", State = "Активен" }
            };
            SetColumnHeader(dgvUsers, "User", "Сотрудник");
            SetColumnHeader(dgvUsers, "Role", "Роль");
            SetColumnHeader(dgvUsers, "State", "Статус");
        }

        private void ApplyVisualTheme()
        {
            BackColor = Color.FromArgb(243, 246, 250);
            pnlTop.BackColor = Color.FromArgb(22, 34, 55);
            statusStrip.BackColor = Color.White;
            statusStrip.ForeColor = Color.FromArgb(100, 116, 139);
            tabMain.BackColor = Color.FromArgb(22, 34, 55);
            StyleControls(this);
            StyleDataGridView(dgvClients);
            StyleDataGridView(dgvUsers);
        }

        private void StyleControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                Label label = control as Label;
                if (label != null)
                {
                    if (label.ForeColor == SystemColors.ControlText)
                        label.ForeColor = Color.FromArgb(51, 65, 85);
                }

                TextBox textBox = control as TextBox;
                if (textBox != null)
                {
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.BackColor = Color.White;
                    textBox.ForeColor = Color.FromArgb(30, 41, 59);
                }

                ComboBox comboBox = control as ComboBox;
                if (comboBox != null)
                {
                    comboBox.FlatStyle = FlatStyle.Flat;
                    comboBox.BackColor = Color.White;
                    comboBox.ForeColor = Color.FromArgb(30, 41, 59);
                }

                Button button = control as Button;
                if (button != null && !(button.Tag is Apartment))
                {
                    bool primary = button.BackColor == Color.FromArgb(37, 99, 235);
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderSize = 0;
                    button.BackColor = primary ? Color.FromArgb(37, 99, 235) : Color.FromArgb(241, 245, 249);
                    button.ForeColor = primary ? Color.White : Color.FromArgb(51, 65, 85);
                    button.UseVisualStyleBackColor = false;
                    button.Cursor = Cursors.Hand;
                    button.FlatAppearance.MouseOverBackColor = primary
                        ? Color.FromArgb(29, 78, 216)
                        : Color.FromArgb(226, 232, 240);
                    button.FlatAppearance.MouseDownBackColor = primary
                        ? Color.FromArgb(30, 64, 175)
                        : Color.FromArgb(203, 213, 225);
                }

                ListBox listBox = control as ListBox;
                if (listBox != null)
                {
                    listBox.BorderStyle = BorderStyle.FixedSingle;
                    listBox.BackColor = Color.FromArgb(248, 250, 252);
                    listBox.ForeColor = Color.FromArgb(51, 65, 85);
                }

                RichTextBox richTextBox = control as RichTextBox;
                if (richTextBox != null)
                {
                    richTextBox.BackColor = Color.White;
                    richTextBox.ForeColor = Color.FromArgb(51, 65, 85);
                    richTextBox.Font = new Font("Segoe UI", 10F);
                }

                StyleControls(control);
            }
        }

        private static void StyleDataGridView(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Color.White;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 42;
            grid.RowTemplate.Height = 38;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static void SetColumnHeader(DataGridView grid, string columnName, string headerText)
        {
            if (grid.Columns.Contains(columnName))
                grid.Columns[columnName].HeaderText = headerText;
        }

        // ================= загрузка из SQLite =================
        private void LoadClients()
        {
            _clients = new List<Client>();
            foreach (DataRow r in Db.Query("SELECT * FROM [Clients] ORDER BY [ID]").Rows)
            {
                Client c = new Client();
                c.Id = Convert.ToInt32(r["ID"]);
                c.Name = Db.Str(r["FIO"]);
                c.Pasport = Db.Str(r["Pasport"]);
                c.Phone = Db.Str(r["Phone"]);
                c.Source = Db.Str(r["Source"]);
                c.Stage = Db.Str(r["Stage"]);
                c.Manager = Db.Str(r["Manager"]);
                _clients.Add(c);
            }
            foreach (DataRow r in Db.Query("SELECT * FROM [Notes] ORDER BY [ID]").Rows)
            {
                int clientId = Convert.ToInt32(r["ClientID"]);
                Client c = _clients.FirstOrDefault(x => x.Id == clientId);
                if (c != null) c.History.Add(Db.Str(r["NoteDate"]) + " — " + Db.Str(r["NoteText"]));
            }
            BindClients();
        }

        private void BindClients()
        {
            string q = txtSearch.Text.Trim().ToLower();
            List<Client> shown = _clients
                .Where(c => c.Name.ToLower().Contains(q) || c.Phone.Contains(q)).ToList();
            dgvClients.DataSource = new BindingList<Client>(shown);
            if (dgvClients.Columns.Contains("Id")) dgvClients.Columns["Id"].Visible = false;
            if (dgvClients.Columns.Contains("History")) dgvClients.Columns["History"].Visible = false;
            SetColumnHeader(dgvClients, "Name", "ФИО");
            SetColumnHeader(dgvClients, "Pasport", "Паспорт");
            SetColumnHeader(dgvClients, "Phone", "Телефон");
            SetColumnHeader(dgvClients, "Source", "Источник");
            SetColumnHeader(dgvClients, "Stage", "Этап");
            SetColumnHeader(dgvClients, "Manager", "Менеджер");

            cmbClient.DataSource = new BindingList<Client>(_clients.ToList());
            cmbDeal.DataSource = new BindingList<Client>(_clients.ToList());
            ShowApartment();
        }

        private void LoadApartments()
        {
            _apartments.Clear();
            foreach (DataRow r in Db.Query("SELECT * FROM [Apartments] ORDER BY [FloorNo] DESC, [AptNo]").Rows)
            {
                Apartment a = new Apartment();
                a.Number = Convert.ToInt32(r["AptNo"]);
                a.Floor = Convert.ToInt32(r["FloorNo"]);
                a.Area = Convert.ToDouble(r["AreaM2"]);
                a.Status = (AptStatus)Enum.Parse(typeof(AptStatus), Db.Str(r["StatusName"]));
                a.ClientId = (r["ClientID"] == DBNull.Value) ? (int?)null : Convert.ToInt32(r["ClientID"]);
                _apartments.Add(a);
            }
        }

        // ================= шахматка =================
        private void BuildChessboard()
        {
            const int labelW = 80, w = 118, h = 66, gap = 8;
            int y = 16;
            foreach (var group in _apartments.GroupBy(a => a.Floor).OrderByDescending(g => g.Key))
            {
                Label floorLabel = new Label();
                floorLabel.Text = "Этаж " + group.Key;
                floorLabel.Location = new Point(12, y + 22);
                floorLabel.AutoSize = true;
                floorLabel.ForeColor = Color.Gray;
                pnlChess.Controls.Add(floorLabel);

                int x = labelW;
                foreach (Apartment apt in group)
                {
                    Button b = new Button();
                    b.Location = new Point(x, y);
                    b.Size = new Size(w, h);
                    b.Tag = apt;
                    b.FlatStyle = FlatStyle.Flat;
                    b.ForeColor = Color.White;
                    b.Cursor = Cursors.Hand;
                    b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    b.Text = "кв. " + apt.Number + "\n" + apt.Area + " м²";
                    b.FlatAppearance.BorderSize = 0;
                    b.Click += Apartment_Click;
                    pnlChess.Controls.Add(b);
                    _cells[apt] = b;
                    x += w + gap;
                }
                y += h + gap;
            }
            RefreshColors();
        }

        private bool Matches(Apartment a)
        {
            double from, to;
            decimal price;
            if (double.TryParse(txtAreaFrom.Text, out from) && a.Area < from) return false;
            if (double.TryParse(txtAreaTo.Text, out to) && a.Area > to) return false;
            if (cmbFloor.SelectedIndex > 0 && a.Floor != cmbFloor.SelectedIndex) return false;
            if (decimal.TryParse(txtPriceTo.Text, out price) && a.Price > price) return false;
            return true;
        }

        private void RefreshColors()
        {
            foreach (KeyValuePair<Apartment, Button> kv in _cells)
            {
                kv.Value.BackColor = Matches(kv.Key) ? Colors[kv.Key.Status] : Color.Gainsboro;
                kv.Value.FlatAppearance.BorderSize = (kv.Key == _selected) ? 3 : 0;
                kv.Value.FlatAppearance.BorderColor = Color.Black;
            }
        }

        private void Apartment_Click(object sender, EventArgs e)
        {
            _selected = (Apartment)((Button)sender).Tag;
            ShowApartment();
            RefreshColors();
        }

        private Client ClientById(int? id)
        {
            return id.HasValue ? _clients.FirstOrDefault(c => c.Id == id.Value) : null;
        }

        private void ShowApartment()
        {
            if (_selected == null) return;
            Client owner = ClientById(_selected.ClientId);
            lblAptTitle.Text = "Квартира " + _selected.Number;
            lblAptStatus.Text = Names[_selected.Status] + " · этаж " + _selected.Floor;
            lblAptArea.Text = _selected.Area + " м²";
            lblAptPrice.Text = _selected.Price.ToString("N0") + " ₽";
            if (owner != null) cmbClient.SelectedItem = owner; else cmbClient.SelectedIndex = -1;
            lblStatus.Text = "Выбрана кв. " + _selected.Number + (owner != null ? " · клиент: " + owner.Name : "");
        }

        // Меняет статус и сразу сохраняет в SQLite
        private void ChangeStatus(AptStatus from1, AptStatus from2, AptStatus to, bool needClient, bool clearClient)
        {
            if (_selected == null) { MessageBox.Show("Сначала выберите квартиру.", "Внимание!"); return; }
            if (_selected.Status != from1 && _selected.Status != from2)
            {
                MessageBox.Show("Для этой квартиры действие недоступно (статус: " + Names[_selected.Status] + ").", "Внимание!");
                return;
            }
            Client client = cmbClient.SelectedItem as Client;
            if (needClient && client == null)
            {
                MessageBox.Show("Выберите клиента в карточке квартиры.", "Внимание!");
                return;
            }

            int? newClientId = clearClient ? (int?)null : (client != null ? (int?)client.Id : _selected.ClientId);
            try
            {
                Db.Exec("UPDATE [Apartments] SET [StatusName] = ?, [ClientID] = ? WHERE [AptNo] = ?",
                        to.ToString(), newClientId.HasValue ? (object)newClientId.Value : null, _selected.Number);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить в базу:\n" + ex.Message, "Внимание!");
                return;
            }
            _selected.Status = to;
            _selected.ClientId = newClientId;
            ShowApartment();
            RefreshColors();
        }

        private void btnBook_Click(object sender, EventArgs e)   { ChangeStatus(AptStatus.Free, AptStatus.Free, AptStatus.Booked, true, false); }
        private void btnDeal_Click(object sender, EventArgs e)   { ChangeStatus(AptStatus.Free, AptStatus.Booked, AptStatus.Process, true, false); }
        private void btnUnbook_Click(object sender, EventArgs e) { ChangeStatus(AptStatus.Booked, AptStatus.Booked, AptStatus.Free, false, true); }
        private void btnApply_Click(object sender, EventArgs e)  { RefreshColors(); }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAreaFrom.Clear(); txtAreaTo.Clear(); txtPriceTo.Clear(); cmbFloor.SelectedIndex = 0;
            RefreshColors();
        }

        // ================= CRM =================
        private Client CurrentClient()
        {
            if (dgvClients.CurrentRow == null) return null;
            return dgvClients.CurrentRow.DataBoundItem as Client;
        }

        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            Client c = CurrentClient();
            if (c != null)
            {
                lblClientName.Text = c.Name + "\n" + c.Phone;
                lstHistory.DataSource = null;
                lstHistory.DataSource = c.History.ToList();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_clients != null) BindClients();
        }

        private void btnNewClient_Click(object sender, EventArgs e)
        {
            using (NewClientForm form = new NewClientForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Db.Exec("INSERT INTO [Clients] ([FIO], [Pasport], [Phone], [Source], [Stage], [Manager]) VALUES (?, ?, ?, ?, ?, ?)",
                            form.Fio, form.Pasport, form.Phone, form.Source, form.Stage, form.Manager);
                    LoadClients();
                    MessageBox.Show("Клиент добавлен", "Внимание!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка выполнения запроса:\n" + ex.Message, "Внимание!");
                }
            }
        }

        private void btnAddNote_Click(object sender, EventArgs e)
        {
            Client c = CurrentClient();
            if (c == null || txtNote.Text.Trim().Length == 0) return;
            try
            {
                Db.Exec("INSERT INTO [Notes] ([ClientID], [NoteDate], [NoteText]) VALUES (?, ?, ?)",
                        c.Id, DateTime.Now.ToString("dd.MM.yyyy"), txtNote.Text.Trim());
                txtNote.Clear();
                int id = c.Id;
                LoadClients();
                foreach (DataGridViewRow row in dgvClients.Rows)
                {
                    Client rc = row.DataBoundItem as Client;
                    if (rc != null && rc.Id == id) { dgvClients.CurrentCell = row.Cells[0]; break; }
                }
                dgvClients_SelectionChanged(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить запись:\n" + ex.Message, "Внимание!");
            }
        }

        // ================= договоры =================
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            Client client = cmbDeal.SelectedItem as Client;
            string aptNo = _selected != null ? _selected.Number.ToString() : "—";
            string price = _selected != null ? _selected.Price.ToString("N0") + " ₽" : "—";
            rtbPreview.Text =
                cmbTemplate.Text.ToUpper() + "\n\n" +
                "г. Нижний Новгород, " + DateTime.Now.ToString("dd.MM.yyyy") + "\n\n" +
                "Застройщик: [Наименование компании-застройщика]\n" +
                "Покупатель: " + (client != null ? client.Name : "—") + "\n" +
                "Паспорт: " + (client != null ? client.Pasport : "—") + "\n" +
                "Объект: ЖК «Tap», квартира № " + aptNo + "\n" +
                "Стоимость: " + price + "\n";
        }

        // ================= аналитика (по данным из базы) =================
        private void btnBuild_Click(object sender, EventArgs e) { pnlFunnel.Invalidate(); }

        private void pnlFunnel_Paint(object sender, PaintEventArgs e)
        {
            string[] names = { "Клиенты (лиды)", "Бронь", "Оформление", "Продано" };
            int[] values =
            {
                _clients.Count,
                _apartments.Count(a => a.Status == AptStatus.Booked),
                _apartments.Count(a => a.Status == AptStatus.Process),
                _apartments.Count(a => a.Status == AptStatus.Sold)
            };
            Color[] colors =
            {
                Color.FromArgb(37, 99, 235), Color.FromArgb(59, 130, 246),
                Color.FromArgb(96, 165, 250), Color.FromArgb(147, 197, 253)
            };
            e.Graphics.Clear(Color.White);
            using (Font title = new Font("Segoe UI", 14F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
                e.Graphics.DrawString(cmbReport.Text, title, textBrush, 24, 22);

            int maxValue = Math.Max(values.Max(), 1);
            int barWidth = Math.Max(160, pnlFunnel.ClientSize.Width - 330);
            int y = 78;
            for (int i = 0; i < names.Length; i++)
            {
                int width = Math.Max(8, (int)(barWidth * values[i] / (double)maxValue));
                using (SolidBrush track = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    e.Graphics.FillRectangle(track, 24, y, barWidth, 34);
                using (SolidBrush br = new SolidBrush(colors[i]))
                    e.Graphics.FillRectangle(br, 24, y, width, 34);
                using (Font labelFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(51, 65, 85)))
                    e.Graphics.DrawString(names[i] + "  ·  " + values[i], labelFont, textBrush, 36 + barWidth, y + 8);
                y += 54;
            }
        }

        // ================= боковое меню (вкладки слева) =================
        private void tabMain_DrawItem(object sender, DrawItemEventArgs e)
        {
            bool selected = e.Index == tabMain.SelectedIndex;
            using (SolidBrush br = new SolidBrush(selected ? Color.FromArgb(37, 52, 77) : Color.FromArgb(22, 34, 55)))
                e.Graphics.FillRectangle(br, e.Bounds);
            if (selected)
            {
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(96, 165, 250)))
                    e.Graphics.FillRectangle(accent, e.Bounds.X, e.Bounds.Y + 10, 4, e.Bounds.Height - 20);
            }
            Rectangle textRect = new Rectangle(e.Bounds.X + 14, e.Bounds.Y, e.Bounds.Width - 14, e.Bounds.Height);
            using (Font tabFont = new Font("Segoe UI", 9.5F, selected ? FontStyle.Bold : FontStyle.Regular))
                TextRenderer.DrawText(e.Graphics, tabMain.TabPages[e.Index].Text, tabFont, textRect, Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void cmbFloor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
