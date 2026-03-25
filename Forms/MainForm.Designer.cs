namespace PlcReader.Forms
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
            this.components = new System.ComponentModel.Container();

            // Top Panel
            this.pnlTop = new Panel();
            this.lblPlcStatus = new Label();
            this.lblApiStatus = new Label();
            this.lblLastSendTime = new Label();
            this.btnSettings = new Button();
            this.btnMinimizeToTray = new Button();

            // Center - SplitContainer
            this.splitContainer = new SplitContainer();

            // Left - Machine ListView
            this.lvMachines = new ListView();
            this.colMachineId = new ColumnHeader();
            this.colRpm = new ColumnHeader();
            this.colTurn = new ColumnHeader();
            this.colStatus = new ColumnHeader();

            // Right - Log
            this.lstLog = new ListBox();

            // Bottom Panel
            this.pnlBottom = new Panel();
            this.lblActiveMachines = new Label();
            this.lblQueueCount = new Label();

            // System Tray
            this.notifyIcon = new NotifyIcon(this.components);
            this.trayContextMenu = new ContextMenuStrip(this.components);
            this.trayMenuShow = new ToolStripMenuItem();
            this.trayMenuExit = new ToolStripMenuItem();

            // Timers
            this.connectionTimer = new System.Windows.Forms.Timer(this.components);
            this.refreshTimer = new System.Windows.Forms.Timer(this.components);

            this.SuspendLayout();

            // ===== pnlTop =====
            this.pnlTop.SuspendLayout();
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 60;
            this.pnlTop.Padding = new Padding(10);

            this.lblPlcStatus.AutoSize = true;
            this.lblPlcStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPlcStatus.ForeColor = System.Drawing.Color.Red;
            this.lblPlcStatus.Location = new System.Drawing.Point(15, 20);
            this.lblPlcStatus.Text = "PLC: Bagli Degil";

            this.lblApiStatus.AutoSize = true;
            this.lblApiStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApiStatus.ForeColor = System.Drawing.Color.Red;
            this.lblApiStatus.Location = new System.Drawing.Point(200, 20);
            this.lblApiStatus.Text = "API: Bagli Degil";

            this.lblLastSendTime.AutoSize = true;
            this.lblLastSendTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLastSendTime.Location = new System.Drawing.Point(400, 20);
            this.lblLastSendTime.Text = "Son Gonderim: -";

            // btnConnect
            this.btnConnect = new Button();
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConnect.Location = new System.Drawing.Point(600, 15);
            this.btnConnect.Size = new System.Drawing.Size(100, 30);
            this.btnConnect.Text = "Baslat";
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.FlatStyle = FlatStyle.Flat;
            this.btnConnect.Click += new EventHandler(this.btnConnect_Click);

            // btnDisconnect
            this.btnDisconnect = new Button();
            this.btnDisconnect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.Location = new System.Drawing.Point(710, 15);
            this.btnDisconnect.Size = new System.Drawing.Size(120, 30);
            this.btnDisconnect.Text = "Baglantiyi Kes";
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(178, 34, 34);
            this.btnDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnDisconnect.FlatStyle = FlatStyle.Flat;
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Click += new EventHandler(this.btnDisconnect_Click);

            this.btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSettings.Location = new System.Drawing.Point(940, 15);
            this.btnSettings.Size = new System.Drawing.Size(100, 30);
            this.btnSettings.Text = "\u2699 Ayarlar";
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new EventHandler(this.btnSettings_Click);

            this.btnMinimizeToTray.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnMinimizeToTray.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMinimizeToTray.Location = new System.Drawing.Point(1050, 15);
            this.btnMinimizeToTray.Size = new System.Drawing.Size(30, 30);
            this.btnMinimizeToTray.Text = "_";
            this.btnMinimizeToTray.UseVisualStyleBackColor = true;
            this.btnMinimizeToTray.Click += new EventHandler(this.btnMinimizeToTray_Click);

            this.pnlTop.Controls.Add(this.lblPlcStatus);
            this.pnlTop.Controls.Add(this.lblApiStatus);
            this.pnlTop.Controls.Add(this.lblLastSendTime);
            this.pnlTop.Controls.Add(this.btnConnect);
            this.pnlTop.Controls.Add(this.btnDisconnect);
            this.pnlTop.Controls.Add(this.btnSettings);
            this.pnlTop.Controls.Add(this.btnMinimizeToTray);

            // ===== SplitContainer =====
            ((System.ComponentModel.ISupportInitialize)this.splitContainer).BeginInit();
            this.splitContainer.Dock = DockStyle.Fill;
            this.splitContainer.SplitterDistance = 650;
            this.splitContainer.SplitterWidth = 5;
            this.splitContainer.BorderStyle = BorderStyle.FixedSingle;

            // ===== lvMachines (Left Panel) =====
            this.lvMachines.Dock = DockStyle.Fill;
            this.lvMachines.View = View.Details;
            this.lvMachines.FullRowSelect = true;
            this.lvMachines.GridLines = true;
            this.lvMachines.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lvMachines.HeaderStyle = ColumnHeaderStyle.Nonclickable;

            this.colMachineId.Text = "Makine";
            this.colMachineId.Width = 100;
            this.colRpm.Text = "RPM";
            this.colRpm.Width = 80;
            this.colRpm.TextAlign = HorizontalAlignment.Center;
            this.colTurn.Text = "Tur";
            this.colTurn.Width = 100;
            this.colTurn.TextAlign = HorizontalAlignment.Center;
            this.colStatus.Text = "Durum";
            this.colStatus.Width = 120;
            this.colStatus.TextAlign = HorizontalAlignment.Center;

            this.lvMachines.Columns.AddRange(new ColumnHeader[] {
                this.colMachineId, this.colRpm, this.colTurn, this.colStatus
            });

            this.splitContainer.Panel1.Controls.Add(this.lvMachines);

            // ===== lstLog (Right Panel) =====
            this.lstLog.Dock = DockStyle.Fill;
            this.lstLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.lstLog.IntegralHeight = false;
            this.lstLog.HorizontalScrollbar = true;

            this.splitContainer.Panel2.Controls.Add(this.lstLog);

            // ===== pnlBottom =====
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.pnlBottom.Dock = DockStyle.Bottom;
            this.pnlBottom.Height = 35;
            this.pnlBottom.Padding = new Padding(10, 5, 10, 5);

            this.lblActiveMachines.AutoSize = true;
            this.lblActiveMachines.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActiveMachines.Location = new System.Drawing.Point(15, 8);
            this.lblActiveMachines.Text = "Aktif Makine: 0";

            this.lblQueueCount.AutoSize = true;
            this.lblQueueCount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQueueCount.Location = new System.Drawing.Point(200, 8);
            this.lblQueueCount.Text = "Kuyruk: 0";

            this.pnlBottom.Controls.Add(this.lblActiveMachines);
            this.pnlBottom.Controls.Add(this.lblQueueCount);

            // ===== NotifyIcon =====
            this.notifyIcon.Text = "PLC Reader";
            this.notifyIcon.Visible = true;
            this.notifyIcon.DoubleClick += new EventHandler(this.notifyIcon_DoubleClick);
            this.notifyIcon.ContextMenuStrip = this.trayContextMenu;

            this.trayMenuShow.Text = "Goster";
            this.trayMenuShow.Click += new EventHandler(this.trayMenuShow_Click);
            this.trayMenuExit.Text = "Cikis";
            this.trayMenuExit.Click += new EventHandler(this.trayMenuExit_Click);
            this.trayContextMenu.Items.AddRange(new ToolStripItem[] {
                this.trayMenuShow,
                this.trayMenuExit
            });

            // ===== Timers =====
            this.connectionTimer.Interval = 3000;
            this.connectionTimer.Tick += new EventHandler(this.connectionTimer_Tick);

            this.refreshTimer.Interval = 3000;
            this.refreshTimer.Tick += new EventHandler(this.refreshTimer_Tick);

            // ===== MainForm =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Text = "PLC Reader - Uretim Takip";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);
            this.Resize += new EventHandler(this.MainForm_Resize);
            this.Load += new EventHandler(this.MainForm_Load);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)this.splitContainer).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblPlcStatus;
        private Label lblApiStatus;
        private Label lblLastSendTime;
        private Button btnSettings;
        private Button btnMinimizeToTray;
        private SplitContainer splitContainer;
        private ListView lvMachines;
        private ColumnHeader colMachineId;
        private ColumnHeader colRpm;
        private ColumnHeader colTurn;
        private ColumnHeader colStatus;
        private ListBox lstLog;
        private Panel pnlBottom;
        private Label lblActiveMachines;
        private Label lblQueueCount;
        private NotifyIcon notifyIcon;
        private ContextMenuStrip trayContextMenu;
        private ToolStripMenuItem trayMenuShow;
        private ToolStripMenuItem trayMenuExit;
        private Button btnConnect;
        private Button btnDisconnect;
        private System.Windows.Forms.Timer connectionTimer;
        private System.Windows.Forms.Timer refreshTimer;
    }
}
