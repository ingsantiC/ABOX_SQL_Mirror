namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using Castle.Core.Internal;
    using Microsoft.Practices.ServiceLocation;

    /// <summary>
    /// Representa un repositorio de ficheros
    /// </summary>
    public class FileRepository
    {
        public static string DataRepository = "Data";
        public static string CustomFileRepository = "CustomFiles";
        public static string TempRepository = "Temp";
        public static string RecordRepository = "RecordFiles";
        public static string ImageTypeRepository = "ImageTypes";
        public static string CoverCaseFolderRepository = "CoverCaseFolder";
        public static string ImportRepository = "ImportFiles";

        //Folder structs
        public static string FolderStructByDate = "YYYY/MM/DD";

        private string folderStruct = string.Empty;

        public IRepositoryService repositoryService { get; set; }

        private IRepositoryService RepositoryService
        {
            get
            {
                return repositoryService ?? (repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());
            }
        }

        public string FolderStruct
        {
            get { return folderStruct; }
            set { folderStruct = value == FolderStructByDate ? value : string.Empty; }
        }

        private string rootPath;

        public bool IsUnc { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del repositorio
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Obtiene o establece la ruta física donde se encuenta el fichero
        /// </summary>
        public string RootPath
        {
            get
            {
                return rootPath;
            }
            private set
            {
                this.rootPath = value;

                if (!this.rootPath.EndsWith("\\", StringComparison.Ordinal))
                {
                    this.rootPath += "\\";
                }
            }
        }

        /// <summary>
        /// Configuración específica para el repositorio
        /// </summary>
        public string Configuration { get; private set; }

        public FileRepository(string name, string rootPath, string folderStruct, bool isUnc)
            : this(name, rootPath, string.Empty)
        {
            this.IsUnc = isUnc;
            this.FolderStruct = folderStruct;
        }

        public FileRepository(string name, string rootPath)
            : this(name, rootPath, string.Empty)
        {
        }

        public FileRepository(string name, string rootPath, string configuration)
        {
            this.Name = name;

            this.RootPath = rootPath;
            this.Configuration = configuration;
        }

        /// <summary>
        /// Obtiene el contenido que se encuenta en la ruta pasada como parámetro
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public virtual Stream GetContent(string path)
        {
            var ruta =this.  GetFullPath(path);
            if (!System.IO.File.Exists(ruta ))
            {
                return null;
            }
            try
            {
                var reader = new StreamReader(ruta );
                var byteResult = reader.BaseStream;
                return byteResult;
            }
            catch (IOException)
            {
                return null;
            }
        }
        public bool ExistFile(string path)
        {
            using (Stream file = this.GetContent(path))
            {

                if (file != null)
                {
                    return true;
                }
                else
                    return false;
            }
        }
        public string GetFullPath(string path)
        {
            return Path.Combine(this.rootPath, path);
        }

        public bool RemoveContent(string path)
        {
            try
            {
                if (System.IO.File.Exists(Path.Combine(this.RootPath, path)))
                {
                    System.IO.File.Delete(Path.Combine(this.RootPath, path));

                    return true;
                }

                return false;
            }
            catch(Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Almacena el contenido en disco
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="name"></param>
        /// <param name="path"></param>
        [Obsolete("Utilizar la otra función con el mismo nombre")]
        public void SaveContent(Stream stream, string name, string path)
        {
            if (!Directory.Exists(this.RootPath + path))
            {
                Directory.CreateDirectory(this.RootPath + path);
            }

            var buffer = new byte[stream.Length];

            stream.Read(buffer, 0, buffer.Length);

            System.IO.File.WriteAllBytes(this.RootPath + path + "/" + name, buffer);
        }

        public void SaveContent(Stream stream, File file)
        {
            CreatePathFile(file);

            var buffer = new byte[stream.Length];

            stream.Read(buffer, 0, buffer.Length);

            var filePath = Path.Combine(this.RootPath, file.Path);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            System.IO.File.WriteAllBytes(filePath, buffer);
        }
        /// <summary>
        /// Mover el fichero a otro repositorio
        /// </summary>
        /// <param name="file"></param>
        public void MoveContent(File file)
        {        
            if (string.IsNullOrEmpty(file.RepositoryName))
                throw new ArgumentException("El RepositoryName del File no puede ser nulo.", nameof(file));

            var sourceRepositoryName = file.RepositoryName;
            string sourcePath = Path.Combine(RepositoryService.GetRepository(sourceRepositoryName).RootPath, file?.Path ?? string.Empty);

            if (!System.IO.File.Exists(sourcePath)) throw new ArgumentException("El archivo no existe en el repositorio.", nameof(file));

            CreatePathFile(file);

            string destinationPath = Path.Combine(this.RootPath, file?.Path ?? string.Empty);

            try
            {
                // Move the file.
                System.IO.File.Move(sourcePath, destinationPath);
            }
            catch (ArgumentException e)
            {
                e.Data.Add("UserMessage", string.Format("Ha ocurrido un error al mover de {0} a {1}", sourceRepositoryName, file.RepositoryName));
                throw e;
            }
        }

        private void CreatePathFile(File file)
        {
            if (string.IsNullOrEmpty(file.Path))
            {
                throw new ArgumentException("El Path del File no puede ser nulo.", nameof(file));
            }

            // Protección de paths demasiado largos (max 260 con ruta, así que lo dejamos en 128 caracteres)
            var tempName = Path.GetFileName(file.Path);

            if (!string.IsNullOrEmpty(tempName) && tempName.Length > 128) // Lo dejamos en 128 por si acaso
            {
                var fileExt = Path.GetExtension(tempName);
                var fileName = Path.GetFileNameWithoutExtension(tempName);

                if (!string.IsNullOrEmpty(fileExt) && !string.IsNullOrEmpty(fileName))
                {
                    fileName = fileName.Substring(0, 128 - fileExt.Length);

                    tempName = fileName + fileExt;
                }
            }

            var folders = "";

            if (this.FolderStruct == FolderStructByDate)
            {
                var year = DateTime.Now.ToUniversalTime().Year.ToString("0000");
                var month = DateTime.Now.ToUniversalTime().Month.ToString("00");
                var day = DateTime.Now.ToUniversalTime().Day.ToString("00");
                folders = string.Format("{0}\\{1}\\{2}\\", year, month, day);
            }

            if (!folders.IsNullOrEmpty())
            {
                tempName = folders + tempName;
            }

            if (tempName != null)
            {
                file.Path = Path.Combine(GetPathWithoutFile(file.Path), tempName);
            }

            // Se pone el del repositorio actual para poder luego encontrarlo
            file.RepositoryName = this.Name;

            string pathWithoutFileName = GetPathWithoutFile(file.Path);

            if (!Directory.Exists(Path.Combine(this.RootPath, pathWithoutFileName)))
            {
                Directory.CreateDirectory(Path.Combine(this.RootPath, pathWithoutFileName));
            }
        }

        /// <summary>
        /// Comprueba si el repositorio actual puede escribir un fichero de prueba en disco
        /// </summary>
        /// <returns></returns>
        public KeyValuePair<bool, string> CheckRepositoryPermissions()
        {
            var file = new File { Name = "test", Path = "Test.txt", MimeType = "text/plain" };

            Stream stream = new MemoryStream(Encoding.Default.GetBytes("Test String"));

            try
            {
                this.SaveContent(stream, file);

                this.RemoveContent("Test.txt");

                return new KeyValuePair<bool, string>(true, string.Empty);
            }
            catch (ArgumentException ex)
            {
                return new KeyValuePair<bool, string>(false, ex.Message);
            }
        }

        /// <summary>
        /// Obtiene el tamaño en disco de todos los ficheros del repositorio
        /// </summary>
        /// <returns></returns>
        public long RepositorySize()
        {
            if (Directory.Exists(rootPath))
            {
                var fileInfos = new DirectoryInfo(rootPath).GetFiles("*.*", SearchOption.AllDirectories);

                return fileInfos.Sum(fileInfo => fileInfo.Length);
            }

            return 0;
        }

        private static string GetPathWithoutFile(string path)
        {
            var fileName = Path.GetFileName(path);

            return path.Substring(0, path.Length - fileName.Length);
        }
    }
}