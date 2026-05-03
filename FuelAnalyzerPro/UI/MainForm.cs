using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using FuelAnalyzer.BL;
using FuelAnalyzer.DL;

namespace FuelAnalyzer.UI
{
    // ============================================================
    //   MainForm.cs  —  Animated Dashboard UI
    //   FuelAnalyzer Pro | C# WinForms | Shahroz | UET Lahore
    // ============================================================
    public partial class MainForm : Form
    {
        // ── Color Palette ───────────────────────────────────────
        private Color clrBg     = Color.FromArgb(10,  14,  30);
        private Color clrPanel  = Color.FromArgb(18,  24,  48);
        private Color clrCard   = Color.FromArgb(25,  35,  70);
        private Color clrAccent = Color.FromArgb(0,   200, 255);
        private Color clrGreen  = Color.FromArgb(0,   230, 130);
        private Color clrOrange = Color.FromArgb(255, 160,  30);
        private Color clrText   = Color.White;
        private Color clrMuted  = Color.FromArgb(160, 180, 220);

        // ── State ────────────────────────────────────────────────
        private int    selectedVehicleID = -1;
        private int    sidebarWidth      = 220;
        private string activeTab         = "Dashboard";

        // ── Sidebar items ────────────────────────────────────────
        private string[] menuItems = { "Dashboard", "Vehicles", "Fuel Records", "Trips", "Analytics" };
        private int hoveredMenu = -1;
        private int activeMenu  = 0;

        // ── Panels ───────────────────────────────────────────────
        Panel pnlSidebar, pnlContent, pnlTopBar;
        Panel pnlDashboard, pnlVehicles, pnlFuelRecords, pnlTrips, pnlAnalytics;

        // ── Dashboard Cards ──────────────────────────────────────
        Label lblTotalFuel, lblTotalSpent, lblTotalVehicles, lblAvgKMPL;

        // ── Vehicle Panel ────────────────────────────────────────
        DataGridView dgvVehicles;
        TextBox txtVName, txtVOwner, txtVTank;
        ComboBox cboFuelType;
        Button btnAddVehicle, btnUpdateVehicle, btnDeleteVehicle;

        // ── Fuel Record Panel ────────────────────────────────────
        DataGridView dgvFuelRecords;
        DateTimePicker dtpRecordDate;
        TextBox txtFuelAdded, txtCostPerLiter, txtOdometer, txtNotes;
        Button btnAddRecord, btnDeleteRecord;

        // ── Trip Panel ───────────────────────────────────────────
        DataGridView dgvTrips;
        DateTimePicker dtpTripDate;
        TextBox txtStartKM, txtEndKM, txtFuelUsed, txtPurpose;
        Button btnAddTrip, btnDeleteTrip;

        // ── Analytics ────────────────────────────────────────────
        Chart chartMonthly;
        Label lblAnalyticsInfo;

        // ── Vehicle selector ComboBox (top bar) ──────────────────
        ComboBox cboVehicleSelect;

        // ── Animation Timer ──────────────────────────────────────
        Timer animTimer;
        float animProgress = 0f;
        Panel currentPanel, nextPanel;

        // ============================================================
        public MainForm()
        {
            this.Text            = "⛽ FuelAnalyzer Pro";
            this.Size            = new Size(1200, 750);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = clrBg;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;

            animTimer          = new Timer { Interval = 12 };
            animTimer.Tick    += AnimTimer_Tick;

            BuildLayout();
            WireEvents();
            LoadVehicleCombo();
            ShowPanel("Dashboard");
        }

        // ============================================================
        //   BUILD LAYOUT
        // ============================================================
        private void BuildLayout()
        {
            // ── Sidebar ─────────────────────────────────────────
            pnlSidebar = new Panel {
                Dock      = DockStyle.Left,
                Width     = sidebarWidth,
                BackColor = clrPanel
            };
            pnlSidebar.Paint += PnlSidebar_Paint;
            pnlSidebar.MouseMove  += PnlSidebar_MouseMove;
            pnlSidebar.MouseLeave += PnlSidebar_MouseLeave;
            pnlSidebar.MouseClick += PnlSidebar_MouseClick;
            this.Controls.Add(pnlSidebar);

            // ── Top bar ─────────────────────────────────────────
            pnlTopBar = new Panel {
                Dock      = DockStyle.Top,
                Height    = 60,
                BackColor = clrPanel
            };
            pnlTopBar.Paint += (s, e) => {
                e.Graphics.FillRectangle(new SolidBrush(clrPanel), pnlTopBar.ClientRectangle);
                e.Graphics.FillRectangle(new SolidBrush(clrAccent),
                    0, pnlTopBar.Height - 2, pnlTopBar.Width, 2);
            };

            var lblTitle = new Label {
                Text      = "⛽  FUEL ANALYZER PRO",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = clrAccent,
                BackColor = Color.Transparent,
                AutoSize  = true,
                Left      = 15, Top = 17
            };

            cboVehicleSelect = new ComboBox {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width  = 220, Height = 32,
                Left   = pnlTopBar.Width - 250,
                Top    = 14,
                BackColor = clrCard,
                ForeColor = clrText,
                FlatStyle = FlatStyle.Flat,
                Anchor    = AnchorStyles.Top | AnchorStyles.Right
            };
            cboVehicleSelect.SelectedIndexChanged += CboVehicleSelect_Changed;

            pnlTopBar.Controls.AddRange(new Control[] { lblTitle, cboVehicleSelect });
            this.Controls.Add(pnlTopBar);

            // ── Content area ─────────────────────────────────────
            pnlContent = new Panel {
                Dock      = DockStyle.Fill,
                BackColor = clrBg,
                Padding   = new Padding(20)
            };
            this.Controls.Add(pnlContent);

            BuildDashboardPanel();
            BuildVehiclesPanel();
            BuildFuelRecordsPanel();
            BuildTripsPanel();
            BuildAnalyticsPanel();
        }

        // ============================================================
        //  SIDEBAR PAINT
        // ============================================================
        private void PnlSidebar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillRectangle(new SolidBrush(clrPanel), pnlSidebar.ClientRectangle);

            // Logo area
            g.FillRectangle(new SolidBrush(Color.FromArgb(20, 30, 65)), 0, 0, sidebarWidth, 80);
            g.DrawString("⛽", new Font("Segoe UI Emoji", 22f), new SolidBrush(clrAccent), 18, 20);
            g.DrawString("FuelAnalyzer", new Font("Segoe UI", 11f, FontStyle.Bold),
                new SolidBrush(clrText), 56, 22);
            g.DrawString("Pro", new Font("Segoe UI", 8f),
                new SolidBrush(clrAccent), 58, 42);

            // Divider
            g.DrawLine(new Pen(Color.FromArgb(40, 60, 110), 1), 15, 78, sidebarWidth - 15, 78);

            // Menu items
            string[] icons = { "📊", "🚗", "⛽", "🗺️", "📈" };
            for (int i = 0; i < menuItems.Length; i++)
            {
                int y = 95 + i * 52;
                bool isActive  = i == activeMenu;
                bool isHovered = i == hoveredMenu;

                if (isActive)
                {
                    // Accent bar
                    g.FillRectangle(new SolidBrush(Color.FromArgb(0, 200, 255, 30)),
                        0, y, sidebarWidth, 44);
                    g.FillRectangle(new SolidBrush(clrAccent), 0, y, 4, 44);
                }
                else if (isHovered)
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(20, 200, 255, 15)),
                        4, y, sidebarWidth - 4, 44);
                }

                Color textColor = isActive ? clrAccent : (isHovered ? clrText : clrMuted);
                g.DrawString(icons[i], new Font("Segoe UI Emoji", 13f),
                    new SolidBrush(textColor), 16, y + 12);
                g.DrawString(menuItems[i],
                    isActive
                        ? new Font("Segoe UI", 10f, FontStyle.Bold)
                        : new Font("Segoe UI", 10f),
                    new SolidBrush(textColor), 48, y + 14);
            }

            // Version at bottom
            g.DrawString("v1.0  |  UET Lahore",
                new Font("Segoe UI", 7.5f), new SolidBrush(Color.FromArgb(80, 100, 150)),
                12, pnlSidebar.Height - 25);
        }

        private void PnlSidebar_MouseMove(object sender, MouseEventArgs e)
        {
            int idx = GetMenuIndex(e.Y);
            if (idx != hoveredMenu) { hoveredMenu = idx; pnlSidebar.Invalidate(); }
        }
        private void PnlSidebar_MouseLeave(object sender, EventArgs e)
        { hoveredMenu = -1; pnlSidebar.Invalidate(); }

        private void PnlSidebar_MouseClick(object sender, MouseEventArgs e)
        {
            int idx = GetMenuIndex(e.Y);
            if (idx >= 0) { activeMenu = idx; ShowPanel(menuItems[idx]); pnlSidebar.Invalidate(); }
        }

        private int GetMenuIndex(int y)
        {
            for (int i = 0; i < menuItems.Length; i++)
            {
                int itemY = 95 + i * 52;
                if (y >= itemY && y < itemY + 44) return i;
            }
            return -1;
        }

        // ============================================================
        //  DASHBOARD PANEL
        // ============================================================
        private void BuildDashboardPanel()
        {
            pnlDashboard = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            var lblHeader = new Label {
                Text = "Dashboard Overview",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = clrText, AutoSize = true, Left = 0, Top = 10
            };

            // ── 4 stat cards ─────────────────────────────────────
            var cards = new[]
            {
                new { Title = "Total Fuel (L)",    Color = clrAccent,  Icon = "⛽" },
                new { Title = "Total Spent (PKR)", Color = clrOrange,  Icon = "💰" },
                new { Title = "Vehicles",          Color = clrGreen,   Icon = "🚗" },
                new { Title = "Avg Km/L",          Color = Color.FromArgb(180,80,255), Icon = "📈" }
            };

            Label[] cardLabels = new Label[4];
            int cardW = 210, cardH = 110, gap = 16;

            for (int i = 0; i < cards.Length; i++)
            {
                int x = i * (cardW + gap);
                var card = CreateCard(x, 50, cardW, cardH, cards[i].Color);
                var iconLbl = new Label {
                    Text = cards[i].Icon, Font = new Font("Segoe UI Emoji", 20f),
                    ForeColor = cards[i].Color, BackColor = Color.Transparent,
                    AutoSize = true, Left = 12, Top = 10
                };
                var titleLbl = new Label {
                    Text = cards[i].Title,
                    Font = new Font("Segoe UI", 8f), ForeColor = clrMuted,
                    BackColor = Color.Transparent, AutoSize = true, Left = 12, Top = 60
                };
                cardLabels[i] = new Label {
                    Text = "—", Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                    ForeColor = cards[i].Color, BackColor = Color.Transparent,
                    AutoSize = true, Left = 12, Top = 75
                };
                card.Controls.AddRange(new Control[] { iconLbl, titleLbl, cardLabels[i] });
                pnlDashboard.Controls.Add(card);
            }

            lblTotalFuel     = cardLabels[0];
            lblTotalSpent    = cardLabels[1];
            lblTotalVehicles = cardLabels[2];
            lblAvgKMPL       = cardLabels[3];

            // ── Recent records grid ───────────────────────────────
            var lblRecent = new Label {
                Text = "Recent Fuel Records", Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = clrText, AutoSize = true, Left = 0, Top = 175
            };

            var dgvRecent = CreateGrid(0, 200, 870, 220);
            dgvRecent.Name = "dgvRecent";

            pnlDashboard.Controls.AddRange(new Control[] { lblHeader, lblRecent, dgvRecent });
            pnlContent.Controls.Add(pnlDashboard);
        }

        // ============================================================
        //  VEHICLES PANEL
        // ============================================================
        private void BuildVehiclesPanel()
        {
            pnlVehicles = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Visible = false };

            var lblH = MakeHeader("Manage Vehicles");
            pnlVehicles.Controls.Add(lblH);

            // Form fields
            int fy = 50;
            pnlVehicles.Controls.Add(MakeLabel("Vehicle Name", 0, fy));
            txtVName = MakeTextBox(120, fy, 200); pnlVehicles.Controls.Add(txtVName);

            pnlVehicles.Controls.Add(MakeLabel("Owner Name", 340, fy));
            txtVOwner = MakeTextBox(460, fy, 200); pnlVehicles.Controls.Add(txtVOwner);

            pnlVehicles.Controls.Add(MakeLabel("Fuel Type", 0, fy + 45));
            cboFuelType = new ComboBox {
                Left = 120, Top = fy + 45, Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = clrCard, ForeColor = clrText, FlatStyle = FlatStyle.Flat
            };
            cboFuelType.Items.AddRange(new string[] { "Petrol", "Diesel", "CNG", "Electric" });
            cboFuelType.SelectedIndex = 0;
            pnlVehicles.Controls.Add(cboFuelType);

            pnlVehicles.Controls.Add(MakeLabel("Tank (L)", 300, fy + 45));
            txtVTank = MakeTextBox(390, fy + 45, 120); pnlVehicles.Controls.Add(txtVTank);

            btnAddVehicle    = MakeButton("➕ Add Vehicle",    0,   fy + 95, clrAccent);
            btnUpdateVehicle = MakeButton("✏️ Update",        160, fy + 95, clrOrange);
            btnDeleteVehicle = MakeButton("🗑️ Delete",        290, fy + 95, Color.FromArgb(220, 60, 60));
            pnlVehicles.Controls.AddRange(new Control[]{ btnAddVehicle, btnUpdateVehicle, btnDeleteVehicle });

            dgvVehicles = CreateGrid(0, fy + 145, 870, 320);
            pnlVehicles.Controls.Add(dgvVehicles);

            pnlContent.Controls.Add(pnlVehicles);
        }

        // ============================================================
        //  FUEL RECORDS PANEL
        // ============================================================
        private void BuildFuelRecordsPanel()
        {
            pnlFuelRecords = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Visible = false };
            pnlFuelRecords.Controls.Add(MakeHeader("Fuel Records"));

            int fy = 50;
            pnlFuelRecords.Controls.Add(MakeLabel("Date", 0, fy));
            dtpRecordDate = new DateTimePicker { Left=80, Top=fy, Width=150, Format=DateTimePickerFormat.Short,
                CalendarMonthBackground=clrCard, CalendarForeColor=clrText, CalendarTitleBackColor=clrPanel };
            pnlFuelRecords.Controls.Add(dtpRecordDate);

            pnlFuelRecords.Controls.Add(MakeLabel("Fuel (L)", 250, fy));
            txtFuelAdded = MakeTextBox(330, fy, 100); pnlFuelRecords.Controls.Add(txtFuelAdded);

            pnlFuelRecords.Controls.Add(MakeLabel("PKR/L", 450, fy));
            txtCostPerLiter = MakeTextBox(510, fy, 100); pnlFuelRecords.Controls.Add(txtCostPerLiter);

            pnlFuelRecords.Controls.Add(MakeLabel("Odometer", 0, fy+45));
            txtOdometer = MakeTextBox(90, fy+45, 130); pnlFuelRecords.Controls.Add(txtOdometer);

            pnlFuelRecords.Controls.Add(MakeLabel("Notes", 240, fy+45));
            txtNotes = MakeTextBox(300, fy+45, 280); pnlFuelRecords.Controls.Add(txtNotes);

            btnAddRecord    = MakeButton("➕ Add Record",  0,   fy+95, clrAccent);
            btnDeleteRecord = MakeButton("🗑️ Delete",     160, fy+95, Color.FromArgb(220,60,60));
            pnlFuelRecords.Controls.AddRange(new Control[]{ btnAddRecord, btnDeleteRecord });

            dgvFuelRecords = CreateGrid(0, fy+145, 870, 320);
            pnlFuelRecords.Controls.Add(dgvFuelRecords);

            pnlContent.Controls.Add(pnlFuelRecords);
        }

        // ============================================================
        //  TRIPS PANEL
        // ============================================================
        private void BuildTripsPanel()
        {
            pnlTrips = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Visible = false };
            pnlTrips.Controls.Add(MakeHeader("Trip Log"));

            int fy = 50;
            pnlTrips.Controls.Add(MakeLabel("Date", 0, fy));
            dtpTripDate = new DateTimePicker { Left=70, Top=fy, Width=140, Format=DateTimePickerFormat.Short };
            pnlTrips.Controls.Add(dtpTripDate);

            pnlTrips.Controls.Add(MakeLabel("Start KM", 230, fy));
            txtStartKM = MakeTextBox(310, fy, 110); pnlTrips.Controls.Add(txtStartKM);

            pnlTrips.Controls.Add(MakeLabel("End KM", 440, fy));
            txtEndKM = MakeTextBox(510, fy, 110); pnlTrips.Controls.Add(txtEndKM);

            pnlTrips.Controls.Add(MakeLabel("Fuel Used", 0, fy+45));
            txtFuelUsed = MakeTextBox(90, fy+45, 110); pnlTrips.Controls.Add(txtFuelUsed);

            pnlTrips.Controls.Add(MakeLabel("Purpose", 220, fy+45));
            txtPurpose = MakeTextBox(300, fy+45, 280); pnlTrips.Controls.Add(txtPurpose);

            btnAddTrip    = MakeButton("➕ Add Trip",  0,   fy+95, clrAccent);
            btnDeleteTrip = MakeButton("🗑️ Delete",   150, fy+95, Color.FromArgb(220,60,60));
            pnlTrips.Controls.AddRange(new Control[]{ btnAddTrip, btnDeleteTrip });

            dgvTrips = CreateGrid(0, fy+145, 870, 320);
            pnlTrips.Controls.Add(dgvTrips);

            pnlContent.Controls.Add(pnlTrips);
        }

        // ============================================================
        //  ANALYTICS PANEL
        // ============================================================
        private void BuildAnalyticsPanel()
        {
            pnlAnalytics = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Visible = false };
            pnlAnalytics.Controls.Add(MakeHeader("Analytics & Insights"));

            lblAnalyticsInfo = new Label {
                Text = "Select a vehicle to view analytics.",
                Font = new Font("Segoe UI", 10f), ForeColor = clrMuted,
                AutoSize = true, Left = 0, Top = 55
            };
            pnlAnalytics.Controls.Add(lblAnalyticsInfo);

            chartMonthly = new Chart {
                Left = 0, Top = 80, Width = 870, Height = 380,
                BackColor = clrCard
            };
            chartMonthly.ChartAreas.Add(new ChartArea("main") {
                BackColor       = Color.Transparent,
                AxisX           = { LabelStyle = { ForeColor = clrText }, LineColor = clrMuted,
                                    MajorGrid   = { LineColor = Color.FromArgb(30,80,120) } },
                AxisY           = { LabelStyle = { ForeColor = clrText }, LineColor = clrMuted,
                                    MajorGrid   = { LineColor = Color.FromArgb(30,80,120) } }
            });
            chartMonthly.Legends.Add(new Legend {
                BackColor = Color.Transparent, ForeColor = clrText
            });

            pnlAnalytics.Controls.Add(chartMonthly);
            pnlContent.Controls.Add(pnlAnalytics);
        }

        // ============================================================
        //  HELPERS — UI factory methods
        // ============================================================
        private Panel CreateCard(int x, int y, int w, int h, Color accent)
        {
            var p = new Panel { Left=x, Top=y, Width=w, Height=h, BackColor=clrCard };
            p.Paint += (s, e) => {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(60, accent), 1),
                    0, 0, p.Width-1, p.Height-1);
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(40, accent)),
                    0, p.Height-4, p.Width, 4);
            };
            return p;
        }

        private Label MakeHeader(string text) => new Label {
            Text=text, Font=new Font("Segoe UI",16f,FontStyle.Bold),
            ForeColor=clrText, AutoSize=true, Left=0, Top=10
        };
        private Label MakeLabel(string text, int x, int y) => new Label {
            Text=text, Font=new Font("Segoe UI",9f), ForeColor=clrMuted,
            AutoSize=true, Left=x, Top=y+5
        };
        private TextBox MakeTextBox(int x, int y, int w) => new TextBox {
            Left=x, Top=y, Width=w, BackColor=clrCard, ForeColor=clrText,
            BorderStyle=BorderStyle.FixedSingle, Font=new Font("Segoe UI",9.5f)
        };
        private Button MakeButton(string text, int x, int y, Color accent)
        {
            var btn = new Button {
                Text=text, Left=x, Top=y, Width=140, Height=34,
                FlatStyle=FlatStyle.Flat, ForeColor=clrText,
                BackColor=Color.FromArgb(40,accent), Font=new Font("Segoe UI",9f,FontStyle.Bold),
                Cursor=Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = accent;
            btn.FlatAppearance.BorderSize  = 1;
            btn.MouseEnter += (s,e) => btn.BackColor = Color.FromArgb(100, accent);
            btn.MouseLeave += (s,e) => btn.BackColor = Color.FromArgb(40,  accent);
            return btn;
        }

        private DataGridView CreateGrid(int x, int y, int w, int h)
        {
            var dgv = new DataGridView {
                Left=x, Top=y, Width=w, Height=h,
                BackgroundColor  = clrCard,
                BorderStyle      = BorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                GridColor        = Color.FromArgb(30,60,100),
                DefaultCellStyle = new DataGridViewCellStyle {
                    BackColor = clrCard, ForeColor = clrText,
                    SelectionBackColor = Color.FromArgb(0,150,200),
                    SelectionForeColor = Color.White
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
                    BackColor = Color.FromArgb(20,30,65), ForeColor = clrAccent,
                    Font = new Font("Segoe UI",9f,FontStyle.Bold),
                    SelectionBackColor = Color.FromArgb(20,30,65)
                },
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true, AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false
            };
            return dgv;
        }

        // ============================================================
        //  WIRE EVENTS
        // ============================================================
        private void WireEvents()
        {
            btnAddVehicle.Click    += (s,e) => {
                var (ok, msg) = VehicleBL.AddVehicle(txtVName.Text,txtVOwner.Text,
                    cboFuelType.SelectedItem?.ToString(),""+txtVTank.Text);
                ShowMsg(msg, ok); if(ok){ LoadVehicleGrid(); LoadVehicleCombo(); ClearVehicleForm(); }
            };
            btnUpdateVehicle.Click += (s,e) => {
                if(dgvVehicles.SelectedRows.Count==0){ShowMsg("Select a vehicle.",false);return;}
                int id = Convert.ToInt32(dgvVehicles.SelectedRows[0].Cells["VehicleID"].Value);
                var (ok,msg) = VehicleBL.UpdateVehicle(id,txtVName.Text,txtVOwner.Text,
                    cboFuelType.SelectedItem?.ToString(),""+txtVTank.Text);
                ShowMsg(msg,ok); if(ok){ LoadVehicleGrid(); LoadVehicleCombo(); }
            };
            btnDeleteVehicle.Click += (s,e) => {
                if(dgvVehicles.SelectedRows.Count==0){ShowMsg("Select a vehicle.",false);return;}
                int id = Convert.ToInt32(dgvVehicles.SelectedRows[0].Cells["VehicleID"].Value);
                if(MessageBox.Show("Delete this vehicle?","Confirm",MessageBoxButtons.YesNo)==DialogResult.Yes){
                    VehicleBL.DeleteVehicle(id); LoadVehicleGrid(); LoadVehicleCombo(); }
            };
            dgvVehicles.SelectionChanged += (s,e) => FillVehicleForm();

            btnAddRecord.Click    += (s,e) => {
                if(selectedVehicleID<0){ShowMsg("Select a vehicle first.",false);return;}
                var (ok,msg) = FuelRecordBL.AddRecord(selectedVehicleID, dtpRecordDate.Value,
                    txtFuelAdded.Text, txtCostPerLiter.Text, txtOdometer.Text, txtNotes.Text);
                ShowMsg(msg,ok); if(ok){ LoadFuelRecords(); UpdateDashboard(); ClearFuelForm(); }
            };
            btnDeleteRecord.Click += (s,e) => {
                if(dgvFuelRecords.SelectedRows.Count==0) return;
                int id = Convert.ToInt32(dgvFuelRecords.SelectedRows[0].Cells["RecordID"].Value);
                FuelRecordBL.DeleteRecord(id); LoadFuelRecords(); UpdateDashboard();
            };

            btnAddTrip.Click    += (s,e) => {
                if(selectedVehicleID<0){ShowMsg("Select a vehicle first.",false);return;}
                var (ok,msg) = TripBL.AddTrip(selectedVehicleID, dtpTripDate.Value,
                    txtStartKM.Text, txtEndKM.Text, txtFuelUsed.Text, txtPurpose.Text);
                ShowMsg(msg,ok); if(ok){ LoadTrips(); ClearTripForm(); }
            };
            btnDeleteTrip.Click += (s,e) => {
                if(dgvTrips.SelectedRows.Count==0) return;
                int id = Convert.ToInt32(dgvTrips.SelectedRows[0].Cells["TripID"].Value);
                TripBL.DeleteTrip(id); LoadTrips();
            };
        }

        // ============================================================
        //  LOAD DATA
        // ============================================================
        private void LoadVehicleCombo()
        {
            cboVehicleSelect.Items.Clear();
            cboVehicleSelect.Items.Add("— All Vehicles —");
            DataTable dt = VehicleBL.GetAllVehicles();
            foreach(DataRow row in dt.Rows)
                cboVehicleSelect.Items.Add(new VehicleItem(
                    Convert.ToInt32(row["VehicleID"]), row["VehicleName"].ToString()));
            if(cboVehicleSelect.Items.Count>0) cboVehicleSelect.SelectedIndex=0;
        }

        private void CboVehicleSelect_Changed(object sender, EventArgs e)
        {
            if(cboVehicleSelect.SelectedItem is VehicleItem vi)
            {
                selectedVehicleID = vi.ID;
                LoadFuelRecords(); LoadTrips(); UpdateDashboard(); LoadAnalytics();
            }
            else selectedVehicleID = -1;
        }

        private void LoadVehicleGrid() =>
            dgvVehicles.DataSource = VehicleBL.GetAllVehicles();

        private void LoadFuelRecords()
        {
            if(selectedVehicleID<0) return;
            dgvFuelRecords.DataSource = FuelRecordBL.GetRecords(selectedVehicleID);
        }

        private void LoadTrips()
        {
            if(selectedVehicleID<0) return;
            dgvTrips.DataSource = TripBL.GetTrips(selectedVehicleID);
        }

        private void UpdateDashboard()
        {
            DataTable summary = VehicleBL.GetVehicleSummary();
            lblTotalVehicles.Text = summary.Rows.Count.ToString();

            if(selectedVehicleID>0)
            {
                decimal fuel  = FuelRecordBL.GetTotalFuel(selectedVehicleID);
                decimal spent = FuelRecordBL.GetTotalSpent(selectedVehicleID);
                lblTotalFuel.Text  = fuel.ToString("N1") + " L";
                lblTotalSpent.Text = "PKR " + spent.ToString("N0");

                DataTable trips = TripBL.GetTrips(selectedVehicleID);
                decimal totalDist=0, totalFuel2=0;
                foreach(DataRow r in trips.Rows){
                    totalDist  += Convert.ToDecimal(r["DistanceKM"]);
                    totalFuel2 += Convert.ToDecimal(r["FuelUsed"]);
                }
                lblAvgKMPL.Text = totalFuel2>0
                    ? (totalDist/totalFuel2).ToString("F1")+" km/L"
                    : "—";
            }

            // Recent records
            var dgvR = pnlDashboard.Controls["dgvRecent"] as DataGridView;
            if(dgvR!=null && selectedVehicleID>0)
                dgvR.DataSource = FuelRecordBL.GetRecords(selectedVehicleID);
        }

        private void LoadAnalytics()
        {
            if(selectedVehicleID<0) return;
            DataTable dt = FuelRecordBL.GetMonthlyReport(selectedVehicleID, DateTime.Now.Year);
            chartMonthly.Series.Clear();

            var sFuel = new Series("Fuel (L)") {
                ChartType = SeriesChartType.Column,
                Color = clrAccent, BorderWidth = 2
            };
            var sCost = new Series("Cost (PKR/100)") {
                ChartType = SeriesChartType.Line,
                Color = clrOrange, BorderWidth = 2
            };

            foreach(DataRow row in dt.Rows)
            {
                string mn = row["MonthName"].ToString().Substring(0,3);
                sFuel.Points.AddXY(mn, Convert.ToDouble(row["TotalFuel"]));
                sCost.Points.AddXY(mn, Convert.ToDouble(row["TotalCost"])/100);
            }
            chartMonthly.Series.Add(sFuel);
            chartMonthly.Series.Add(sCost);

            decimal avg = AnalyticsBL.GetMonthlyAvgCost(selectedVehicleID);
            lblAnalyticsInfo.Text = $"📊 Monthly Avg Spend: PKR {avg:N0}   |   Year: {DateTime.Now.Year}";
        }

        // ============================================================
        //  PANEL SWITCHING WITH FADE ANIMATION
        // ============================================================
        private void ShowPanel(string name)
        {
            activeTab = name;
            pnlDashboard.Visible   = (name=="Dashboard");
            pnlVehicles.Visible    = (name=="Vehicles");
            pnlFuelRecords.Visible = (name=="Fuel Records");
            pnlTrips.Visible       = (name=="Trips");
            pnlAnalytics.Visible   = (name=="Analytics");

            if(name=="Dashboard")    UpdateDashboard();
            if(name=="Vehicles")     LoadVehicleGrid();
            if(name=="Fuel Records") LoadFuelRecords();
            if(name=="Trips")        LoadTrips();
            if(name=="Analytics")    LoadAnalytics();
        }

        private void AnimTimer_Tick(object sender, EventArgs e) { /* fade hook */ }

        // ============================================================
        //  FORM HELPERS
        // ============================================================
        private void FillVehicleForm()
        {
            if(dgvVehicles.SelectedRows.Count==0) return;
            var row = dgvVehicles.SelectedRows[0];
            txtVName.Text  = row.Cells["VehicleName"].Value?.ToString();
            txtVOwner.Text = row.Cells["OwnerName"].Value?.ToString();
            txtVTank.Text  = row.Cells["TankCapacity"].Value?.ToString();
            string ft = row.Cells["FuelType"].Value?.ToString();
            int idx = cboFuelType.Items.IndexOf(ft);
            if(idx>=0) cboFuelType.SelectedIndex=idx;
        }
        private void ClearVehicleForm()  { txtVName.Clear();txtVOwner.Clear();txtVTank.Clear();cboFuelType.SelectedIndex=0; }
        private void ClearFuelForm()     { txtFuelAdded.Clear();txtCostPerLiter.Clear();txtOdometer.Clear();txtNotes.Clear(); }
        private void ClearTripForm()     { txtStartKM.Clear();txtEndKM.Clear();txtFuelUsed.Clear();txtPurpose.Clear(); }

        private void ShowMsg(string msg, bool ok)
        {
            MessageBox.Show(msg, ok?"Success":"Validation", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }

    // Helper class for ComboBox items
    public class VehicleItem
    {
        public int    ID   { get; }
        public string Name { get; }
        public VehicleItem(int id, string name) { ID=id; Name=name; }
        public override string ToString() => Name;
    }
}
