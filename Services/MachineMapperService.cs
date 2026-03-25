using PlcReader.Models;

namespace PlcReader.Services
{
    public class MachineMapperService
    {
        private readonly Dictionary<int, string> _mapping = new Dictionary<int, string>();

        public MachineMapperService(List<MachineMappingEntry> mappings)
        {
            foreach (var entry in mappings)
            {
                _mapping[entry.PlcIndex] = entry.MachineId;
            }
        }

        /// <summary>
        /// Returns the physical machine ID string for a given PLC index.
        /// Returns empty string if no mapping found.
        /// </summary>
        public string GetMachineId(int plcIndex)
        {
            if (_mapping.TryGetValue(plcIndex, out var machineId))
            {
                return machineId;
            }
            return string.Empty;
        }

        /// <summary>
        /// Returns the numeric portion of the machine ID for a given PLC index.
        /// E.g., "Mak3" returns 3. Returns -1 if not found.
        /// </summary>
        public int GetMachineNumericId(int plcIndex)
        {
            var machineId = GetMachineId(plcIndex);
            if (string.IsNullOrEmpty(machineId))
                return -1;

            var numericPart = machineId.Replace("Mak", "");
            if (int.TryParse(numericPart, out var id))
                return id;

            return -1;
        }

        /// <summary>
        /// Returns true if a mapping exists for the given PLC index.
        /// </summary>
        public bool HasMapping(int plcIndex)
        {
            return _mapping.ContainsKey(plcIndex);
        }

        /// <summary>
        /// Returns the total number of configured mappings.
        /// </summary>
        public int MappingCount => _mapping.Count;
    }
}
