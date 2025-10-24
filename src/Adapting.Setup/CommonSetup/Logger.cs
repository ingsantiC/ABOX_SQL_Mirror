namespace CommonSetup
{
    using System;
    using System.IO;
    using Services;

    public static class Logger
    {
        public static string LogName = "update.log";

        public static readonly string LogPath = Path.Combine(ConfigurationSettings.GetValue(UpdaterArguments.AboxPath.ToString()), LogName);

        public static void Write(string text)
        {
            using (var writer = GetWriter())
            {
                writer.WriteLine(string.Format("{0}\t{1}", DateTime.Now, text));
            }
        }

        public static void Write(string text, string type)
        {
            using (var writer = GetWriter())
            {
                writer.WriteLine(string.Format("{0}\t{1}\t[{2}]", DateTime.Now, text, type));
            }
        }

        private static StreamWriter GetWriter()
        {
            return File.Exists(LogPath) ? File.AppendText(LogPath) : new StreamWriter(LogPath);
        }

    }
}
