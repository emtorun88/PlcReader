using System.Text;
using Newtonsoft.Json;
using PlcReader.Models;

namespace PlcReader.Services
{
    public class QueuedData
    {
        public int Id { get; set; }
        public string Json { get; set; } = "";
    }

    public class ApiSenderService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly ApiSettings _settings;
        private bool _disposed;

        public bool LastSendSuccess { get; private set; }
        public DateTime? LastSendTime { get; private set; }

        public ApiSenderService(ApiSettings settings)
        {
            _settings = settings;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromMilliseconds(settings.TimeoutMs)
            };
        }

        /// <summary>
        /// Send machine data to the API endpoint.
        /// Returns true if the request was successful.
        /// </summary>
        public async Task<bool> SendAsync(MachineData[] machines, string factoryId, string apiKey, bool plcConnected)
        {
            try
            {
                var payload = BuildPayload(machines, factoryId, apiKey, plcConnected);
                string json = JsonConvert.SerializeObject(payload);

                var request = new HttpRequestMessage(HttpMethod.Post, _settings.Url);
                request.Headers.Add("X-API-Key", apiKey);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);

                LastSendSuccess = response.IsSuccessStatusCode;
                LastSendTime = DateTime.Now;

                return response.IsSuccessStatusCode;
            }
            catch
            {
                LastSendSuccess = false;
                return false;
            }
        }

        /// <summary>
        /// Send a batch of queued data entries to the batch API endpoint.
        /// Returns true if the request was successful.
        /// </summary>
        public async Task<bool> SendBatchAsync(List<QueuedData> queuedItems)
        {
            try
            {
                var batchPayload = new List<object>();
                foreach (var item in queuedItems)
                {
                    var parsed = JsonConvert.DeserializeObject(item.Json);
                    if (parsed != null)
                        batchPayload.Add(parsed);
                }

                string json = JsonConvert.SerializeObject(batchPayload);

                var request = new HttpRequestMessage(HttpMethod.Post, _settings.BatchUrl);
                request.Headers.Add("X-API-Key", _settings.ApiKey);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(request);

                LastSendSuccess = response.IsSuccessStatusCode;
                LastSendTime = DateTime.Now;

                return response.IsSuccessStatusCode;
            }
            catch
            {
                LastSendSuccess = false;
                return false;
            }
        }

        /// <summary>
        /// Build the JSON payload object for sending machine data.
        /// </summary>
        public string BuildPayloadJson(MachineData[] machines, string factoryId, string apiKey, bool plcConnected)
        {
            var payload = BuildPayload(machines, factoryId, apiKey, plcConnected);
            return JsonConvert.SerializeObject(payload);
        }

        private object BuildPayload(MachineData[] machines, string factoryId, string apiKey, bool plcConnected)
        {
            // Timestamp with Turkey timezone offset +03:00
            var now = DateTimeOffset.Now;
            var turkeyOffset = new TimeSpan(3, 0, 0);
            var turkeyTime = now.ToOffset(turkeyOffset);

            var machineList = new List<object>();
            foreach (var m in machines)
            {
                machineList.Add(new
                {
                    id = m.Id,
                    rpm = m.Rpm,
                    turn = m.Turn
                });
            }

            return new
            {
                apiKey = apiKey,
                factoryId = factoryId,
                timestamp = turkeyTime.ToString("yyyy-MM-ddTHH:mm:ss.fffzzz"),
                plcConnected = plcConnected,
                machines = machineList
            };
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient.Dispose();
                _disposed = true;
            }
        }
    }
}
