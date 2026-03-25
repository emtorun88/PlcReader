using Newtonsoft.Json;
using PlcReader.Models;
using PlcReader.Services;

namespace PlcReader.Forms
{
    public partial class MainForm : Form
    {
        private AppSettings _appSettings;
        private PlcReaderService _plcReader = null!;
        private ApiSenderService _apiSender = null!;
        private OfflineQueueService _offlineQueue = null!;
        private MachineMapperService _machineMapper = null!;
        private readonly HashSet<string> _turnResetsCompleted = new();
        private bool _isExiting;
        private readonly string _settingsFilePath;

        public MainForm(AppSettings appSettings, string settingsFilePath)
        {
            _appSettings = appSettings;
            _settingsFilePath = settingsFilePath;

            InitializeComponent();
            InitializeServices();
        }

        private void InitializeServices()
        {
            _machineMapper = new MachineMapperService(_appSettings.MachineMapping);
            _plcReader = new PlcReaderService(_appSettings.Plc, _machineMapper);
            _apiSender = new ApiSenderService(_appSettings.Api);
            _offlineQueue = new OfflineQueueService();

            // Wire up events
            _plcReader.OnError += (s, msg) => AddLog($"[HATA] {msg}");
            _plcReader.OnConnectionChanged += (s, connected) =>
            {
                if (InvokeRequired)
                    Invoke(() => UpdatePlcStatus(connected));
                else
                    UpdatePlcStatus(connected);
            };

            // Set timer intervals from settings
            connectionTimer.Interval = _appSettings.Plc.ConnectionInterval;
            refreshTimer.Interval = _appSettings.Plc.RefreshInterval;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            AddLog("PLC Reader baslatildi.");
            AddLog($"PLC Adresi: {_appSettings.Plc.IpAddress}:{_appSettings.Plc.Port}");
            AddLog($"API URL: {_appSettings.Api.Url}");
            AddLog($"Makine Sayisi: {_appSettings.Plc.MachineCount}");
            AddLog($"Kuyruk: {_offlineQueue.Count} kayit bekliyor.");

            UpdateQueueCount();
            AddLog("Baglanmak icin 'Baslat' butonuna basin.");

            if (_appSettings.General.StartMinimized)
            {
                WindowState = FormWindowState.Minimized;
                HideToTray();
            }
        }

        // ========== Timer Events ==========

        private void connectionTimer_Tick(object? sender, EventArgs e)
        {
            if (!_plcReader.IsConnected)
            {
                AddLog("PLC'ye baglaniliyor...");
                bool connected = _plcReader.Connect();
                if (connected)
                {
                    AddLog("PLC baglantisi basarili.");
                    connectionTimer.Stop();
                    refreshTimer.Start();
                    btnConnect.Enabled = false;
                    btnDisconnect.Enabled = true;

                    // Try to flush offline queue on reconnect
                    _ = FlushOfflineQueueAsync();
                }
                else
                {
                    AddLog("PLC baglantisi basarisiz. Yeniden denenecek...");
                }
            }
        }

        private async void refreshTimer_Tick(object? sender, EventArgs e)
        {
            refreshTimer.Stop();

            try
            {
                // Check for shift turn reset
                CheckTurnReset();

                // Read data from PLC
                var machines = _plcReader.ReadData();
                if (machines == null)
                {
                    AddLog("PLC'den veri okunamadi. Yeniden baglanti denenecek...");
                    refreshTimer.Stop();
                    connectionTimer.Start();
                    return;
                }

                // Update machine list UI
                UpdateMachineList(machines);

                // Count active machines (RPM > 0)
                int activeMachines = machines.Count(m => m.Rpm > 0);
                UpdateActiveMachines(activeMachines);

                // Send to API
                bool sent = await _apiSender.SendAsync(
                    machines,
                    _appSettings.Api.FactoryId,
                    _appSettings.Api.ApiKey,
                    _plcReader.IsConnected);

                if (sent)
                {
                    UpdateApiStatus(true);
                    UpdateLastSendTime(DateTime.Now);
                }
                else
                {
                    UpdateApiStatus(false);
                    // Enqueue to offline queue
                    string json = _apiSender.BuildPayloadJson(
                        machines,
                        _appSettings.Api.FactoryId,
                        _appSettings.Api.ApiKey,
                        _plcReader.IsConnected);
                    _offlineQueue.Enqueue(json);
                    AddLog("API gonderilemedi, kuyruga eklendi.");
                    UpdateQueueCount();
                }
            }
            catch (Exception ex)
            {
                AddLog($"[HATA] Yenileme hatasi: {ex.Message}");
            }
            finally
            {
                if (_plcReader.IsConnected)
                    refreshTimer.Start();
            }
        }

        // ========== Turn Reset ==========

        private void CheckTurnReset()
        {
            if (!_appSettings.Shift.TurnResetEnabled)
                return;

            var now = DateTime.Now;
            double windowSeconds = _appSettings.Plc.RefreshInterval / 1000.0 + 2;

            foreach (var resetTimeStr in _appSettings.Shift.TurnResetTimes)
            {
                if (!TimeSpan.TryParse(resetTimeStr, out var resetTime))
                    continue;

                var todayResetTime = now.Date + resetTime;
                string resetKey = todayResetTime.ToString("yyyy-MM-dd HH:mm");

                // Reset at the configured time, but only once per window
                if (now >= todayResetTime && now < todayResetTime.AddSeconds(windowSeconds))
                {
                    if (!_turnResetsCompleted.Contains(resetKey))
                    {
                        AddLog($"Vardiya degisimi - Tur sayaclari sifirlaniyor ({resetTimeStr})...");
                        bool success = _plcReader.ResetTurnCounters();
                        if (success)
                        {
                            AddLog("Tur sayaclari basariyla sifirlandi.");
                        }
                        _turnResetsCompleted.Add(resetKey);
                    }
                }
            }

            // Clean up old reset keys (keep only today's)
            _turnResetsCompleted.RemoveWhere(k => !k.StartsWith(now.ToString("yyyy-MM-dd")));
        }

        // ========== Offline Queue ==========

        private async Task FlushOfflineQueueAsync()
        {
            int queueCount = _offlineQueue.Count;
            if (queueCount == 0) return;

            AddLog($"Cevrimdisi kuyruk gonderiliyor ({queueCount} kayit)...");

            var items = _offlineQueue.Dequeue(50);
            if (items.Count == 0) return;

            bool sent = await _apiSender.SendBatchAsync(items);
            if (sent)
            {
                _offlineQueue.Remove(items.Select(x => x.Id).ToList());
                AddLog($"{items.Count} kuyruk kaydi basariyla gonderildi.");
                UpdateQueueCount();

                // Continue flushing if more remain
                if (_offlineQueue.Count > 0)
                {
                    _ = FlushOfflineQueueAsync();
                }
            }
            else
            {
                AddLog("Kuyruk gonderimi basarisiz. Sonra tekrar denenecek.");
            }
        }

        // ========== Machine List ==========

        private void UpdateMachineList(MachineData[] machines)
        {
            if (InvokeRequired)
            {
                Invoke(() => UpdateMachineListInternal(machines));
                return;
            }
            UpdateMachineListInternal(machines);
        }

        private void UpdateMachineListInternal(MachineData[] machines)
        {
            lvMachines.BeginUpdate();

            // Sort by machine ID for display
            var sorted = machines.OrderBy(m => m.Id).ToArray();

            // First time: populate the list
            if (lvMachines.Items.Count == 0)
            {
                foreach (var m in sorted)
                {
                    string status = GetStatusText(m.Rpm);
                    var item = new ListViewItem(new[]
                    {
                        $"Mak{m.Id}",
                        m.Rpm.ToString(),
                        m.Turn.ToString(),
                        status
                    });
                    item.Tag = m.Id;
                    ColorizeItem(item, m.Rpm);
                    lvMachines.Items.Add(item);
                }
            }
            else
            {
                // Update existing items
                for (int i = 0; i < lvMachines.Items.Count && i < sorted.Length; i++)
                {
                    var item = lvMachines.Items[i];
                    var m = sorted[i];
                    item.SubItems[0].Text = $"Mak{m.Id}";
                    item.SubItems[1].Text = m.Rpm.ToString();
                    item.SubItems[2].Text = m.Turn.ToString();
                    item.SubItems[3].Text = GetStatusText(m.Rpm);
                    ColorizeItem(item, m.Rpm);
                }
            }

            lvMachines.EndUpdate();
        }

        private static string GetStatusText(int rpm)
        {
            if (rpm <= 0) return "DURDU";
            if (rpm <= 20) return "YAVAS";
            return "CALISIYOR";
        }

        private static void ColorizeItem(ListViewItem item, int rpm)
        {
            if (rpm <= 0)
            {
                item.BackColor = System.Drawing.Color.FromArgb(255, 230, 230);
                item.ForeColor = System.Drawing.Color.DarkRed;
            }
            else if (rpm <= 20)
            {
                item.BackColor = System.Drawing.Color.FromArgb(255, 250, 220);
                item.ForeColor = System.Drawing.Color.DarkGoldenrod;
            }
            else
            {
                item.BackColor = System.Drawing.Color.FromArgb(220, 255, 220);
                item.ForeColor = System.Drawing.Color.DarkGreen;
            }
        }

        // ========== UI Updates ==========

        public void AddLog(string message)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {message}";

            if (lstLog.InvokeRequired)
            {
                lstLog.Invoke(() => AppendLogLine(line));
            }
            else
            {
                AppendLogLine(line);
            }
        }

        private void AppendLogLine(string line)
        {
            lstLog.Items.Add(line);

            // Keep last 100 lines
            while (lstLog.Items.Count > 100)
            {
                lstLog.Items.RemoveAt(0);
            }

            // Auto-scroll to bottom
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void UpdatePlcStatus(bool connected)
        {
            if (connected)
            {
                lblPlcStatus.Text = "PLC: Bagli";
                lblPlcStatus.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblPlcStatus.Text = "PLC: Bagli Degil";
                lblPlcStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void UpdateApiStatus(bool connected)
        {
            if (InvokeRequired)
            {
                Invoke(() => UpdateApiStatusInternal(connected));
            }
            else
            {
                UpdateApiStatusInternal(connected);
            }
        }

        private void UpdateApiStatusInternal(bool connected)
        {
            if (connected)
            {
                lblApiStatus.Text = "API: Bagli";
                lblApiStatus.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblApiStatus.Text = "API: Bagli Degil";
                lblApiStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void UpdateLastSendTime(DateTime time)
        {
            if (InvokeRequired)
            {
                Invoke(() => lblLastSendTime.Text = $"Son Gonderim: {time:HH:mm:ss}");
            }
            else
            {
                lblLastSendTime.Text = $"Son Gonderim: {time:HH:mm:ss}";
            }
        }

        private void UpdateActiveMachines(int count)
        {
            if (InvokeRequired)
            {
                Invoke(() => lblActiveMachines.Text = $"Aktif Makine: {count}");
            }
            else
            {
                lblActiveMachines.Text = $"Aktif Makine: {count}";
            }
        }

        private void UpdateQueueCount()
        {
            int count = _offlineQueue.Count;
            if (InvokeRequired)
            {
                Invoke(() => lblQueueCount.Text = $"Kuyruk: {count}");
            }
            else
            {
                lblQueueCount.Text = $"Kuyruk: {count}";
            }
        }

        // ========== Connect / Disconnect ==========

        private void btnConnect_Click(object? sender, EventArgs e)
        {
            btnConnect.Enabled = false;
            btnDisconnect.Enabled = true;
            AddLog("PLC baglanti denemesi baslatildi...");
            connectionTimer.Start();
        }

        private void btnDisconnect_Click(object? sender, EventArgs e)
        {
            refreshTimer.Stop();
            connectionTimer.Stop();
            _plcReader.Disconnect();

            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;

            UpdatePlcStatus(false);
            AddLog("Baglanti kesildi.");
        }

        // ========== Button Events ==========

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            using var settingsForm = new SettingsForm(_appSettings, _settingsFilePath);
            if (settingsForm.ShowDialog(this) == DialogResult.OK)
            {
                // Reload settings
                _appSettings = settingsForm.UpdatedSettings;

                // Reinitialize services with new settings
                refreshTimer.Stop();
                connectionTimer.Stop();

                _plcReader.Disconnect();
                _plcReader.Dispose();
                _apiSender.Dispose();

                InitializeServices();

                AddLog("Ayarlar guncellendi. Yeniden baglanti kuruluyor...");
                connectionTimer.Start();
            }
        }

        private void btnMinimizeToTray_Click(object? sender, EventArgs e)
        {
            HideToTray();
        }

        // ========== Tray Events ==========

        private void HideToTray()
        {
            this.Hide();
            notifyIcon.Visible = true;
            notifyIcon.ShowBalloonTip(1000, "PLC Reader", "Uygulama arka planda calisiyor.", ToolTipIcon.Info);
        }

        private void RestoreFromTray()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.BringToFront();
        }

        private void notifyIcon_DoubleClick(object? sender, EventArgs e)
        {
            RestoreFromTray();
        }

        private void trayMenuShow_Click(object? sender, EventArgs e)
        {
            RestoreFromTray();
        }

        private void trayMenuExit_Click(object? sender, EventArgs e)
        {
            _isExiting = true;
            Application.Exit();
        }

        // ========== Form Events ==========

        private void MainForm_Resize(object? sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                HideToTray();
            }
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_isExiting && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }

            // Cleanup
            refreshTimer.Stop();
            connectionTimer.Stop();
            _plcReader.Dispose();
            _apiSender.Dispose();
            _offlineQueue.Dispose();
            notifyIcon.Visible = false;
            notifyIcon.Dispose();
        }
    }
}
