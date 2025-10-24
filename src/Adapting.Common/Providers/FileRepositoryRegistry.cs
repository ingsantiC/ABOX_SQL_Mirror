namespace Adapting.Common.Providers
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;

    /// <summary>
    /// Clase estática usada para recopilar todos los repositorios de ficheros a registrar más tarde por
    /// la clase cref="Adapting.Core.Web.Registrars.FileRepositoryRegistrar".
    /// </summary>
    public static class FileRepositoryRegistry
    {
        private readonly static IDictionary<string, string[]> fileRepositories = new Dictionary<string, string[]>();

        /// <summary>
        /// Añade una configuración de repositorio.
        /// </summary>
        /// <param name="name">El nombre identificador del repositorio.</param>
        /// <param name="relativePath">La ruta relativa del repositorio.</param>
        public static void AddRepository(string name, string relativePath)
        {
            AddRepository(name, relativePath, string.Empty);
        }

        /// <summary>
        /// Añade una configuración de repositorio.
        /// </summary>
        /// <param name="name">El nombre identificador del repositorio.</param>
        /// <param name="relativePath">La ruta relativa del repositorio.</param>
        /// <param name="folderStructs">Estructura de capeta al guardar FileRepository.FolderStructByXXX</param>
        public static void AddRepository(string name, string relativePath, string folderStructs)
        {
            if (!fileRepositories.ContainsKey(name))
            {
                fileRepositories.Add(name, new[] { relativePath, folderStructs });
            }
        }

        /// <summary>
        /// Obtiene la colección de repositorios registrados en un diccionario que se usará para crear
        /// los repositorios en see cref="Adapting.Core.Web.Registrars.FileRepositoryRegistrar" />.
        /// </summary>
        /// <value>The file repositories.</value>
        public static IDictionary<string, string[]> FileRepositories
        {
            get { return fileRepositories; }
        }

        /// <summary>
        /// Obtiene la ruta de un repositorio registrado relativa al repositorio.
        /// </summary>
        /// <param name="name">El nombre del repositorio.</param>
        /// <returns>La ruta física relativa base del repositorio.</returns>
        public static string GetRepositoryPath(string name)
        {
            if (fileRepositories.ContainsKey(name))
            {
                var relPath = fileRepositories[name];

                var uncPath = ConfigurationManager.AppSettings["UNCDataPath"];

                if (!string.IsNullOrEmpty(uncPath))
                {
                    return relPath[0];
                }

                var dataPath = ConfigurationManager.AppSettings["dataPath"];

                if (dataPath == null)
                {
                    return string.Empty;
                }

                var rootPath = Path.Combine(dataPath.TrimStart('~').Replace('/', '\\'), relPath[0]);

                return rootPath;
            }

            throw new ArgumentOutOfRangeException(nameof(name), "No existe ningún repositorio registrado con esa clave");
        }

        /// <summary>
        /// Obtiene la ruta de un repositorio absoluta en el sistema de ficheros.
        /// </summary>
        /// <param name="name">El nombre del repositorio.</param>
        /// <returns>La ruta física completa de la base del repositorio.</returns>
        public static string GetFullRepositoryPath(string name)
        {
            var relativePath = GetRepositoryPath(name);

            var uncPath = ConfigurationManager.AppSettings["UNCDataPath"];

            if (!string.IsNullOrEmpty(uncPath))
            {
                if (!uncPath.EndsWith("\\"))
                {
                    uncPath += "\\";
                }

                return Path.Combine(uncPath, relativePath);
            }

            var rootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath.TrimStart('\\'));

            return rootPath;
        }
    }
}
