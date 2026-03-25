namespace PlcReader.Forms
{
    partial class SettingsForm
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

            // Main controls
            this.tabControl = new TabControl();
            this.tabPlc = new TabPage();
            this.tabApi = new TabPage();
            this.tabMachineMapping = new TabPage();
            this.tabShift = new TabPage();
            this.tabGeneral = new TabPage();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            // === PLC Tab Controls ===
            this.lblPlcIp = new Label();
            this.txtPlcIp = new TextBox();
            this.lblPlcPort = new Label();
            this.nudPlcPort = new NumericUpDown();
            this.lblConnectionInterval = new Label();
            this.nudConnectionInterval = new NumericUpDown();
            this.lblRefreshInterval = new Label();
            this.nudRefreshInterval = new NumericUpDown();
            this.lblStartRegister = new Label();
            this.nudStartRegister = new NumericUpDown();
            this.lblRegisterCount = new Label();
            this.nudRegisterCount = new NumericUpDown();
            this.lblMachineCount = new Label();
            this.nudMachineCount = new NumericUpDown();
            this.lblRpmCap = new Label();
            this.nudRpmCap = new NumericUpDown();
            this.lblInvalidRpmThreshold = new Label();
            this.nudInvalidRpmThreshold = new NumericUpDown();
            this.btnTestPlc = new Button();

            // === API Tab Controls ===
            this.lblApiUrl = new Label();
            this.txtApiUrl = new TextBox();
            this.lblBatchUrl = new Label();
            this.txtBatchUrl = new TextBox();
            this.lblApiKey = new Label();
            this.txtApiKey = new TextBox();
            this.lblFactoryId = new Label();
            this.txtFactoryId = new TextBox();
            this.lblTimeoutMs = new Label();
            this.nudTimeoutMs = new NumericUpDown();
            this.btnTestApi = new Button();

            // === Machine Mapping Tab Controls ===
            this.dgvMachineMapping = new DataGridView();
            this.btnResetMapping = new Button();

            // === Shift Tab Controls ===
            this.lblShift1Start = new Label();
            this.dtpShift1Start = new DateTimePicker();
            this.lblShift2Start = new Label();
            this.dtpShift2Start = new DateTimePicker();
            this.lblShift3Start = new Label();
            this.dtpShift3Start = new DateTimePicker();
            this.lblTurnReset1 = new Label();
            this.dtpTurnReset1 = new DateTimePicker();
            this.lblTurnReset2 = new Label();
            this.dtpTurnReset2 = new DateTimePicker();
            this.lblTurnReset3 = new Label();
            this.dtpTurnReset3 = new DateTimePicker();
            this.chkTurnResetEnabled = new CheckBox();

            // === General Tab Controls ===
            this.chkStartWithWindows = new CheckBox();
            this.chkStartMinimized = new CheckBox();
            this.lblLogPath = new Label();
            this.txtLogPath = new TextBox();
            this.lblLogRetentionDays = new Label();
            this.nudLogRetentionDays = new NumericUpDown();

            // Suspend layouts
            this.tabControl.SuspendLayout();
            this.tabPlc.SuspendLayout();
            this.tabApi.SuspendLayout();
            this.tabMachineMapping.SuspendLayout();
            this.tabShift.SuspendLayout();
            this.tabGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.nudPlcPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudConnectionInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudRefreshInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudStartRegister).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudRegisterCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudMachineCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudRpmCap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudInvalidRpmThreshold).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudTimeoutMs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.nudLogRetentionDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvMachineMapping).BeginInit();
            this.SuspendLayout();

            // ===== TabControl =====
            this.tabControl.Dock = DockStyle.Top;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Size = new System.Drawing.Size(550, 420);
            this.tabControl.TabPages.AddRange(new TabPage[] {
                this.tabPlc,
                this.tabApi,
                this.tabMachineMapping,
                this.tabShift,
                this.tabGeneral
            });

            // ===== PLC Tab =====
            this.tabPlc.Text = "PLC";
            this.tabPlc.Padding = new Padding(15);
            this.tabPlc.UseVisualStyleBackColor = true;

            int plcY = 15;
            int plcLabelX = 20;
            int plcInputX = 200;
            int plcRowH = 35;

            this.lblPlcIp.Text = "IP Adresi:";
            this.lblPlcIp.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblPlcIp.AutoSize = true;
            this.txtPlcIp.Location = new System.Drawing.Point(plcInputX, plcY);
            this.txtPlcIp.Size = new System.Drawing.Size(200, 23);

            plcY += plcRowH;
            this.lblPlcPort.Text = "Port:";
            this.lblPlcPort.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblPlcPort.AutoSize = true;
            this.nudPlcPort.Location = new System.Drawing.Point(plcInputX, plcY);
            this.nudPlcPort.Size = new System.Drawing.Size(100, 23);
            this.nudPlcPort.Minimum = 1;
            this.nudPlcPort.Maximum = 65535;

            plcY += plcRowH;
            this.lblConnectionInterval.Text = "Baglanti Araligi (ms):";
            this.lblConnectionInterval.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblConnectionInterval.AutoSize = true;
            this.nudConnectionInterval.Location = new System.Drawing.Point(plcInputX, plcY);
            this.nudConnectionInterval.Size = new System.Drawing.Size(100, 23);
            this.nudConnectionInterval.Minimum = 500;
            this.nudConnectionInterval.Maximum = 60000;
            this.nudConnectionInterval.Increment = 500;

            plcY += plcRowH;
            this.lblRefreshInterval.Text = "Yenileme Araligi (ms):";
            this.lblRefreshInterval.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblRefreshInterval.AutoSize = true;
            this.nudRefreshInterval.Location = new System.Drawing.Point(plcInputX, plcY);
            this.nudRefreshInterval.Size = new System.Drawing.Size(100, 23);
            this.nudRefreshInterval.Minimum = 500;
            this.nudRefreshInterval.Maximum = 60000;
            this.nudRefreshInterval.Increment = 500;

            plcY += plcRowH;
            this.lblStartRegister.Text = "Baslangic Register:";
            this.lblStartRegister.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblStartRegister.AutoSize = true;
            this.nudStartRegister.Location = new System.Drawing.Point(plcInputX, plcY);
            this.nudStartRegister.Size = new System.Drawing.Size(100, 23);
            this.nudStartRegister.Minimum = 0;
            this.nudStartRegister.Maximum = 65535;

            plcY += plcRowH;
            this.lblRegisterCount.Text = "Register Sayisi:";
            this.lblRegisterCount.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblRegisterCount.AutoSize = true;
            this.nudRegisterCount.Location = new System.Drawing.Point(plcInputX, plcY);
            this.nudRegisterCount.Size = new System.Drawing.Size(100, 23);
            this.nudRegisterCount.Minimum = 1;
            this.nudRegisterCount.Maximum = 65535;

            plcY += plcRowH;
            this.lblMachineCount.Text = "Makine Sayisi:";
            this.lblMachineCount.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblMachineCount.AutoSize = true;
            this.nudMachineCount.Location = new System.Drawing.Point(plcInputX, plcY);
            this.nudMachineCount.Size = new System.Drawing.Size(100, 23);
            this.nudMachineCount.Minimum = 1;
            this.nudMachineCount.Maximum = 200;

            plcY += plcRowH;
            this.lblRpmCap.Text = "RPM Ustu Sinir:";
            this.lblRpmCap.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblRpmCap.AutoSize = true;
            this.nudRpmCap.Location = new System.Drawing.Point(plcInputX, plcY);
            this.nudRpmCap.Size = new System.Drawing.Size(100, 23);
            this.nudRpmCap.Minimum = 1;
            this.nudRpmCap.Maximum = 1000;

            plcY += plcRowH;
            this.lblInvalidRpmThreshold.Text = "Gecersiz RPM Esigi:";
            this.lblInvalidRpmThreshold.Location = new System.Drawing.Point(plcLabelX, plcY + 3);
            this.lblInvalidRpmThreshold.AutoSize = true;
            this.nudInvalidRpmThreshold.Location = new System.Drawing.Point(plcInputX, plcY);
            this.nudInvalidRpmThreshold.Size = new System.Drawing.Size(100, 23);
            this.nudInvalidRpmThreshold.Minimum = 1;
            this.nudInvalidRpmThreshold.Maximum = 65535;

            plcY += plcRowH + 5;
            this.btnTestPlc.Text = "Baglanti Testi";
            this.btnTestPlc.Location = new System.Drawing.Point(plcInputX, plcY);
            this.btnTestPlc.Size = new System.Drawing.Size(130, 30);
            this.btnTestPlc.Click += new EventHandler(this.btnTestPlc_Click);

            this.tabPlc.Controls.AddRange(new Control[] {
                lblPlcIp, txtPlcIp,
                lblPlcPort, nudPlcPort,
                lblConnectionInterval, nudConnectionInterval,
                lblRefreshInterval, nudRefreshInterval,
                lblStartRegister, nudStartRegister,
                lblRegisterCount, nudRegisterCount,
                lblMachineCount, nudMachineCount,
                lblRpmCap, nudRpmCap,
                lblInvalidRpmThreshold, nudInvalidRpmThreshold,
                btnTestPlc
            });

            // ===== API Tab =====
            this.tabApi.Text = "Web API";
            this.tabApi.Padding = new Padding(15);
            this.tabApi.UseVisualStyleBackColor = true;

            int apiY = 15;
            int apiLabelX = 20;
            int apiInputX = 150;
            int apiRowH = 35;

            this.lblApiUrl.Text = "API URL:";
            this.lblApiUrl.Location = new System.Drawing.Point(apiLabelX, apiY + 3);
            this.lblApiUrl.AutoSize = true;
            this.txtApiUrl.Location = new System.Drawing.Point(apiInputX, apiY);
            this.txtApiUrl.Size = new System.Drawing.Size(350, 23);

            apiY += apiRowH;
            this.lblBatchUrl.Text = "Batch URL:";
            this.lblBatchUrl.Location = new System.Drawing.Point(apiLabelX, apiY + 3);
            this.lblBatchUrl.AutoSize = true;
            this.txtBatchUrl.Location = new System.Drawing.Point(apiInputX, apiY);
            this.txtBatchUrl.Size = new System.Drawing.Size(350, 23);

            apiY += apiRowH;
            this.lblApiKey.Text = "API Key:";
            this.lblApiKey.Location = new System.Drawing.Point(apiLabelX, apiY + 3);
            this.lblApiKey.AutoSize = true;
            this.txtApiKey.Location = new System.Drawing.Point(apiInputX, apiY);
            this.txtApiKey.Size = new System.Drawing.Size(350, 23);
            this.txtApiKey.UseSystemPasswordChar = true;

            apiY += apiRowH;
            this.lblFactoryId.Text = "Fabrika ID:";
            this.lblFactoryId.Location = new System.Drawing.Point(apiLabelX, apiY + 3);
            this.lblFactoryId.AutoSize = true;
            this.txtFactoryId.Location = new System.Drawing.Point(apiInputX, apiY);
            this.txtFactoryId.Size = new System.Drawing.Size(200, 23);

            apiY += apiRowH;
            this.lblTimeoutMs.Text = "Timeout (ms):";
            this.lblTimeoutMs.Location = new System.Drawing.Point(apiLabelX, apiY + 3);
            this.lblTimeoutMs.AutoSize = true;
            this.nudTimeoutMs.Location = new System.Drawing.Point(apiInputX, apiY);
            this.nudTimeoutMs.Size = new System.Drawing.Size(100, 23);
            this.nudTimeoutMs.Minimum = 500;
            this.nudTimeoutMs.Maximum = 30000;
            this.nudTimeoutMs.Increment = 500;

            apiY += apiRowH + 5;
            this.btnTestApi.Text = "Baglanti Testi";
            this.btnTestApi.Location = new System.Drawing.Point(apiInputX, apiY);
            this.btnTestApi.Size = new System.Drawing.Size(130, 30);
            this.btnTestApi.Click += new EventHandler(this.btnTestApi_Click);

            this.tabApi.Controls.AddRange(new Control[] {
                lblApiUrl, txtApiUrl,
                lblBatchUrl, txtBatchUrl,
                lblApiKey, txtApiKey,
                lblFactoryId, txtFactoryId,
                lblTimeoutMs, nudTimeoutMs,
                btnTestApi
            });

            // ===== Machine Mapping Tab =====
            this.tabMachineMapping.Text = "Makine Esleme";
            this.tabMachineMapping.Padding = new Padding(10);
            this.tabMachineMapping.UseVisualStyleBackColor = true;

            this.dgvMachineMapping.Location = new System.Drawing.Point(10, 10);
            this.dgvMachineMapping.Size = new System.Drawing.Size(510, 330);
            this.dgvMachineMapping.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            this.dgvMachineMapping.AllowUserToAddRows = false;
            this.dgvMachineMapping.AllowUserToDeleteRows = false;
            this.dgvMachineMapping.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMachineMapping.RowHeadersVisible = false;
            this.dgvMachineMapping.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.btnResetMapping.Text = "Varsayilana Don";
            this.btnResetMapping.Location = new System.Drawing.Point(10, 350);
            this.btnResetMapping.Size = new System.Drawing.Size(150, 30);
            this.btnResetMapping.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnResetMapping.Click += new EventHandler(this.btnResetMapping_Click);

            this.tabMachineMapping.Controls.Add(this.dgvMachineMapping);
            this.tabMachineMapping.Controls.Add(this.btnResetMapping);

            // ===== Shift Tab =====
            this.tabShift.Text = "Vardiya";
            this.tabShift.Padding = new Padding(15);
            this.tabShift.UseVisualStyleBackColor = true;

            int shiftY = 20;
            int shiftLabelX = 20;
            int shiftInputX = 200;
            int shiftRowH = 40;

            this.lblShift1Start.Text = "Vardiya 1 Baslangic:";
            this.lblShift1Start.Location = new System.Drawing.Point(shiftLabelX, shiftY + 3);
            this.lblShift1Start.AutoSize = true;
            this.dtpShift1Start.Location = new System.Drawing.Point(shiftInputX, shiftY);
            this.dtpShift1Start.Size = new System.Drawing.Size(120, 23);
            this.dtpShift1Start.Format = DateTimePickerFormat.Custom;
            this.dtpShift1Start.CustomFormat = "HH:mm";
            this.dtpShift1Start.ShowUpDown = true;

            shiftY += shiftRowH;
            this.lblShift2Start.Text = "Vardiya 2 Baslangic:";
            this.lblShift2Start.Location = new System.Drawing.Point(shiftLabelX, shiftY + 3);
            this.lblShift2Start.AutoSize = true;
            this.dtpShift2Start.Location = new System.Drawing.Point(shiftInputX, shiftY);
            this.dtpShift2Start.Size = new System.Drawing.Size(120, 23);
            this.dtpShift2Start.Format = DateTimePickerFormat.Custom;
            this.dtpShift2Start.CustomFormat = "HH:mm";
            this.dtpShift2Start.ShowUpDown = true;

            shiftY += shiftRowH;
            this.lblShift3Start.Text = "Vardiya 3 Baslangic:";
            this.lblShift3Start.Location = new System.Drawing.Point(shiftLabelX, shiftY + 3);
            this.lblShift3Start.AutoSize = true;
            this.dtpShift3Start.Location = new System.Drawing.Point(shiftInputX, shiftY);
            this.dtpShift3Start.Size = new System.Drawing.Size(120, 23);
            this.dtpShift3Start.Format = DateTimePickerFormat.Custom;
            this.dtpShift3Start.CustomFormat = "HH:mm";
            this.dtpShift3Start.ShowUpDown = true;

            shiftY += shiftRowH + 10;
            this.lblTurnReset1.Text = "Tur Sifirlama 1:";
            this.lblTurnReset1.Location = new System.Drawing.Point(shiftLabelX, shiftY + 3);
            this.lblTurnReset1.AutoSize = true;
            this.dtpTurnReset1.Location = new System.Drawing.Point(shiftInputX, shiftY);
            this.dtpTurnReset1.Size = new System.Drawing.Size(120, 23);
            this.dtpTurnReset1.Format = DateTimePickerFormat.Custom;
            this.dtpTurnReset1.CustomFormat = "HH:mm";
            this.dtpTurnReset1.ShowUpDown = true;

            shiftY += shiftRowH;
            this.lblTurnReset2.Text = "Tur Sifirlama 2:";
            this.lblTurnReset2.Location = new System.Drawing.Point(shiftLabelX, shiftY + 3);
            this.lblTurnReset2.AutoSize = true;
            this.dtpTurnReset2.Location = new System.Drawing.Point(shiftInputX, shiftY);
            this.dtpTurnReset2.Size = new System.Drawing.Size(120, 23);
            this.dtpTurnReset2.Format = DateTimePickerFormat.Custom;
            this.dtpTurnReset2.CustomFormat = "HH:mm";
            this.dtpTurnReset2.ShowUpDown = true;

            shiftY += shiftRowH;
            this.lblTurnReset3.Text = "Tur Sifirlama 3:";
            this.lblTurnReset3.Location = new System.Drawing.Point(shiftLabelX, shiftY + 3);
            this.lblTurnReset3.AutoSize = true;
            this.dtpTurnReset3.Location = new System.Drawing.Point(shiftInputX, shiftY);
            this.dtpTurnReset3.Size = new System.Drawing.Size(120, 23);
            this.dtpTurnReset3.Format = DateTimePickerFormat.Custom;
            this.dtpTurnReset3.CustomFormat = "HH:mm";
            this.dtpTurnReset3.ShowUpDown = true;

            shiftY += shiftRowH;
            this.chkTurnResetEnabled.Text = "Tur Sifirlama Aktif";
            this.chkTurnResetEnabled.Location = new System.Drawing.Point(shiftInputX, shiftY);
            this.chkTurnResetEnabled.AutoSize = true;

            this.tabShift.Controls.AddRange(new Control[] {
                lblShift1Start, dtpShift1Start,
                lblShift2Start, dtpShift2Start,
                lblShift3Start, dtpShift3Start,
                lblTurnReset1, dtpTurnReset1,
                lblTurnReset2, dtpTurnReset2,
                lblTurnReset3, dtpTurnReset3,
                chkTurnResetEnabled
            });

            // ===== General Tab =====
            this.tabGeneral.Text = "Genel";
            this.tabGeneral.Padding = new Padding(15);
            this.tabGeneral.UseVisualStyleBackColor = true;

            int genY = 20;
            int genLabelX = 20;
            int genInputX = 200;
            int genRowH = 35;

            this.chkStartWithWindows.Text = "Windows ile Baslat";
            this.chkStartWithWindows.Location = new System.Drawing.Point(genLabelX, genY);
            this.chkStartWithWindows.AutoSize = true;

            genY += genRowH;
            this.chkStartMinimized.Text = "Kucultulmus Baslat";
            this.chkStartMinimized.Location = new System.Drawing.Point(genLabelX, genY);
            this.chkStartMinimized.AutoSize = true;

            genY += genRowH + 10;
            this.lblLogPath.Text = "Log Dizini:";
            this.lblLogPath.Location = new System.Drawing.Point(genLabelX, genY + 3);
            this.lblLogPath.AutoSize = true;
            this.txtLogPath.Location = new System.Drawing.Point(genInputX, genY);
            this.txtLogPath.Size = new System.Drawing.Size(250, 23);

            genY += genRowH;
            this.lblLogRetentionDays.Text = "Log Saklama (gun):";
            this.lblLogRetentionDays.Location = new System.Drawing.Point(genLabelX, genY + 3);
            this.lblLogRetentionDays.AutoSize = true;
            this.nudLogRetentionDays.Location = new System.Drawing.Point(genInputX, genY);
            this.nudLogRetentionDays.Size = new System.Drawing.Size(100, 23);
            this.nudLogRetentionDays.Minimum = 1;
            this.nudLogRetentionDays.Maximum = 365;

            this.tabGeneral.Controls.AddRange(new Control[] {
                chkStartWithWindows, chkStartMinimized,
                lblLogPath, txtLogPath,
                lblLogRetentionDays, nudLogRetentionDays
            });

            // ===== Buttons =====
            this.btnSave.Text = "Kaydet";
            this.btnSave.Location = new System.Drawing.Point(350, 430);
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.Click += new EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "Iptal";
            this.btnCancel.Location = new System.Drawing.Point(450, 430);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);

            // ===== SettingsForm =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 475);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Ayarlar";

            // Resume layouts
            ((System.ComponentModel.ISupportInitialize)this.nudPlcPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudConnectionInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudRefreshInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudStartRegister).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudRegisterCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudMachineCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudRpmCap).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudInvalidRpmThreshold).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudTimeoutMs).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.nudLogRetentionDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)this.dgvMachineMapping).EndInit();
            this.tabPlc.ResumeLayout(false);
            this.tabPlc.PerformLayout();
            this.tabApi.ResumeLayout(false);
            this.tabApi.PerformLayout();
            this.tabMachineMapping.ResumeLayout(false);
            this.tabShift.ResumeLayout(false);
            this.tabShift.PerformLayout();
            this.tabGeneral.ResumeLayout(false);
            this.tabGeneral.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage tabPlc;
        private TabPage tabApi;
        private TabPage tabMachineMapping;
        private TabPage tabShift;
        private TabPage tabGeneral;
        private Button btnSave;
        private Button btnCancel;

        // PLC Tab
        private Label lblPlcIp;
        private TextBox txtPlcIp;
        private Label lblPlcPort;
        private NumericUpDown nudPlcPort;
        private Label lblConnectionInterval;
        private NumericUpDown nudConnectionInterval;
        private Label lblRefreshInterval;
        private NumericUpDown nudRefreshInterval;
        private Label lblStartRegister;
        private NumericUpDown nudStartRegister;
        private Label lblRegisterCount;
        private NumericUpDown nudRegisterCount;
        private Label lblMachineCount;
        private NumericUpDown nudMachineCount;
        private Label lblRpmCap;
        private NumericUpDown nudRpmCap;
        private Label lblInvalidRpmThreshold;
        private NumericUpDown nudInvalidRpmThreshold;
        private Button btnTestPlc;

        // API Tab
        private Label lblApiUrl;
        private TextBox txtApiUrl;
        private Label lblBatchUrl;
        private TextBox txtBatchUrl;
        private Label lblApiKey;
        private TextBox txtApiKey;
        private Label lblFactoryId;
        private TextBox txtFactoryId;
        private Label lblTimeoutMs;
        private NumericUpDown nudTimeoutMs;
        private Button btnTestApi;

        // Machine Mapping Tab
        private DataGridView dgvMachineMapping;
        private Button btnResetMapping;

        // Shift Tab
        private Label lblShift1Start;
        private DateTimePicker dtpShift1Start;
        private Label lblShift2Start;
        private DateTimePicker dtpShift2Start;
        private Label lblShift3Start;
        private DateTimePicker dtpShift3Start;
        private Label lblTurnReset1;
        private DateTimePicker dtpTurnReset1;
        private Label lblTurnReset2;
        private DateTimePicker dtpTurnReset2;
        private Label lblTurnReset3;
        private DateTimePicker dtpTurnReset3;
        private CheckBox chkTurnResetEnabled;

        // General Tab
        private CheckBox chkStartWithWindows;
        private CheckBox chkStartMinimized;
        private Label lblLogPath;
        private TextBox txtLogPath;
        private Label lblLogRetentionDays;
        private NumericUpDown nudLogRetentionDays;
    }
}
