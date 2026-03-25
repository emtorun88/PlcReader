using System.Net.Sockets;
using Newtonsoft.Json;
using PlcReader.Models;

namespace PlcReader.Forms
{
    public partial class SettingsForm : Form
    {
        private readonly AppSettings _settings;
        private readonly string _settingsFilePath;

        public AppSettings UpdatedSettings { get; private set; }

        public SettingsForm(AppSettings settings, string settingsFilePath)
        {
            _settings = settings;
            _settingsFilePath = settingsFilePath;
            UpdatedSettings = settings;

            InitializeComponent();
            LoadSettingsToUI();
        }

        // ========== Load Settings to UI ==========

        private void LoadSettingsToUI()
        {
            // PLC Tab
            txtPlcIp.Text = _settings.Plc.IpAddress;
            nudPlcPort.Value = _settings.Plc.Port;
            nudConnectionInterval.Value = _settings.Plc.ConnectionInterval;
            nudRefreshInterval.Value = _settings.Plc.RefreshInterval;
            nudStartRegister.Value = _settings.Plc.StartRegister;
            nudRegisterCount.Value = _settings.Plc.RegisterCount;
            nudMachineCount.Value = _settings.Plc.MachineCount;
            nudRpmCap.Value = _settings.Plc.RpmCap;
            nudInvalidRpmThreshold.Value = _settings.Plc.InvalidRpmThreshold;

            // API Tab
            txtApiUrl.Text = _settings.Api.Url;
            txtBatchUrl.Text = _settings.Api.BatchUrl;
            txtApiKey.Text = _settings.Api.ApiKey;
            txtFactoryId.Text = _settings.Api.FactoryId;
            nudTimeoutMs.Value = _settings.Api.TimeoutMs;

            // Machine Mapping Tab
            LoadMachineMapping(_settings.MachineMapping);

            // Shift Tab
            SetTimePicker(dtpShift1Start, _settings.Shift.Shift1Start);
            SetTimePicker(dtpShift2Start, _settings.Shift.Shift2Start);
            SetTimePicker(dtpShift3Start, _settings.Shift.Shift3Start);
            if (_settings.Shift.TurnResetTimes.Count > 0)
                SetTimePicker(dtpTurnReset1, _settings.Shift.TurnResetTimes[0]);
            if (_settings.Shift.TurnResetTimes.Count > 1)
                SetTimePicker(dtpTurnReset2, _settings.Shift.TurnResetTimes[1]);
            if (_settings.Shift.TurnResetTimes.Count > 2)
                SetTimePicker(dtpTurnReset3, _settings.Shift.TurnResetTimes[2]);
            chkTurnResetEnabled.Checked = _settings.Shift.TurnResetEnabled;

            // General Tab
            chkStartWithWindows.Checked = _settings.General.StartWithWindows;
            chkStartMinimized.Checked = _settings.General.StartMinimized;
            txtLogPath.Text = _settings.General.LogPath;
            nudLogRetentionDays.Value = _settings.General.LogRetentionDays;
        }

        private void LoadMachineMapping(List<MachineMappingEntry> mappings)
        {
            dgvMachineMapping.Columns.Clear();
            dgvMachineMapping.Rows.Clear();

            var colPlcIndex = new DataGridViewTextBoxColumn
            {
                Name = "PlcIndex",
                HeaderText = "PLC Index",
                ReadOnly = true,
                Width = 100
            };

            var colMachineId = new DataGridViewTextBoxColumn
            {
                Name = "MachineId",
                HeaderText = "Makine ID",
                ReadOnly = false,
                Width = 150
            };

            dgvMachineMapping.Columns.Add(colPlcIndex);
            dgvMachineMapping.Columns.Add(colMachineId);

            foreach (var entry in mappings)
            {
                dgvMachineMapping.Rows.Add(entry.PlcIndex, entry.MachineId);
            }
        }

        private void SetTimePicker(DateTimePicker picker, string timeStr)
        {
            if (TimeSpan.TryParse(timeStr, out var time))
            {
                picker.Value = DateTime.Today.Add(time);
            }
        }

        private string GetTimePickerValue(DateTimePicker picker)
        {
            return picker.Value.ToString("HH:mm");
        }

        // ========== Save Settings from UI ==========

        private AppSettings CollectSettingsFromUI()
        {
            var settings = new AppSettings
            {
                Plc = new PlcSettings
                {
                    IpAddress = txtPlcIp.Text.Trim(),
                    Port = (int)nudPlcPort.Value,
                    ConnectionInterval = (int)nudConnectionInterval.Value,
                    RefreshInterval = (int)nudRefreshInterval.Value,
                    StartRegister = (int)nudStartRegister.Value,
                    RegisterCount = (int)nudRegisterCount.Value,
                    MachineCount = (int)nudMachineCount.Value,
                    RpmCap = (int)nudRpmCap.Value,
                    InvalidRpmThreshold = (int)nudInvalidRpmThreshold.Value
                },
                Api = new ApiSettings
                {
                    Url = txtApiUrl.Text.Trim(),
                    BatchUrl = txtBatchUrl.Text.Trim(),
                    ApiKey = txtApiKey.Text.Trim(),
                    FactoryId = txtFactoryId.Text.Trim(),
                    TimeoutMs = (int)nudTimeoutMs.Value
                },
                Shift = new ShiftSettings
                {
                    Shift1Start = GetTimePickerValue(dtpShift1Start),
                    Shift2Start = GetTimePickerValue(dtpShift2Start),
                    Shift3Start = GetTimePickerValue(dtpShift3Start),
                    TurnResetTimes = new List<string>
                    {
                        GetTimePickerValue(dtpTurnReset1),
                        GetTimePickerValue(dtpTurnReset2),
                        GetTimePickerValue(dtpTurnReset3)
                    },
                    TurnResetEnabled = chkTurnResetEnabled.Checked
                },
                MachineMapping = CollectMachineMapping(),
                General = new GeneralSettings
                {
                    StartWithWindows = chkStartWithWindows.Checked,
                    StartMinimized = chkStartMinimized.Checked,
                    LogPath = txtLogPath.Text.Trim(),
                    LogRetentionDays = (int)nudLogRetentionDays.Value
                }
            };

            return settings;
        }

        private List<MachineMappingEntry> CollectMachineMapping()
        {
            var mappings = new List<MachineMappingEntry>();

            foreach (DataGridViewRow row in dgvMachineMapping.Rows)
            {
                if (row.Cells["PlcIndex"].Value != null && row.Cells["MachineId"].Value != null)
                {
                    mappings.Add(new MachineMappingEntry
                    {
                        PlcIndex = Convert.ToInt32(row.Cells["PlcIndex"].Value),
                        MachineId = row.Cells["MachineId"].Value.ToString() ?? ""
                    });
                }
            }

            return mappings;
        }

        // ========== Button Events ==========

        private void btnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                var settings = CollectSettingsFromUI();

                // Validate
                if (string.IsNullOrWhiteSpace(settings.Plc.IpAddress))
                {
                    MessageBox.Show("PLC IP adresi bos olamaz.", "Dogrulama Hatasi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Save to file
                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(_settingsFilePath, json);

                UpdatedSettings = settings;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ayarlar kaydedilemedi: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnTestPlc_Click(object? sender, EventArgs e)
        {
            string ip = txtPlcIp.Text.Trim();
            int port = (int)nudPlcPort.Value;

            btnTestPlc.Enabled = false;
            btnTestPlc.Text = "Test ediliyor...";

            try
            {
                using var client = new TcpClient();
                var result = client.BeginConnect(ip, port, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(3));

                if (success && client.Connected)
                {
                    client.EndConnect(result);
                    MessageBox.Show($"PLC baglantisi basarili!\n{ip}:{port}",
                        "Baglanti Testi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"PLC'ye baglanilamadi.\n{ip}:{port}",
                        "Baglanti Testi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"PLC baglanti hatasi: {ex.Message}",
                    "Baglanti Testi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTestPlc.Enabled = true;
                btnTestPlc.Text = "Baglanti Testi";
            }
        }

        private async void btnTestApi_Click(object? sender, EventArgs e)
        {
            string url = txtApiUrl.Text.Trim();

            btnTestApi.Enabled = false;
            btnTestApi.Text = "Test ediliyor...";

            try
            {
                using var client = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(5)
                };

                // Just try to reach the endpoint with a HEAD or GET
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                if (!string.IsNullOrWhiteSpace(txtApiKey.Text))
                {
                    request.Headers.Add("X-API-Key", txtApiKey.Text.Trim());
                }

                var response = await client.SendAsync(request);

                MessageBox.Show(
                    $"API yanit kodu: {(int)response.StatusCode} {response.StatusCode}\n{url}",
                    "Baglanti Testi", MessageBoxButtons.OK,
                    response.IsSuccessStatusCode ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"API baglanti hatasi: {ex.Message}",
                    "Baglanti Testi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnTestApi.Enabled = true;
                btnTestApi.Text = "Baglanti Testi";
            }
        }

        private void btnResetMapping_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Makine eslemelerini varsayilan degerlere dondurmek istediginize emin misiniz?",
                "Varsayilana Don", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var defaultMappings = GetDefaultMappings();
                LoadMachineMapping(defaultMappings);
            }
        }

        private List<MachineMappingEntry> GetDefaultMappings()
        {
            // Mapping from existing PLC system (Utils.GetMachineId)
            int[] map = { 0, 3,4,5,6,7,8,9,10,11,12,13,14,1,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,2,42,39,40,41,43,44,45,46,47,48,49,50,51,15,16,52,38 };
            var list = new List<MachineMappingEntry>();
            for (int i = 1; i < map.Length; i++)
                list.Add(new MachineMappingEntry { PlcIndex = i, MachineId = $"Mak{map[i]}" });
            return list;
        }
    }
}
