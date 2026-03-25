namespace PlcReader.Models
{
    public class AppSettings
    {
        public PlcSettings Plc { get; set; } = new PlcSettings();
        public ApiSettings Api { get; set; } = new ApiSettings();
        public ShiftSettings Shift { get; set; } = new ShiftSettings();
        public List<MachineMappingEntry> MachineMapping { get; set; } = new List<MachineMappingEntry>();
        public GeneralSettings General { get; set; } = new GeneralSettings();
    }

    public class PlcSettings
    {
        public string IpAddress { get; set; } = "10.10.0.1";
        public int Port { get; set; } = 502;
        public int ConnectionInterval { get; set; } = 3000;
        public int RefreshInterval { get; set; } = 3000;
        public int StartRegister { get; set; } = 0;
        public int RegisterCount { get; set; } = 104;
        public int MachineCount { get; set; } = 52;
        public int RpmCap { get; set; } = 30;
        public int InvalidRpmThreshold { get; set; } = 33;
    }

    public class ApiSettings
    {
        public string Url { get; set; } = "https://localhost:5000/api/data/push";
        public string BatchUrl { get; set; } = "https://localhost:5000/api/data/push-batch";
        public string ApiKey { get; set; } = "";
        public string FactoryId { get; set; } = "factory-01";
        public int TimeoutMs { get; set; } = 2000;
    }

    public class ShiftSettings
    {
        public string Shift1Start { get; set; } = "08:00";
        public string Shift2Start { get; set; } = "15:00";
        public string Shift3Start { get; set; } = "23:00";
        public List<string> TurnResetTimes { get; set; } = new List<string> { "08:05", "15:05", "23:05" };
        public bool TurnResetEnabled { get; set; } = true;
    }

    public class MachineMappingEntry
    {
        public int PlcIndex { get; set; }
        public string MachineId { get; set; } = "";
    }

    public class GeneralSettings
    {
        public bool StartWithWindows { get; set; } = false;
        public bool StartMinimized { get; set; } = false;
        public string LogPath { get; set; } = "logs";
        public int LogRetentionDays { get; set; } = 30;
    }
}
