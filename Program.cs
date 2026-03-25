using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using PlcReader.Forms;
using PlcReader.Models;

namespace PlcReader
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // Load configuration
            string settingsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

            // Ensure appsettings.json exists; if not, copy from app directory
            if (!File.Exists(settingsFilePath))
            {
                string sourceSettings = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(sourceSettings))
                {
                    File.Copy(sourceSettings, settingsFilePath);
                }
            }

            AppSettings appSettings;

            try
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                    .Build();

                // Read the raw JSON and deserialize with Newtonsoft for full fidelity
                string json = File.ReadAllText(settingsFilePath);
                appSettings = JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ayarlar dosyasi yuklenemedi:\n{ex.Message}\n\nVarsayilan ayarlar kullanilacak.",
                    "Yapilandirma Hatasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                appSettings = new AppSettings();
            }

            Application.Run(new MainForm(appSettings, settingsFilePath));
        }
    }
}
