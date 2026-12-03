namespace UniversityRoomBookingSystem.Services
{
    public class Logger
    {
        private readonly string logFolder =
            Path.Combine(AppContext.BaseDirectory, "Logs");

        public Logger()
        {
            Directory.CreateDirectory(logFolder);
        }

        public void Log(string message)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} INFO: {message}";
            File.AppendAllText(Path.Combine(logFolder, "system.log"), line + Environment.NewLine);
        }

        public void LogError(string message, Exception exception)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} ERROR: {message} {exception}";
            File.AppendAllText(Path.Combine(logFolder, "system.log"), line + Environment.NewLine);
        }
    }
}
