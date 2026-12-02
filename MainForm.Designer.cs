namespace WindowsFormsApplication1
{
    partial class MainForm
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
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabChess = new System.Windows.Forms.TabPage();
            this.pnlChess = new System.Windows.Forms.Panel();
            this.pnlAptCard = new System.Windows.Forms.Panel();
            this.lblAptTitle = new System.Windows.Forms.Label();
            this.lblAptStatus = new System.Windows.Forms.Label();
            this.lblAptAreaCaption = new System.Windows.Forms.Label();
            this.lblAptArea = new System.Windows.Forms.Label();
            this.lblAptPriceCaption = new System.Windows.Forms.Label();
            this.lblAptPrice = new System.Windows.Forms.Label();
            this.lblPayment = new System.Windows.Forms.Label();
            this.cmbPayment = new System.Windows.Forms.ComboBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.numDiscount = new System.Windows.Forms.NumericUpDown();
            this.lblClient = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnDeal = new System.Windows.Forms.Button();
            this.btnUnbook = new System.Windows.Forms.Button();
            this.pnlLegend = new System.Windows.Forms.Panel();
            this.lblLegendFree = new System.Windows.Forms.Label();
            this.lblLegendBooked = new System.Windows.Forms.Label();
            this.lblLegendProcess = new System.Windows.Forms.Label();
            this.lblLegendSold = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.lblAreaFrom = new System.Windows.Forms.Label();
            this.txtAreaFrom = new System.Windows.Forms.TextBox();
            this.lblAreaTo = new System.Windows.Forms.Label();
            this.txtAreaTo = new System.Windows.Forms.TextBox();
            this.lblFloor = new System.Windows.Forms.Label();
            this.cmbFloor = new System.Windows.Forms.ComboBox();
            this.lblPriceTo = new System.Windows.Forms.Label();
            this.txtPriceTo = new System.Windows.Forms.TextBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.tabClients = new System.Windows.Forms.TabPage();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.pnlClientCard = new System.Windows.Forms.Panel();
            this.lblClientHeader = new System.Windows.Forms.Label();
            this.lblClientName = new System.Windows.Forms.Label();
            this.lblHistory = new System.Windows.Forms.Label();
            this.lstHistory = new System.Windows.Forms.ListBox();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnAddNote = new System.Windows.Forms.Button();
            this.pnlClientTop = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnNewClient = new System.Windows.Forms.Button();
            this.tabContracts = new System.Windows.Forms.TabPage();
            this.rtbPreview = new System.Windows.Forms.RichTextBox();
            this.pnlContractTop = new System.Windows.Forms.Panel();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.cmbTemplate = new System.Windows.Forms.ComboBox();
            this.lblDeal = new System.Windows.Forms.Label();
            this.cmbDeal = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.tabAnalytics = new System.Windows.Forms.TabPage();
            this.pnlFunnel = new System.Windows.Forms.Panel();
            this.pnlAnTop = new System.Windows.Forms.Panel();
            this.cmbReport = new System.Windows.Forms.ComboBox();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.btnBuild = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.tabAdmin = new System.Windows.Forms.TabPage();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.pnlAdminBottom = new System.Windows.Forms.Panel();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnChangeRole = new System.Windows.Forms.Button();
            this.btnBlock = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblDb = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.tabMain.SuspendLayout();
            this.tabChess.SuspendLayout();
            this.pnlAptCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscount)).BeginInit();
            this.pnlLegend.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.tabClients.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.pnlClientCard.SuspendLayout();
            this.pnlClientTop.SuspendLayout();
            this.tabContracts.SuspendLayout();
            this.pnlContractTop.SuspendLayout();
            this.tabAnalytics.SuspendLayout();
            this.pnlAnTop.SuspendLayout();
            this.tabAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.pnlAdminBottom.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tabMain.Controls.Add(this.tabChess);
            this.tabMain.Controls.Add(this.tabClients);
            this.tabMain.Controls.Add(this.tabContracts);
            this.tabMain.Controls.Add(this.tabAnalytics);
            this.tabMain.Controls.Add(this.tabAdmin);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabMain.ItemSize = new System.Drawing.Size(44, 170);
            this.tabMain.Location = new System.Drawing.Point(0, 52);
            this.tabMain.Multiline = true;
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1280, 686);
            this.tabMain.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabMain.TabIndex = 0;
            this.tabMain.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tabMain_DrawItem);
            // 
            // tabChess
            // 
            this.tabChess.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.tabChess.Controls.Add(this.pnlChess);
            this.tabChess.Controls.Add(this.pnlAptCard);
            this.tabChess.Controls.Add(this.pnlLegend);
            this.tabChess.Controls.Add(this.pnlFilters);
            this.tabChess.Location = new System.Drawing.Point(174, 4);
            this.tabChess.Name = "tabChess";
            this.tabChess.Size = new System.Drawing.Size(1102, 678);
            this.tabChess.TabIndex = 0;
            this.tabChess.Text = "Квартиры";
            // 
            // pnlChess
            // 
            this.pnlChess.AutoScroll = true;
            this.pnlChess.BackColor = System.Drawing.Color.White;
            this.pnlChess.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChess.Location = new System.Drawing.Point(0, 104);
            this.pnlChess.Name = "pnlChess";
            this.pnlChess.Size = new System.Drawing.Size(812, 574);
            this.pnlChess.TabIndex = 0;
            // 
            // pnlAptCard
            // 
            this.pnlAptCard.BackColor = System.Drawing.Color.White;
            this.pnlAptCard.Controls.Add(this.lblAptTitle);
            this.pnlAptCard.Controls.Add(this.lblAptStatus);
            this.pnlAptCard.Controls.Add(this.lblAptAreaCaption);
            this.pnlAptCard.Controls.Add(this.lblAptArea);
            this.pnlAptCard.Controls.Add(this.lblAptPriceCaption);
            this.pnlAptCard.Controls.Add(this.lblAptPrice);
            this.pnlAptCard.Controls.Add(this.lblPayment);
            this.pnlAptCard.Controls.Add(this.cmbPayment);
            this.pnlAptCard.Controls.Add(this.lblDiscount);
            this.pnlAptCard.Controls.Add(this.numDiscount);
            this.pnlAptCard.Controls.Add(this.lblClient);
            this.pnlAptCard.Controls.Add(this.cmbClient);
            this.pnlAptCard.Controls.Add(this.btnBook);
            this.pnlAptCard.Controls.Add(this.btnDeal);
            this.pnlAptCard.Controls.Add(this.btnUnbook);
            this.pnlAptCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlAptCard.Location = new System.Drawing.Point(812, 104);
            this.pnlAptCard.Name = "pnlAptCard";
            this.pnlAptCard.Size = new System.Drawing.Size(290, 574);
            this.pnlAptCard.TabIndex = 1;
            // 
            // lblAptTitle
            // 
            this.lblAptTitle.AutoSize = true;
            this.lblAptTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAptTitle.Location = new System.Drawing.Point(16, 16);
            this.lblAptTitle.Name = "lblAptTitle";
            this.lblAptTitle.Size = new System.Drawing.Size(196, 25);
            this.lblAptTitle.TabIndex = 0;
            this.lblAptTitle.Text = "Выберите квартиру";
            // 
            // lblAptStatus
            // 
            this.lblAptStatus.AutoSize = true;
            this.lblAptStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAptStatus.Location = new System.Drawing.Point(16, 46);
            this.lblAptStatus.Name = "lblAptStatus";
            this.lblAptStatus.Size = new System.Drawing.Size(23, 19);
            this.lblAptStatus.TabIndex = 1;
            this.lblAptStatus.Text = "—";
            // 
            // lblAptAreaCaption
            // 
            this.lblAptAreaCaption.AutoSize = true;
            this.lblAptAreaCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAptAreaCaption.Location = new System.Drawing.Point(16, 78);
            this.lblAptAreaCaption.Name = "lblAptAreaCaption";
            this.lblAptAreaCaption.Size = new System.Drawing.Size(68, 19);
            this.lblAptAreaCaption.TabIndex = 2;
            this.lblAptAreaCaption.Text = "Площадь";
            // 
            // lblAptArea
            // 
            this.lblAptArea.AutoSize = true;
            this.lblAptArea.Location = new System.Drawing.Point(16, 96);
            this.lblAptArea.Name = "lblAptArea";
            this.lblAptArea.Size = new System.Drawing.Size(23, 19);
            this.lblAptArea.TabIndex = 3;
            this.lblAptArea.Text = "—";
            // 
            // lblAptPriceCaption
            // 
            this.lblAptPriceCaption.AutoSize = true;
            this.lblAptPriceCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAptPriceCaption.Location = new System.Drawing.Point(16, 124);
            this.lblAptPriceCaption.Name = "lblAptPriceCaption";
            this.lblAptPriceCaption.Size = new System.Drawing.Size(41, 19);
            this.lblAptPriceCaption.TabIndex = 4;
            this.lblAptPriceCaption.Text = "Цена";
            // 
            // lblAptPrice
            // 
            this.lblAptPrice.AutoSize = true;
            this.lblAptPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAptPrice.Location = new System.Drawing.Point(16, 142);
            this.lblAptPrice.Name = "lblAptPrice";
            this.lblAptPrice.Size = new System.Drawing.Size(23, 19);
            this.lblAptPrice.TabIndex = 5;
            this.lblAptPrice.Text = "—";
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPayment.Location = new System.Drawing.Point(16, 174);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(106, 19);
            this.lblPayment.TabIndex = 6;
            this.lblPayment.Text = "Способ оплаты";
            // 
            // cmbPayment
            // 
            this.cmbPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPayment.Items.AddRange(new object[] {
            "100% оплата",
            "Рассрочка",
            "Ипотека"});
            this.cmbPayment.Location = new System.Drawing.Point(16, 192);
            this.cmbPayment.Name = "cmbPayment";
            this.cmbPayment.Size = new System.Drawing.Size(250, 25);
            this.cmbPayment.TabIndex = 7;
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDiscount.Location = new System.Drawing.Point(16, 224);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(73, 19);
            this.lblDiscount.TabIndex = 8;
            this.lblDiscount.Text = "Скидка, %";
            // 
            // numDiscount
            // 
            this.numDiscount.Location = new System.Drawing.Point(16, 242);
            this.numDiscount.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numDiscount.Name = "numDiscount";
            this.numDiscount.Size = new System.Drawing.Size(100, 25);
            this.numDiscount.TabIndex = 9;
            // 
            // lblClient
            // 
            this.lblClient.AutoSize = true;
            this.lblClient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblClient.Location = new System.Drawing.Point(16, 274);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(53, 19);
            this.lblClient.TabIndex = 10;
            this.lblClient.Text = "Клиент";
            // 
            // cmbClient
            // 
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.Location = new System.Drawing.Point(16, 292);
            this.cmbClient.Name = "cmbClient";
            this.cmbClient.Size = new System.Drawing.Size(250, 25);
            this.cmbClient.TabIndex = 11;
            // 
            // btnBook
            // 
            this.btnBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnBook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.Location = new System.Drawing.Point(16, 340);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(250, 34);
            this.btnBook.TabIndex = 12;
            this.btnBook.Text = "Забронировать";
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // btnDeal
            // 
            this.btnDeal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnDeal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeal.ForeColor = System.Drawing.Color.White;
            this.btnDeal.Location = new System.Drawing.Point(16, 382);
            this.btnDeal.Name = "btnDeal";
            this.btnDeal.Size = new System.Drawing.Size(250, 34);
            this.btnDeal.TabIndex = 13;
            this.btnDeal.Text = "Оформить сделку";
            this.btnDeal.UseVisualStyleBackColor = false;
            this.btnDeal.Click += new System.EventHandler(this.btnDeal_Click);
            // 
            // btnUnbook
            // 
            this.btnUnbook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnUnbook.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUnbook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnbook.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnUnbook.Location = new System.Drawing.Point(16, 424);
            this.btnUnbook.Name = "btnUnbook";
            this.btnUnbook.Size = new System.Drawing.Size(250, 34);
            this.btnUnbook.TabIndex = 14;
            this.btnUnbook.Text = "Снять бронь";
            this.btnUnbook.UseVisualStyleBackColor = false;
            this.btnUnbook.Click += new System.EventHandler(this.btnUnbook_Click);
            // 
            // pnlLegend
            // 
            this.pnlLegend.Controls.Add(this.lblLegendFree);
            this.pnlLegend.Controls.Add(this.lblLegendBooked);
            this.pnlLegend.Controls.Add(this.lblLegendProcess);
            this.pnlLegend.Controls.Add(this.lblLegendSold);
            this.pnlLegend.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLegend.Location = new System.Drawing.Point(0, 72);
            this.pnlLegend.Name = "pnlLegend";
            this.pnlLegend.Size = new System.Drawing.Size(1102, 32);
            this.pnlLegend.TabIndex = 2;
            // 
            // lblLegendFree
            // 
            this.lblLegendFree.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblLegendFree.ForeColor = System.Drawing.Color.White;
            this.lblLegendFree.Location = new System.Drawing.Point(16, 5);
            this.lblLegendFree.Name = "lblLegendFree";
            this.lblLegendFree.Size = new System.Drawing.Size(104, 22);
            this.lblLegendFree.TabIndex = 0;
            this.lblLegendFree.Text = "Свободно";
            this.lblLegendFree.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLegendBooked
            // 
            this.lblLegendBooked.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.lblLegendBooked.ForeColor = System.Drawing.Color.White;
            this.lblLegendBooked.Location = new System.Drawing.Point(128, 5);
            this.lblLegendBooked.Name = "lblLegendBooked";
            this.lblLegendBooked.Size = new System.Drawing.Size(104, 22);
            this.lblLegendBooked.TabIndex = 1;
            this.lblLegendBooked.Text = "Бронь";
            this.lblLegendBooked.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLegendProcess
            // 
            this.lblLegendProcess.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblLegendProcess.ForeColor = System.Drawing.Color.White;
            this.lblLegendProcess.Location = new System.Drawing.Point(240, 5);
            this.lblLegendProcess.Name = "lblLegendProcess";
            this.lblLegendProcess.Size = new System.Drawing.Size(104, 22);
            this.lblLegendProcess.TabIndex = 2;
            this.lblLegendProcess.Text = "Оформление";
            this.lblLegendProcess.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLegendSold
            // 
            this.lblLegendSold.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblLegendSold.ForeColor = System.Drawing.Color.White;
            this.lblLegendSold.Location = new System.Drawing.Point(352, 5);
            this.lblLegendSold.Name = "lblLegendSold";
            this.lblLegendSold.Size = new System.Drawing.Size(104, 22);
            this.lblLegendSold.TabIndex = 3;
            this.lblLegendSold.Text = "Продано";
            this.lblLegendSold.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFilters
            // 
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Controls.Add(this.lblAreaFrom);
            this.pnlFilters.Controls.Add(this.txtAreaFrom);
            this.pnlFilters.Controls.Add(this.lblAreaTo);
            this.pnlFilters.Controls.Add(this.txtAreaTo);
            this.pnlFilters.Controls.Add(this.lblFloor);
            this.pnlFilters.Controls.Add(this.cmbFloor);
            this.pnlFilters.Controls.Add(this.lblPriceTo);
            this.pnlFilters.Controls.Add(this.txtPriceTo);
            this.pnlFilters.Controls.Add(this.btnApply);
            this.pnlFilters.Controls.Add(this.btnReset);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Location = new System.Drawing.Point(0, 0);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(1102, 72);
            this.pnlFilters.TabIndex = 3;
            // 
            // lblAreaFrom
            // 
            this.lblAreaFrom.AutoSize = true;
            this.lblAreaFrom.Location = new System.Drawing.Point(16, 10);
            this.lblAreaFrom.Name = "lblAreaFrom";
            this.lblAreaFrom.Size = new System.Drawing.Size(108, 19);
            this.lblAreaFrom.TabIndex = 0;
            this.lblAreaFrom.Text = "Площадь от, м²";
            // 
            // txtAreaFrom
            // 
            this.txtAreaFrom.Location = new System.Drawing.Point(16, 32);
            this.txtAreaFrom.Name = "txtAreaFrom";
            this.txtAreaFrom.Size = new System.Drawing.Size(90, 25);
            this.txtAreaFrom.TabIndex = 1;
            // 
            // lblAreaTo
            // 
            this.lblAreaTo.AutoSize = true;
            this.lblAreaTo.Location = new System.Drawing.Point(120, 10);
            this.lblAreaTo.Name = "lblAreaTo";
            this.lblAreaTo.Size = new System.Drawing.Size(110, 19);
            this.lblAreaTo.TabIndex = 2;
            this.lblAreaTo.Text = "Площадь до, м²";
            // 
            // txtAreaTo
            // 
            this.txtAreaTo.Location = new System.Drawing.Point(120, 32);
            this.txtAreaTo.Name = "txtAreaTo";
            this.txtAreaTo.Size = new System.Drawing.Size(90, 25);
            this.txtAreaTo.TabIndex = 3;
            // 
            // lblFloor
            // 
            this.lblFloor.AutoSize = true;
            this.lblFloor.Location = new System.Drawing.Point(224, 10);
            this.lblFloor.Name = "lblFloor";
            this.lblFloor.Size = new System.Drawing.Size(41, 19);
            this.lblFloor.TabIndex = 4;
            this.lblFloor.Text = "Этаж";
            // 
            // cmbFloor
            // 
            this.cmbFloor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFloor.Items.AddRange(new object[] {
            "Все",
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.cmbFloor.Location = new System.Drawing.Point(224, 32);
            this.cmbFloor.Name = "cmbFloor";
            this.cmbFloor.Size = new System.Drawing.Size(90, 25);
            this.cmbFloor.TabIndex = 5;
            this.cmbFloor.SelectedIndexChanged += new System.EventHandler(this.cmbFloor_SelectedIndexChanged);
            // 
            // lblPriceTo
            // 
            this.lblPriceTo.AutoSize = true;
            this.lblPriceTo.Location = new System.Drawing.Point(328, 10);
            this.lblPriceTo.Name = "lblPriceTo";
            this.lblPriceTo.Size = new System.Drawing.Size(112, 19);
            this.lblPriceTo.TabIndex = 6;
            this.lblPriceTo.Text = "Стоимость до, ₽";
            // 
            // txtPriceTo
            // 
            this.txtPriceTo.Location = new System.Drawing.Point(328, 32);
            this.txtPriceTo.Name = "txtPriceTo";
            this.txtPriceTo.Size = new System.Drawing.Size(130, 25);
            this.txtPriceTo.TabIndex = 7;
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnApply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(476, 30);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(110, 27);
            this.btnApply.TabIndex = 8;
            this.btnApply.Text = "Применить";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnReset.Location = new System.Drawing.Point(596, 30);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 27);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "Сбросить";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // tabClients
            // 
            this.tabClients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.tabClients.Controls.Add(this.dgvClients);
            this.tabClients.Controls.Add(this.pnlClientCard);
            this.tabClients.Controls.Add(this.pnlClientTop);
            this.tabClients.Location = new System.Drawing.Point(174, 4);
            this.tabClients.Name = "tabClients";
            this.tabClients.Size = new System.Drawing.Size(1102, 678);
            this.tabClients.TabIndex = 1;
            this.tabClients.Text = "Клиенты (CRM)";
            // 
            // dgvClients
            // 
            this.dgvClients.AllowUserToAddRows = false;
            this.dgvClients.BackgroundColor = System.Drawing.Color.White;
            this.dgvClients.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClients.Location = new System.Drawing.Point(0, 52);
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.ReadOnly = true;
            this.dgvClients.RowHeadersVisible = false;
            this.dgvClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClients.Size = new System.Drawing.Size(792, 626);
            this.dgvClients.TabIndex = 0;
            this.dgvClients.SelectionChanged += new System.EventHandler(this.dgvClients_SelectionChanged);
            // 
            // pnlClientCard
            // 
            this.pnlClientCard.BackColor = System.Drawing.Color.White;
            this.pnlClientCard.Controls.Add(this.lblClientHeader);
            this.pnlClientCard.Controls.Add(this.lblClientName);
            this.pnlClientCard.Controls.Add(this.lblHistory);
            this.pnlClientCard.Controls.Add(this.lstHistory);
            this.pnlClientCard.Controls.Add(this.txtNote);
            this.pnlClientCard.Controls.Add(this.btnAddNote);
            this.pnlClientCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlClientCard.Location = new System.Drawing.Point(792, 52);
            this.pnlClientCard.Name = "pnlClientCard";
            this.pnlClientCard.Size = new System.Drawing.Size(310, 626);
            this.pnlClientCard.TabIndex = 1;
            // 
            // lblClientHeader
            // 
            this.lblClientHeader.AutoSize = true;
            this.lblClientHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblClientHeader.Location = new System.Drawing.Point(16, 16);
            this.lblClientHeader.Name = "lblClientHeader";
            this.lblClientHeader.Size = new System.Drawing.Size(152, 21);
            this.lblClientHeader.TabIndex = 0;
            this.lblClientHeader.Text = "Карточка клиента";
            // 
            // lblClientName
            // 
            this.lblClientName.Location = new System.Drawing.Point(16, 48);
            this.lblClientName.Name = "lblClientName";
            this.lblClientName.Size = new System.Drawing.Size(275, 40);
            this.lblClientName.TabIndex = 1;
            this.lblClientName.Text = "Выберите клиента";
            // 
            // lblHistory
            // 
            this.lblHistory.AutoSize = true;
            this.lblHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblHistory.Location = new System.Drawing.Point(16, 96);
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Size = new System.Drawing.Size(170, 19);
            this.lblHistory.TabIndex = 2;
            this.lblHistory.Text = "История взаимодействий";
            // 
            // lstHistory
            // 
            this.lstHistory.IntegralHeight = false;
            this.lstHistory.ItemHeight = 17;
            this.lstHistory.Location = new System.Drawing.Point(16, 116);
            this.lstHistory.Name = "lstHistory";
            this.lstHistory.Size = new System.Drawing.Size(275, 230);
            this.lstHistory.TabIndex = 3;
            // 
            // txtNote
            // 
            this.txtNote.Location = new System.Drawing.Point(16, 356);
            this.txtNote.Name = "txtNote";
            this.txtNote.Size = new System.Drawing.Size(275, 25);
            this.txtNote.TabIndex = 4;
            // 
            // btnAddNote
            // 
            this.btnAddNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAddNote.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddNote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNote.ForeColor = System.Drawing.Color.White;
            this.btnAddNote.Location = new System.Drawing.Point(16, 388);
            this.btnAddNote.Name = "btnAddNote";
            this.btnAddNote.Size = new System.Drawing.Size(275, 30);
            this.btnAddNote.TabIndex = 5;
            this.btnAddNote.Text = "Добавить запись";
            this.btnAddNote.UseVisualStyleBackColor = false;
            this.btnAddNote.Click += new System.EventHandler(this.btnAddNote_Click);
            // 
            // pnlClientTop
            // 
            this.pnlClientTop.BackColor = System.Drawing.Color.White;
            this.pnlClientTop.Controls.Add(this.txtSearch);
            this.pnlClientTop.Controls.Add(this.btnNewClient);
            this.pnlClientTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlClientTop.Location = new System.Drawing.Point(0, 0);
            this.pnlClientTop.Name = "pnlClientTop";
            this.pnlClientTop.Size = new System.Drawing.Size(1102, 52);
            this.pnlClientTop.TabIndex = 2;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(16, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(360, 25);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnNewClient
            // 
            this.btnNewClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnNewClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewClient.ForeColor = System.Drawing.Color.White;
            this.btnNewClient.Location = new System.Drawing.Point(390, 12);
            this.btnNewClient.Name = "btnNewClient";
            this.btnNewClient.Size = new System.Drawing.Size(140, 28);
            this.btnNewClient.TabIndex = 1;
            this.btnNewClient.Text = "+ Новый клиент";
            this.btnNewClient.UseVisualStyleBackColor = false;
            this.btnNewClient.Click += new System.EventHandler(this.btnNewClient_Click);
            // 
            // tabContracts
            // 
            this.tabContracts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.tabContracts.Controls.Add(this.rtbPreview);
            this.tabContracts.Controls.Add(this.pnlContractTop);
            this.tabContracts.Location = new System.Drawing.Point(174, 4);
            this.tabContracts.Name = "tabContracts";
            this.tabContracts.Size = new System.Drawing.Size(1102, 678);
            this.tabContracts.TabIndex = 2;
            this.tabContracts.Text = "Договоры";
            // 
            // rtbPreview
            // 
            this.rtbPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbPreview.Location = new System.Drawing.Point(0, 80);
            this.rtbPreview.Name = "rtbPreview";
            this.rtbPreview.ReadOnly = true;
            this.rtbPreview.Size = new System.Drawing.Size(1102, 598);
            this.rtbPreview.TabIndex = 0;
            this.rtbPreview.Text = "Предпросмотр договора появится здесь после формирования по шаблону.";
            // 
            // pnlContractTop
            // 
            this.pnlContractTop.BackColor = System.Drawing.Color.White;
            this.pnlContractTop.Controls.Add(this.lblTemplate);
            this.pnlContractTop.Controls.Add(this.cmbTemplate);
            this.pnlContractTop.Controls.Add(this.lblDeal);
            this.pnlContractTop.Controls.Add(this.cmbDeal);
            this.pnlContractTop.Controls.Add(this.btnGenerate);
            this.pnlContractTop.Controls.Add(this.btnPdf);
            this.pnlContractTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlContractTop.Location = new System.Drawing.Point(0, 0);
            this.pnlContractTop.Name = "pnlContractTop";
            this.pnlContractTop.Size = new System.Drawing.Size(1102, 80);
            this.pnlContractTop.TabIndex = 1;
            // 
            // lblTemplate
            // 
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTemplate.Location = new System.Drawing.Point(16, 10);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Size = new System.Drawing.Size(60, 19);
            this.lblTemplate.TabIndex = 0;
            this.lblTemplate.Text = "Шаблон";
            // 
            // cmbTemplate
            // 
            this.cmbTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemplate.Items.AddRange(new object[] {
            "Договор бронирования",
            "ДДУ",
            "Договор купли-продажи"});
            this.cmbTemplate.Location = new System.Drawing.Point(16, 32);
            this.cmbTemplate.Name = "cmbTemplate";
            this.cmbTemplate.Size = new System.Drawing.Size(230, 25);
            this.cmbTemplate.TabIndex = 1;
            // 
            // lblDeal
            // 
            this.lblDeal.AutoSize = true;
            this.lblDeal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDeal.Location = new System.Drawing.Point(260, 10);
            this.lblDeal.Name = "lblDeal";
            this.lblDeal.Size = new System.Drawing.Size(124, 19);
            this.lblDeal.TabIndex = 2;
            this.lblDeal.Text = "Квартира / клиент";
            // 
            // cmbDeal
            // 
            this.cmbDeal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeal.Location = new System.Drawing.Point(260, 32);
            this.cmbDeal.Name = "cmbDeal";
            this.cmbDeal.Size = new System.Drawing.Size(230, 25);
            this.cmbDeal.TabIndex = 3;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(504, 30);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(130, 27);
            this.btnGenerate.TabIndex = 4;
            this.btnGenerate.Text = "Сформировать";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnPdf.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnPdf.Location = new System.Drawing.Point(644, 30);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(130, 27);
            this.btnPdf.TabIndex = 5;
            this.btnPdf.Text = "Экспорт в PDF";
            this.btnPdf.UseVisualStyleBackColor = false;
            // 
            // tabAnalytics
            // 
            this.tabAnalytics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.tabAnalytics.Controls.Add(this.pnlFunnel);
            this.tabAnalytics.Controls.Add(this.pnlAnTop);
            this.tabAnalytics.Location = new System.Drawing.Point(174, 4);
            this.tabAnalytics.Name = "tabAnalytics";
            this.tabAnalytics.Size = new System.Drawing.Size(1102, 678);
            this.tabAnalytics.TabIndex = 3;
            this.tabAnalytics.Text = "Аналитика";
            // 
            // pnlFunnel
            // 
            this.pnlFunnel.BackColor = System.Drawing.Color.White;
            this.pnlFunnel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFunnel.Location = new System.Drawing.Point(0, 64);
            this.pnlFunnel.Name = "pnlFunnel";
            this.pnlFunnel.Size = new System.Drawing.Size(1102, 614);
            this.pnlFunnel.TabIndex = 0;
            this.pnlFunnel.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlFunnel_Paint);
            // 
            // pnlAnTop
            // 
            this.pnlAnTop.BackColor = System.Drawing.Color.White;
            this.pnlAnTop.Controls.Add(this.cmbReport);
            this.pnlAnTop.Controls.Add(this.dtFrom);
            this.pnlAnTop.Controls.Add(this.dtTo);
            this.pnlAnTop.Controls.Add(this.btnBuild);
            this.pnlAnTop.Controls.Add(this.btnExport);
            this.pnlAnTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAnTop.Location = new System.Drawing.Point(0, 0);
            this.pnlAnTop.Name = "pnlAnTop";
            this.pnlAnTop.Size = new System.Drawing.Size(1102, 64);
            this.pnlAnTop.TabIndex = 1;
            // 
            // cmbReport
            // 
            this.cmbReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReport.Items.AddRange(new object[] {
            "Воронка продаж",
            "Эффективность менеджеров",
            "Динамика бронирований"});
            this.cmbReport.Location = new System.Drawing.Point(16, 18);
            this.cmbReport.Name = "cmbReport";
            this.cmbReport.Size = new System.Drawing.Size(200, 25);
            this.cmbReport.TabIndex = 0;
            // 
            // dtFrom
            // 
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.Location = new System.Drawing.Point(226, 18);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(110, 25);
            this.dtFrom.TabIndex = 1;
            // 
            // dtTo
            // 
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.Location = new System.Drawing.Point(346, 18);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(110, 25);
            this.dtTo.TabIndex = 2;
            // 
            // btnBuild
            // 
            this.btnBuild.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnBuild.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuild.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuild.ForeColor = System.Drawing.Color.White;
            this.btnBuild.Location = new System.Drawing.Point(466, 16);
            this.btnBuild.Name = "btnBuild";
            this.btnBuild.Size = new System.Drawing.Size(110, 27);
            this.btnBuild.TabIndex = 3;
            this.btnBuild.Text = "Построить";
            this.btnBuild.UseVisualStyleBackColor = false;
            this.btnBuild.Click += new System.EventHandler(this.btnBuild_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnExport.Location = new System.Drawing.Point(586, 16);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(130, 27);
            this.btnExport.TabIndex = 4;
            this.btnExport.Text = "Экспорт отчёта";
            this.btnExport.UseVisualStyleBackColor = false;
            // 
            // tabAdmin
            // 
            this.tabAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.tabAdmin.Controls.Add(this.dgvUsers);
            this.tabAdmin.Controls.Add(this.pnlAdminBottom);
            this.tabAdmin.Location = new System.Drawing.Point(174, 4);
            this.tabAdmin.Name = "tabAdmin";
            this.tabAdmin.Size = new System.Drawing.Size(1102, 678);
            this.tabAdmin.TabIndex = 4;
            this.tabAdmin.Text = "Администрирование";
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.Location = new System.Drawing.Point(0, 0);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.Size = new System.Drawing.Size(1102, 622);
            this.dgvUsers.TabIndex = 0;
            // 
            // pnlAdminBottom
            // 
            this.pnlAdminBottom.BackColor = System.Drawing.Color.White;
            this.pnlAdminBottom.Controls.Add(this.btnAddUser);
            this.pnlAdminBottom.Controls.Add(this.btnChangeRole);
            this.pnlAdminBottom.Controls.Add(this.btnBlock);
            this.pnlAdminBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAdminBottom.Location = new System.Drawing.Point(0, 622);
            this.pnlAdminBottom.Name = "pnlAdminBottom";
            this.pnlAdminBottom.Size = new System.Drawing.Size(1102, 56);
            this.pnlAdminBottom.TabIndex = 1;
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(16, 12);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(120, 30);
            this.btnAddUser.TabIndex = 0;
            this.btnAddUser.Text = "Добавить";
            this.btnAddUser.UseVisualStyleBackColor = false;
            // 
            // btnChangeRole
            // 
            this.btnChangeRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnChangeRole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangeRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangeRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnChangeRole.Location = new System.Drawing.Point(146, 12);
            this.btnChangeRole.Name = "btnChangeRole";
            this.btnChangeRole.Size = new System.Drawing.Size(140, 30);
            this.btnChangeRole.TabIndex = 1;
            this.btnChangeRole.Text = "Изменить роль";
            this.btnChangeRole.UseVisualStyleBackColor = false;
            // 
            // btnBlock
            // 
            this.btnBlock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnBlock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBlock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBlock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnBlock.Location = new System.Drawing.Point(296, 12);
            this.btnBlock.Name = "btnBlock";
            this.btnBlock.Size = new System.Drawing.Size(130, 30);
            this.btnBlock.TabIndex = 2;
            this.btnBlock.Text = "Заблокировать";
            this.btnBlock.UseVisualStyleBackColor = false;
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDb,
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 738);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1280, 22);
            this.statusStrip.TabIndex = 1;
            // 
            // lblDb
            // 
            this.lblDb.Name = "lblDb";
            this.lblDb.Size = new System.Drawing.Size(151, 17);
            this.lblDb.Text = "Подключено к БД (SQLite)";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(45, 17);
            this.lblStatus.Text = "Готово";
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblRole);
            this.pnlTop.Controls.Add(this.cmbRole);
            this.pnlTop.Controls.Add(this.lblUser);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1280, 52);
            this.pnlTop.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(22, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(258, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "АИС «Продажи» · ЖК «Tap»";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.ForeColor = System.Drawing.Color.Silver;
            this.lblRole.Location = new System.Drawing.Point(979, 20);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(37, 15);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Роль:";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] {
            "Менеджер",
            "Руководитель",
            "Юрист",
            "Администратор"});
            this.cmbRole.Location = new System.Drawing.Point(1024, 16);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(130, 23);
            this.cmbRole.TabIndex = 2;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Location = new System.Drawing.Point(1174, 20);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(78, 15);
            this.lblUser.TabIndex = 3;
            this.lblUser.Text = "Иванов И. И.";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "АИС «Продажи» — ЖК «Tap»";
            this.tabMain.ResumeLayout(false);
            this.tabChess.ResumeLayout(false);
            this.pnlAptCard.ResumeLayout(false);
            this.pnlAptCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscount)).EndInit();
            this.pnlLegend.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.tabClients.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.pnlClientCard.ResumeLayout(false);
            this.pnlClientCard.PerformLayout();
            this.pnlClientTop.ResumeLayout(false);
            this.pnlClientTop.PerformLayout();
            this.tabContracts.ResumeLayout(false);
            this.pnlContractTop.ResumeLayout(false);
            this.pnlContractTop.PerformLayout();
            this.tabAnalytics.ResumeLayout(false);
            this.pnlAnTop.ResumeLayout(false);
            this.tabAdmin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.pnlAdminBottom.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.TabPage tabChess;
        private System.Windows.Forms.TabPage tabClients;
        private System.Windows.Forms.TabPage tabContracts;
        private System.Windows.Forms.TabPage tabAnalytics;
        private System.Windows.Forms.TabPage tabAdmin;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Panel pnlChess;
        private System.Windows.Forms.Panel pnlAptCard;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblAreaFrom;
        private System.Windows.Forms.TextBox txtAreaFrom;
        private System.Windows.Forms.Label lblAreaTo;
        private System.Windows.Forms.TextBox txtAreaTo;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.ComboBox cmbFloor;
        private System.Windows.Forms.Label lblPriceTo;
        private System.Windows.Forms.TextBox txtPriceTo;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblLegendFree;
        private System.Windows.Forms.Label lblLegendBooked;
        private System.Windows.Forms.Label lblLegendProcess;
        private System.Windows.Forms.Label lblLegendSold;
        private System.Windows.Forms.Label lblAptTitle;
        private System.Windows.Forms.Label lblAptStatus;
        private System.Windows.Forms.Label lblAptAreaCaption;
        private System.Windows.Forms.Label lblAptArea;
        private System.Windows.Forms.Label lblAptPriceCaption;
        private System.Windows.Forms.Label lblAptPrice;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.ComboBox cmbPayment;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.NumericUpDown numDiscount;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnDeal;
        private System.Windows.Forms.Button btnUnbook;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.Panel pnlClientCard;
        private System.Windows.Forms.Panel pnlClientTop;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnNewClient;
        private System.Windows.Forms.Label lblClientHeader;
        private System.Windows.Forms.Label lblClientName;
        private System.Windows.Forms.Label lblHistory;
        private System.Windows.Forms.ListBox lstHistory;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnAddNote;
        private System.Windows.Forms.RichTextBox rtbPreview;
        private System.Windows.Forms.Panel pnlContractTop;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.ComboBox cmbTemplate;
        private System.Windows.Forms.Label lblDeal;
        private System.Windows.Forms.ComboBox cmbDeal;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Panel pnlFunnel;
        private System.Windows.Forms.Panel pnlAnTop;
        private System.Windows.Forms.ComboBox cmbReport;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Button btnBuild;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel pnlAdminBottom;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnChangeRole;
        private System.Windows.Forms.Button btnBlock;
        private System.Windows.Forms.ToolStripStatusLabel lblDb;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    }
}
