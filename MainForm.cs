using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class MainForm : Form
    {
        private readonly List<Apartment> _apartments = new List<Apartment>();
        private readonly List<House> _houses = new List<House>();
        private readonly Dictionary<Apartment, Button> _cells = new Dictionary<Apartment, Button>();
        private List<Client> _clients = new List<Client>();
        private Apartment _selected;
        private ComboBox _cmbHouse;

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

            btnAddUser.Click += btnAddUser_Click;
            btnChangeRole.Click += btnChangeRole_Click;
            btnBlock.Click += btnBlock_Click;
            btnExport.Click += btnExport_Click;
            btnPdf.Click += btnPdf_Click;

            // Кнопка «+ Квартира» на панели фильтров
            Button btnAddApt = new Button();
            btnAddApt.Text = "+ Квартира";
            btnAddApt.Location = new Point(700, 30);
            btnAddApt.Size = new Size(115, 27);
            btnAddApt.BackColor = Color.FromArgb(37, 99, 235);
            btnAddApt.ForeColor = Color.White;
            btnAddApt.FlatStyle = FlatStyle.Flat;
            btnAddApt.FlatAppearance.BorderSize = 0;
            btnAddApt.Cursor = Cursors.Hand;
            btnAddApt.Click += btnAddApt_Click;
            pnlFilters.Controls.Add(btnAddApt);

            // Выбор дома и кнопки «+ Дом», «+ Этаж» на панели легенды
            Label lblHouse = new Label { Text = "Дом:", AutoSize = true, Location = new Point(480, 7) };
            _cmbHouse = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(520, 4), Size = new Size(150, 24) };
            _cmbHouse.SelectedIndexChanged += delegate { UpdateFloorFilter(); BuildChessboard(); };

            Button btnAddHouse = new Button
            {
                Text = "+ Дом",
                Location = new Point(680, 3),
                Size = new Size(80, 26),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAddHouse.FlatAppearance.BorderSize = 0;
            btnAddHouse.Click += btnAddHouse_Click;

            Button btnAddFloor = new Button
            {
                Text = "+ Этаж",
                Location = new Point(768, 3),
                Size = new Size(80, 26),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(51, 65, 85),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAddFloor.FlatAppearance.BorderSize = 0;
            btnAddFloor.Click += btnAddFloor_Click;

            pnlLegend.Controls.AddRange(new Control[] { lblHouse, _cmbHouse, btnAddHouse, btnAddFloor });

            Button btnDeleteHouse = new Button
            {
                Text = "Удалить дом",
                Location = new Point(856, 3),
                Size = new Size(105, 26),
                BackColor = Color.FromArgb(254, 226, 226),
                ForeColor = Color.FromArgb(185, 28, 28),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDeleteHouse.FlatAppearance.BorderSize = 0;
            btnDeleteHouse.Click += btnDeleteHouse_Click;
            pnlLegend.Controls.Add(btnDeleteHouse);

            Button btnEditApt = new Button
            {
                Text = "Изменить квартиру",
                Location = new Point(16, 466),
                Size = new Size(250, 34),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(51, 65, 85),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnEditApt.FlatAppearance.BorderSize = 0;
            btnEditApt.Click += btnEditApt_Click;
            pnlAptCard.Controls.Add(btnEditApt);

            Button btnDeleteApt = new Button
            {
                Text = "Удалить квартиру",
                Location = new Point(16, 508),
                Size = new Size(250, 34),
                BackColor = Color.FromArgb(254, 226, 226),
                ForeColor = Color.FromArgb(185, 28, 28),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDeleteApt.FlatAppearance.BorderSize = 0;
            btnDeleteApt.Click += btnDeleteApt_Click;
            pnlAptCard.Controls.Add(btnDeleteApt);

            if (Session.Current != null)
            {
                lblUser.Text = Session.Current.FullName;
                cmbRole.SelectedItem = Session.Current.Role;
            }

            try
            {
                Db.EnsureDatabase();
                LoadClients();
                LoadApartments();
                LoadHouses();
                BuildChessboard();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть базу SQLite:\n" + ex.Message, "Внимание!");
            }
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
                a.HouseId = (r["HouseID"] == DBNull.Value) ? 1 : Convert.ToInt32(r["HouseID"]);
                _apartments.Add(a);
            }
        }

        private House CurrentHouse()
        {
            return _cmbHouse != null ? _cmbHouse.SelectedItem as House : null;
        }

        private void LoadHouses(int? selectId = null)
        {
            _houses.Clear();
            foreach (DataRow r in Db.Query("SELECT * FROM [Houses] ORDER BY [ID]").Rows)
            {
                _houses.Add(new House
                {
                    Id = Convert.ToInt32(r["ID"]),
                    Name = Db.Str(r["Name"]),
                    FloorsCount = Convert.ToInt32(r["FloorsCount"])
                });
            }
            _cmbHouse.DataSource = null;
            _cmbHouse.DataSource = _houses.ToList();
            if (selectId.HasValue)
            {
                House target = _houses.FirstOrDefault(h => h.Id == selectId.Value);
                if (target != null) _cmbHouse.SelectedItem = target;
            }
            UpdateFloorFilter();
        }

        private void UpdateFloorFilter()
        {
            House h = CurrentHouse();
            int floors = h != null ? h.FloorsCount : 5;
            cmbFloor.Items.Clear();
            cmbFloor.Items.Add("Все");
            for (int i = 1; i <= floors; i++) cmbFloor.Items.Add(i.ToString());
            cmbFloor.SelectedIndex = 0;
        }

        private void BuildChessboard()
        {
            pnlChess.Controls.Clear();
            _cells.Clear();
            House house = CurrentHouse();
            if (house == null) return;

            const int labelW = 80, w = 118, h = 66, gap = 8;
            int y = 16;
            var houseApts = _apartments.Where(a => a.HouseId == house.Id).ToList();
            int maxFloor = Math.Max(house.FloorsCount, houseApts.Count > 0 ? houseApts.Max(a => a.Floor) : 1);

            for (int floor = maxFloor; floor >= 1; floor--)
            {
                Label floorLabel = new Label();
                floorLabel.Text = "Этаж " + floor;
                floorLabel.Location = new Point(12, y + 22);
                floorLabel.AutoSize = true;
                floorLabel.ForeColor = Color.Gray;
                pnlChess.Controls.Add(floorLabel);

                int x = labelW;
                foreach (Apartment apt in houseApts.Where(a => a.Floor == floor).OrderBy(a => a.Number))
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

        private void btnBook_Click(object sender, EventArgs e) { ChangeStatus(AptStatus.Free, AptStatus.Free, AptStatus.Booked, true, false); }
        private void btnDeal_Click(object sender, EventArgs e) { ChangeStatus(AptStatus.Free, AptStatus.Booked, AptStatus.Process, true, false); }
        private void btnUnbook_Click(object sender, EventArgs e) { ChangeStatus(AptStatus.Booked, AptStatus.Booked, AptStatus.Free, false, true); }
        private void btnApply_Click(object sender, EventArgs e) { RefreshColors(); }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAreaFrom.Clear(); txtAreaTo.Clear(); txtPriceTo.Clear(); cmbFloor.SelectedIndex = 0;
            RefreshColors();
        }

        private void btnAddHouse_Click(object sender, EventArgs e)
        {
            string defaultName = "Дом " + (_houses.Count + 1);
            using (Form f = new Form
            {
                Text = "Новый дом",
                ClientSize = new Size(320, 150),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                Label l1 = new Label { Text = "Название:", Location = new Point(16, 20), AutoSize = true };
                TextBox txtName = new TextBox { Text = defaultName, Location = new Point(110, 17), Size = new Size(185, 24) };
                Label l2 = new Label { Text = "Этажей:", Location = new Point(16, 56), AutoSize = true };
                NumericUpDown numFl = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 5, Location = new Point(110, 53), Size = new Size(80, 24) };
                Button ok = new Button { Text = "Создать", DialogResult = DialogResult.OK, Location = new Point(110, 98), Size = new Size(90, 30) };
                Button cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Location = new Point(205, 98), Size = new Size(90, 30) };
                f.Controls.AddRange(new Control[] { l1, txtName, l2, numFl, ok, cancel });
                f.AcceptButton = ok;

                if (f.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(txtName.Text)) return;
                try
                {
                    int newId = Db.Insert("INSERT INTO [Houses] ([Name], [FloorsCount]) VALUES (?, ?)", txtName.Text.Trim(), (int)numFl.Value);
                    LoadHouses(newId);
                    BuildChessboard();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось создать дом:\n" + ex.Message, "Внимание!");
                }
            }
        }

        private void btnAddFloor_Click(object sender, EventArgs e)
        {
            House h = CurrentHouse();
            if (h == null) return;
            int newFloors = h.FloorsCount + 1;
            Db.Exec("UPDATE [Houses] SET [FloorsCount] = ? WHERE [ID] = ?", newFloors, h.Id);
            LoadHouses(h.Id);
            BuildChessboard();
            MessageBox.Show("Добавлен этаж " + newFloors + " в «" + h.Name + "».", "Готово");
        }

        private void btnAddApt_Click(object sender, EventArgs e)
        {
            House h = CurrentHouse();
            if (h == null) return;
            int nextNo = _apartments.Count > 0 ? _apartments.Max(a => a.Number) + 1 : 1;
            using (AddApartmentForm form = new AddApartmentForm(_clients, nextNo, h.FloorsCount))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Db.Exec("INSERT INTO [Apartments] ([AptNo], [FloorNo], [AreaM2], [StatusName], [ClientID], [HouseID]) VALUES (?, ?, ?, ?, ?, ?)",
                        form.AptNo, form.FloorNo, form.AreaM2, form.Status.ToString(),
                        form.ClientId.HasValue ? (object)form.ClientId.Value : null, h.Id);
                    LoadApartments();
                    BuildChessboard();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось добавить квартиру (возможно, такой номер уже существует):\n" + ex.Message, "Внимание!");
                }
            }
        }

        private void btnDeleteApt_Click(object sender, EventArgs e)
        {
            if (_selected == null)
            {
                MessageBox.Show("Сначала выберите квартиру на шахматке.", "Внимание!");
                return;
            }

            DialogResult res = MessageBox.Show(
                "Удалить квартиру № " + _selected.Number + "?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (res != DialogResult.Yes) return;

            try
            {
                Db.Exec("DELETE FROM [Apartments] WHERE [AptNo] = ?", _selected.Number);
                _selected = null;

                lblAptTitle.Text = "Выберите квартиру";
                lblAptStatus.Text = "—";
                lblAptArea.Text = "—";
                lblAptPrice.Text = "—";
                cmbClient.SelectedIndex = -1;
                lblStatus.Text = "Квартира удалена";

                LoadApartments();
                BuildChessboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить квартиру:\n" + ex.Message, "Внимание!");
            }
        }

        private void btnDeleteHouse_Click(object sender, EventArgs e)
        {
            House h = CurrentHouse();
            if (h == null) return;

            if (_houses.Count <= 1)
            {
                MessageBox.Show("Нельзя удалить единственный дом в системе.", "Внимание!");
                return;
            }

            bool hasApartments = _apartments.Any(a => a.HouseId == h.Id);
            if (hasApartments)
            {
                MessageBox.Show(
                    "Нельзя удалить дом «" + h.Name + "», пока в нём есть квартиры. Сначала удалите все квартиры в этом доме.",
                    "Внимание!");
                return;
            }

            DialogResult res = MessageBox.Show(
                "Удалить пустой дом «" + h.Name + "»?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (res != DialogResult.Yes) return;

            try
            {
                Db.Exec("DELETE FROM [Houses] WHERE [ID] = ?", h.Id);
                _selected = null;
                LoadHouses();
                BuildChessboard();
                lblStatus.Text = "Дом удалён";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить дом:\n" + ex.Message, "Внимание!");
            }
        }

        private void btnEditApt_Click(object sender, EventArgs e)
        {
            House h = CurrentHouse();
            if (_selected == null || h == null)
            {
                MessageBox.Show("Сначала выберите квартиру на шахматке.", "Внимание!");
                return;
            }

            int oldAptNo = _selected.Number;
            using (AddApartmentForm form = new AddApartmentForm(_clients, oldAptNo, h.FloorsCount, _selected))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Db.Exec("UPDATE [Apartments] SET [AptNo] = ?, [FloorNo] = ?, [AreaM2] = ?, [StatusName] = ?, [ClientID] = ? WHERE [AptNo] = ?",
                        form.AptNo, form.FloorNo, form.AreaM2, form.Status.ToString(),
                        form.ClientId.HasValue ? (object)form.ClientId.Value : null, oldAptNo);

                    LoadApartments();
                    _selected = _apartments.FirstOrDefault(a => a.Number == form.AptNo);
                    BuildChessboard();
                    ShowApartment();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось изменить квартиру:\n" + ex.Message, "Внимание!");
                }
            }
        }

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
                    if (rc != null && rc.Id == id) { dgvClients.CurrentCell = row.Cells["Name"]; break; }
                }
                dgvClients_SelectionChanged(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить запись:\n" + ex.Message, "Внимание!");
            }
        }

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

        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbPreview.Text))
            {
                MessageBox.Show("Сначала сформируйте договор.", "Внимание!");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Документ Word/RTF (*.rtf)|*.rtf|Текстовый файл (*.txt)|*.txt";
                sfd.FileName = "Договор_" + DateTime.Now.ToString("yyyy-MM-dd");
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                if (sfd.FileName.EndsWith(".rtf", StringComparison.OrdinalIgnoreCase))
                    rtbPreview.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                else
                    File.WriteAllText(sfd.FileName, rtbPreview.Text, new UTF8Encoding(true));

                MessageBox.Show("Договор сохранён:\n" + sfd.FileName, "Готово");
            }
        }

        private void btnBuild_Click(object sender, EventArgs e) { pnlFunnel.Invalidate(); }

        private static string Csv(object value)
        {
            string s = (value == null ? "" : value.ToString()).Replace("\"", "\"\"");
            return "\"" + s + "\"";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            string reportType = string.IsNullOrEmpty(cmbReport.Text) ? "Воронка продаж" : cmbReport.Text;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файл для Excel (*.csv)|*.csv";
                sfd.FileName = reportType + "_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".csv";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                string author = Session.Current != null ? Session.Current.FullName : "Неизвестно";

                sb.AppendLine(Csv("Отчёт:") + ";" + Csv(reportType));
                sb.AppendLine(Csv("Период:") + ";" + Csv(dtFrom.Value.ToString("dd.MM.yyyy") + " — " + dtTo.Value.ToString("dd.MM.yyyy")));
                sb.AppendLine(Csv("Сформирован:") + ";" + Csv(DateTime.Now.ToString("dd.MM.yyyy HH:mm")));
                sb.AppendLine(Csv("Сотрудник:") + ";" + Csv(author));
                sb.AppendLine();

                if (reportType == "Эффективность менеджеров")
                {
                    sb.AppendLine("Менеджер;Всего клиентов;Бронь;Оформление;Продано;Сумма продаж и оформления, ₽");

                    var managers = _clients
                        .GroupBy(c => string.IsNullOrWhiteSpace(c.Manager) ? "Не назначен" : c.Manager.Trim())
                        .OrderByDescending(g => g.Count());

                    foreach (var g in managers)
                    {
                        var clientIds = new HashSet<int>(g.Select(c => c.Id));
                        var mgrApts = _apartments.Where(a => a.ClientId.HasValue && clientIds.Contains(a.ClientId.Value)).ToList();

                        int booked = mgrApts.Count(a => a.Status == AptStatus.Booked);
                        int process = mgrApts.Count(a => a.Status == AptStatus.Process);
                        int sold = mgrApts.Count(a => a.Status == AptStatus.Sold);
                        decimal sum = mgrApts
                            .Where(a => a.Status == AptStatus.Process || a.Status == AptStatus.Sold)
                            .Sum(a => a.Price);

                        sb.AppendLine(string.Join(";",
                            Csv(g.Key), g.Count(), booked, process, sold, sum.ToString("0")));
                    }
                }
                else
                {
                    int totalApts = Math.Max(_apartments.Count, 1);
                    int leads = _clients.Count;

                    sb.AppendLine("Этап;Количество;Доля от фонда, %;Площадь, м²;Сумма, ₽");
                    foreach (AptStatus st in Enum.GetValues(typeof(AptStatus)))
                    {
                        var list = _apartments.Where(a => a.Status == st).ToList();
                        double pct = list.Count * 100.0 / totalApts;
                        double area = list.Sum(a => a.Area);
                        decimal sum = list.Sum(a => a.Price);

                        sb.AppendLine(string.Join(";",
                            Csv(Names[st]), list.Count, pct.ToString("0.0"), area.ToString("0.0"), sum.ToString("0")));
                    }

                    int soldCount = _apartments.Count(a => a.Status == AptStatus.Sold);
                    double conversion = leads > 0 ? soldCount * 100.0 / leads : 0;
                    decimal totalSoldSum = _apartments.Where(a => a.Status == AptStatus.Sold).Sum(a => a.Price);

                    sb.AppendLine();
                    sb.AppendLine("Всего клиентов (лидов);" + leads);
                    sb.AppendLine("Конверсия из лида в продажу, %;" + conversion.ToString("0.0"));
                    sb.AppendLine("Выручка по проданным квартирам, ₽;" + totalSoldSum.ToString("0"));
                    sb.AppendLine();

                    sb.AppendLine("Детализация по квартирам");
                    sb.AppendLine("№ кв.;Этаж;Площадь, м²;Цена, ₽;Статус;Клиент;Телефон;Менеджер");
                    foreach (Apartment a in _apartments.OrderBy(x => x.Number))
                    {
                        Client owner = ClientById(a.ClientId);
                        sb.AppendLine(string.Join(";",
                            a.Number,
                            a.Floor,
                            a.Area.ToString("0.0"),
                            a.Price.ToString("0"),
                            Csv(Names[a.Status]),
                            Csv(owner != null ? owner.Name : "—"),
                            Csv(owner != null ? owner.Phone : "—"),
                            Csv(owner != null ? owner.Manager : "—")));
                    }
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Подробный отчёт сохранён:\n" + sfd.FileName, "Готово");
            }
        }

        private void LoadUsers()
        {
            DataTable dt = Db.Query("SELECT [ID], [Login], [FullName], [RoleName], [IsActive] FROM [Users] ORDER BY [ID]");
            dgvUsers.DataSource = dt;
            if (dgvUsers.Columns.Contains("ID")) dgvUsers.Columns["ID"].Visible = false;
            SetColumnHeader(dgvUsers, "Login", "Логин");
            SetColumnHeader(dgvUsers, "FullName", "Сотрудник");
            SetColumnHeader(dgvUsers, "RoleName", "Роль");
            SetColumnHeader(dgvUsers, "IsActive", "Активен");
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Добавлять сотрудников может только администратор.", "Доступ запрещён");
                return;
            }

            using (AddUserForm form = new AddUserForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    Db.AddUser(form.LoginName, form.FullName, form.Role, form.Password);
                    LoadUsers();
                    MessageBox.Show("Сотрудник добавлен.", "Готово");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка добавления (возможно, логин уже занят):\n" + ex.Message, "Внимание!");
                }
            }
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Менять роли может только администратор.", "Доступ запрещён");
                return;
            }
            if (dgvUsers.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["ID"].Value);
            string currentRole = Db.Str(dgvUsers.CurrentRow.Cells["RoleName"].Value);
            int idx = Array.IndexOf(Session.Roles, currentRole);
            string nextRole = Session.Roles[(idx + 1) % Session.Roles.Length];

            Db.Exec("UPDATE [Users] SET [RoleName] = ? WHERE [ID] = ?", nextRole, id);
            LoadUsers();
        }

        private void btnBlock_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                MessageBox.Show("Блокировать сотрудников может только администратор.", "Доступ запрещён");
                return;
            }
            if (dgvUsers.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["ID"].Value);
            if (Session.Current != null && id == Session.Current.Id)
            {
                MessageBox.Show("Нельзя заблокировать собственную учётную запись.", "Внимание!");
                return;
            }

            bool active = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["IsActive"].Value);
            Db.Exec("UPDATE [Users] SET [IsActive] = ? WHERE [ID] = ?", !active, id);
            LoadUsers();
        }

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