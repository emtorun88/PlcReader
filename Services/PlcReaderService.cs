using System.Net.Sockets;
using Modbus.Device;
using PlcReader.Models;

namespace PlcReader.Services
{
    public class PlcDataReadEventArgs : EventArgs
    {
        public MachineData[] Machines { get; set; } = Array.Empty<MachineData>();
    }

    public class PlcReaderService : IDisposable
    {
        private readonly PlcSettings _settings;
        private readonly MachineMapperService _mapper;
        private TcpClient? _tcpClient;
        private ModbusIpMaster? _master;
        private bool _disposed;

        public bool IsConnected => _tcpClient != null && _tcpClient.Connected;

        public event EventHandler<PlcDataReadEventArgs>? OnDataRead;
        public event EventHandler<string>? OnError;
        public event EventHandler<bool>? OnConnectionChanged;

        public PlcReaderService(PlcSettings settings, MachineMapperService mapper)
        {
            _settings = settings;
            _mapper = mapper;
        }

        /// <summary>
        /// Connect to the PLC via Modbus TCP.
        /// </summary>
        public bool Connect()
        {
            try
            {
                Disconnect();

                _tcpClient = new TcpClient();
                _tcpClient.ReceiveTimeout = _settings.ConnectionInterval;
                _tcpClient.SendTimeout = _settings.ConnectionInterval;
                _tcpClient.Connect(_settings.IpAddress, _settings.Port);

                _master = ModbusIpMaster.CreateIp(_tcpClient);

                OnConnectionChanged?.Invoke(this, true);
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"PLC baglanti hatasi: {ex.Message}");
                OnConnectionChanged?.Invoke(this, false);
                return false;
            }
        }

        /// <summary>
        /// Disconnect from the PLC.
        /// </summary>
        public void Disconnect()
        {
            try
            {
                _master?.Dispose();
                _master = null;

                if (_tcpClient != null)
                {
                    if (_tcpClient.Connected)
                        _tcpClient.Close();
                    _tcpClient.Dispose();
                    _tcpClient = null;
                }

                OnConnectionChanged?.Invoke(this, false);
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"PLC baglanti kesme hatasi: {ex.Message}");
            }
        }

        /// <summary>
        /// Read all holding registers from the PLC and parse into MachineData array.
        /// First 52 registers = RPM, next 52 registers = Turn.
        /// </summary>
        public MachineData[]? ReadData()
        {
            if (_master == null || !IsConnected)
            {
                OnError?.Invoke(this, "PLC bagli degil, veri okunamiyor.");
                return null;
            }

            try
            {
                ushort[] registers = _master.ReadHoldingRegisters(
                    (ushort)_settings.StartRegister,
                    (ushort)_settings.RegisterCount);

                var machines = new MachineData[_settings.MachineCount];

                for (int i = 0; i < _settings.MachineCount; i++)
                {
                    int plcIndex = i + 1; // PLC index is 1-based
                    int machineNumericId = _mapper.GetMachineNumericId(plcIndex);

                    int rawRpm = registers[i];
                    int turn = registers[i + _settings.MachineCount];

                    // RPM validation: values above invalidRpmThreshold are invalid
                    int rpm;
                    if (rawRpm > _settings.InvalidRpmThreshold)
                    {
                        rpm = 0;
                    }
                    else if (rawRpm > _settings.RpmCap)
                    {
                        rpm = _settings.RpmCap;
                    }
                    else
                    {
                        rpm = rawRpm;
                    }

                    machines[i] = new MachineData
                    {
                        Id = machineNumericId,
                        Rpm = rpm,
                        Turn = turn
                    };
                }

                OnDataRead?.Invoke(this, new PlcDataReadEventArgs { Machines = machines });
                return machines;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"PLC veri okuma hatasi: {ex.Message}");
                Disconnect();
                return null;
            }
        }

        /// <summary>
        /// Reset turn counters on the PLC by writing zeros to turn registers (52-103).
        /// </summary>
        public bool ResetTurnCounters()
        {
            if (_master == null || !IsConnected)
            {
                OnError?.Invoke(this, "PLC bagli degil, tur sifirlama yapilamiyor.");
                return false;
            }

            try
            {
                ushort startAddress = (ushort)(_settings.StartRegister + _settings.MachineCount);
                ushort[] zeros = new ushort[_settings.MachineCount];
                _master.WriteMultipleRegisters(startAddress, zeros);
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"Tur sifirlama hatasi: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                Disconnect();
                _disposed = true;
            }
        }
    }
}
