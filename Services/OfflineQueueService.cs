using Microsoft.Data.Sqlite;

namespace PlcReader.Services
{
    public class OfflineQueueService : IDisposable
    {
        private readonly string _connectionString;
        private bool _disposed;

        public OfflineQueueService()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "offline_queue.db");
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        public OfflineQueueService(string dbPath)
        {
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS queue (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    json TEXT NOT NULL,
                    created_at TEXT NOT NULL DEFAULT (datetime('now', 'localtime'))
                )";
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Add a JSON payload to the offline queue.
        /// </summary>
        public void Enqueue(string json)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO queue (json, created_at) VALUES (@json, @created_at)";
            command.Parameters.AddWithValue("@json", json);
            command.Parameters.AddWithValue("@created_at", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Get the oldest N entries from the queue.
        /// </summary>
        public List<QueuedData> Dequeue(int count)
        {
            var result = new List<QueuedData>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, json FROM queue ORDER BY id ASC LIMIT @count";
            command.Parameters.AddWithValue("@count", count);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                result.Add(new QueuedData
                {
                    Id = reader.GetInt32(0),
                    Json = reader.GetString(1)
                });
            }

            return result;
        }

        /// <summary>
        /// Remove entries by their IDs after successful send.
        /// </summary>
        public void Remove(List<int> ids)
        {
            if (ids.Count == 0) return;

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Build parameterized IN clause
            var paramNames = new List<string>();
            for (int i = 0; i < ids.Count; i++)
            {
                paramNames.Add($"@id{i}");
            }

            using var command = connection.CreateCommand();
            command.CommandText = $"DELETE FROM queue WHERE id IN ({string.Join(",", paramNames)})";

            for (int i = 0; i < ids.Count; i++)
            {
                command.Parameters.AddWithValue($"@id{i}", ids[i]);
            }

            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Get the number of entries currently in the queue.
        /// </summary>
        public int Count
        {
            get
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM queue";
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
            }
        }
    }
}
