namespace Adapting.Common.Util
{
    using System;
    using System.IO;
    using System.Reflection;

    /// <summary>
    /// Conjunto de utilidades para obtener información de ensamblados
    /// </summary>
    public static class AssemblyUtils
    {
        /// <summary>
        /// Obtiene la versión de un <see cref="Assembly">Assembly</see>.
        /// </summary>
        /// <param name="assembly">El ensamblado.</param>
        /// <returns>Número de versión del ensamblado.</returns>
        public static string GetAssemblyVersion(Assembly assembly)
        {
            var version = assembly.GetName().Version.ToString();

            return version;
        }

        /// <summary>
        /// Obtiene la fecha de compilación de un ensamblado.
        /// </summary>
        /// <param name="assembly">El ensamblado.</param>
        /// <returns>Fecha de compilación.</returns>
        public static DateTime GetBuildDate(Assembly assembly)
        {
            return RetrieveLinkerTimestamp(assembly.Location);
        }

        /// <summary>
        /// Sacada de la versión VB.NET en: http://dotnetdev.org/determine-net-assembly-build-date
        /// </summary>
        /// <param name="filePath">Ruta del fichero DLL a conocer su fecha.</param>
        /// <returns>La fecha en que se compiló el fichero.</returns>
        private static DateTime RetrieveLinkerTimestamp(string filePath)
        {
            const int headerOffset = 60;
            const int linkerTimestampOffset = 8;

            var b = new byte[2048];

            Stream s = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            s.Read(b, 0, 2048);
            s.Close();

            var i = BitConverter.ToInt32(b, headerOffset);
            var secondsSince1970 = BitConverter.ToInt32(b, (i + linkerTimestampOffset));

            var dt = new DateTime(1970, 1, 1, 0, 0, 0);

            dt = dt.AddSeconds(secondsSince1970);
            dt = dt + TimeZone.CurrentTimeZone.GetUtcOffset(dt);

            return dt;
        }
    }
}
