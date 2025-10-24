namespace AboxFormsSetup
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Windows.Forms;

    public static class SetupFileExtensions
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
                MessageBox.Show(string.Format("No se puede crear el directorio {0}:\n\n {1}.", destFolder, ex.Message), "Permiso de acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            var files = Directory.GetFiles(sourceFolder);

            foreach (var file in files)
            {
                if (string.IsNullOrEmpty(file)) continue;

                var destFile = Path.Combine(destFolder, Path.GetFileName(file));

                if (File.Exists(destFile))
                {
                    try
                    {
                        File.Delete(destFile);
                    }
                    catch (IOException ex)
                    {
                        MessageBox.Show(string.Format("No se puede borrar el fichero {0}:\n\n {1}", destFile, ex.Message), "Error al copiar ficheros", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        MessageBox.Show(string.Format("No se puede borrar el fichero {0}:\n\n {1}. Permiso denegado.", destFile, ex.Message), "Error al copiar ficheros", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                File.Copy(file, destFile);
            }

            var folders = Directory.GetDirectories(sourceFolder);

            return folders.All(folder => CopyFolder(folder, Path.Combine(destFolder, Path.GetFileName(folder))));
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
                    MessageBox.Show(string.Format("No se puede borrar la carpeta {0}:\n\n {1}", destFolder, ex.Message), "Error al copiar ficheros", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }
    }
}
