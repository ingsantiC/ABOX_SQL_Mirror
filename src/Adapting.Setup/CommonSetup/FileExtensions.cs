namespace CommonSetup
{
    using System;
    using System.Linq;
    using System.IO;

    public static class FileExtensions
    {
        /// <summary>
        /// Copia la carpeta y todo su contenido a la ruta especificada (No se puede utilizar Directory.Move si el drive es diferente)
        /// </summary>
        /// <param name="sourceFolder"></param>
        /// <param name="destFolder"></param>
        static public bool CopyFolder(string sourceFolder, string destFolder)
        {
            if (!DeleteFolder(destFolder)) return false;

            try
            {
                Directory.CreateDirectory(destFolder);
            }
            catch (UnauthorizedAccessException ex)
            {
                Logger.Write(string.Format("No se puede crear el directorio {0}:\n\n {1}.", destFolder, ex.Message));                
                return false;
            }

            var files = Directory.GetFiles(sourceFolder);

            foreach (var file in files)
            {
                if (string.IsNullOrEmpty(file)) continue;

                var destFile = Path.Combine(destFolder, Path.GetFileName(file));

                if (File.Exists(destFile))
                {
                    if (!DeleteFile(destFile)) return false;
                }

                File.Copy(file, destFile);
            }

            var folders = Directory.GetDirectories(sourceFolder);

            return folders.All(folder => CopyFolder(folder, Path.Combine(destFolder, Path.GetFileName(folder))));
        }

        public static bool DeleteFile(string destFile)
        {
            try
            {
                File.Delete(destFile);
            }
            catch (IOException ex)
            {
                Logger.Write(string.Format("No se puede borrar el fichero {0}:\n\n {1}", destFile, ex.Message));                
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                Logger.Write(string.Format("No se puede borrar el fichero {0}:\n\n {1}. Permiso denegado.", destFile, ex.Message));                
                return false;
            }

            return true;
        }

        public static bool DeleteFolder(string destFolder)
        {
            if (Directory.Exists(destFolder))
            {
                try
                {
                    Directory.Delete(destFolder, true);
                }
                catch (IOException ex)
                {
                    Logger.Write(string.Format("No se puede borrar la carpeta {0}:\n\n {1}", destFolder, ex.Message));                    
                    return false;
                }
                catch (UnauthorizedAccessException ex)
                {
                    Logger.Write(string.Format("No se tiene permiso de acceso para borrar la carpeta {0}:\n\n {1}", destFolder, ex.Message));
                    return false;
                }
            }
            return true;
        }
    }
}

