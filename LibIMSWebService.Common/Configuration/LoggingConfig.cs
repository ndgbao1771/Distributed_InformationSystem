namespace LibIMSWebService.Common.Configuration
{
    public class LoggingConfig
    {
        public string LogLevel { get; set; } = "Information";
        public string LogPath { get; set; } = "logs/app-.log";
        public bool EnableConsoleLogging { get; set; } = true;
        public bool EnableFileLogging { get; set; } = true;
        public int RetainedFileCountLimit { get; set; } = 31;
    }
}