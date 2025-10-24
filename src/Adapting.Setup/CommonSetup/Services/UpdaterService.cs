namespace CommonSetup.Services
{
    using System;
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using System.Xml.Schema;
    using System.Xml.XPath;
    using CommonSetup;
    using CommonSetup.Services;

    using Helpers;

    using SharpSvn;

    public static class UpdaterService
    {
        /// <summary>
        /// Ruta donde estan los ficheros del actualizador
        /// </summary>
        public static string UpdaterPath
        {
            get { return ConfigurationSettings.GetValue(UpdaterArguments.UpdaterPath.ToString()); }
        }

        /// <summary>
        /// Ruta donde está el Abox a actualizar
        /// </summary>
        public static string AboxPath
        {
            get { return ConfigurationSettings.GetValue(UpdaterArguments.AboxPath.ToString()); }
        }

        /// <summary>
        /// Indica el tipo de actualización (de un proyecto o de una instalación)
        /// </summary>
        public static string AboxUpdaterType
        {
            get { return ConfigurationSettings.GetValue(UpdaterArguments.UpdaterType.ToString()); }
        }       

        /// <summary>
        /// Contiene todos los ficheros que se han actualizado y el implantador debe hacer un merge para actualizar los cambios
        /// </summary>
        public static List<string> CustomizedFilesToMerge { get; private set; }

        /// <summary>
        /// Contiene los plugins de extensiones que el usuario tendrá que volver a insertar en bin y recomplilar
        /// </summary>
        public static List<string> ExtensionPluginsToRecompile { get; private set; }

        /// <summary>
        /// Contiene todos los ficheros que han cambiado en Themes
        /// </summary>
        public static List<string> ThemeModifications { get; private set; }

        /// <summary>
        /// Contiene la información de la versión de abox antes de actualizarse
        /// </summary>
        public static FileVersionInfo VersionBeforeUpdate { get; set; }

        /// <summary>
        /// Indica si hay algún fichero q no se ha actualizado en el repositorio svn
        /// </summary>
        private static bool IsAnyFileNotUpdatedInSvn { get; set; }

        /// <summary>
        /// Reemplaza las dlls
        /// </summary>
        /// <returns></returns>
        public static bool UpdateDlls()
        {
            Logger.Write("Iniciando copiado de dlls.");

            var dllsSourcePath = Path.Combine(UpdaterPath, @"bin");

            if (AboxUpdaterType == UpdaterType.Installation.ToString())
            {
                // Copio las dlls a la carpeta htdocs\bin                
                var dllsTargetPath = Path.Combine(AboxPath, @"htdocs\bin");

                string[] dlls;

                try
                {
                    dlls = Directory.GetFiles(dllsSourcePath).Where(dll => !dll.EndsWith("Adapting.Core.TestHelpers.dll")).ToArray();
                }
                catch (DirectoryNotFoundException ex)
                {
                    // MessageBox.Show(string.Format("No se ha encontrado el directorio: {0}", dllsSourcePath), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.Write(ex.Message);

                    return false;
                }

                foreach (var dll in dlls)
                {
                    UpdateFile(dllsTargetPath, dll);
                }

                ManagePluginDlls(dllsTargetPath, "bin-plugins");
            }
            else
            {                
                // Copio las dlls de Adapting a la carpeta lib\abox
                var dllsTargetPath = Path.Combine(AboxPath, @"lib\abox");

                foreach (var dllPath in Directory.GetFiles(dllsSourcePath))
                {
                    var dllName = Path.GetFileName(dllPath);
                        
                    if (!string.IsNullOrEmpty(dllName) && dllName.StartsWith("Adapting.") && dllName != "Adapting.Web.dll")
                    {
                        UpdateFile(dllsTargetPath, dllPath);    
                    }                        
                }

                // Copio Adapting.Core.TestHelpers.dll que esta en otra ubicación por no ser una dependencia del proyecto web
                var dllTestHelperSourcePath = Path.Combine(UpdaterPath, @"lib\Adapting.Core.TestHelpers.dll");

                if (File.Exists(dllTestHelperSourcePath))
                {
                    UpdateFile(dllsTargetPath, dllTestHelperSourcePath);    
                }                
            }
            
            Logger.Write("Fin de copiado de dlls");

            return true;
        }

        /// <summary>
        /// Si hay dlls de plugins (su versión será diferente a las dlls de abox recién actualizadas)        
        /// Si es una instalación: se mueven a una carpeta bin-plugins y se indican en el readme        
        /// </summary>
        /// <param name="dlls">Dlls a validar</param>
        /// <param name="targetFolder">Carpeta donde se depositarán</param>        
        internal static bool ManagePluginDlls(string dllsTargetPath, string targetFolder)
        {
            Logger.Write("Comprobando si existen dlls de extensiones de abox...");

            string[] dlls;

            try
            {
                dlls = Directory.GetFiles(dllsTargetPath).ToArray();
            }
            catch (DirectoryNotFoundException ex)
            {                
                Logger.Write(ex.Message);

                return false;
            }

            var currentVersion = GetCurrentAboxVersion();

            var dllsToManage = new List<string>();

            var adaptingDlls = dlls.Where(
                x =>
                    {
                        var fileName = Path.GetFileName(x);
                        return fileName != null && fileName.StartsWith("Adapting.");
                    });

            foreach (var dll in adaptingDlls)
            {
                if (dll.EndsWith("Adapting.Web.dll") || dll.EndsWith("Adapting.Web.pdb") || dll.EndsWith("Adapting.Common.XmlRpc.dll"))
                {
                    continue;
                }

                var versionInfo = System.Diagnostics.FileVersionInfo.GetVersionInfo(dll);

                // Las dlls de los plugins son aquellas cuya versión es diferente de la versión a la que se va a actualizar abox
                if (versionInfo.FileMajorPart != currentVersion.FileMajorPart || versionInfo.FileMinorPart != currentVersion.FileMinorPart)
                {
                    dllsToManage.Add(dll);
                }
            }

            if (dllsToManage.Any())
            {
                Logger.Write(string.Format("Existen dlls de extensiones de abox, creando carpeta {0} para almacenarlos", targetFolder));

                var binPluginsPath = Path.Combine(AboxPath, @"htdocs\bin-plugins");

                try
                {
                    FileExtensions.DeleteFolder(binPluginsPath);
                    Directory.CreateDirectory(binPluginsPath);
                }
                catch (IOException ex)
                {
                    Logger.Write(string.Format("Error al crear el directorio para almacenar los plugins: {0}", ex));
                    
                    return false;
                }

                ExtensionPluginsToRecompile = new List<string>();

                foreach (var dll in dllsToManage)
                {
                    var dllName = Path.GetFileName(dll);
                    if (dllName != null)
                    {
                        var targetDll = Path.Combine(binPluginsPath, dllName);

                        try
                        {                            
                            File.Move(dll, targetDll);
                        }
                        catch (IOException ex)
                        {
                            Logger.Write(string.Format("Error al mover {0} a {1}: {2}", dll, targetDll, ex));

                            return false;
                        }
                                                
                        Logger.Write(string.Format("Movido plugin a {0}", targetDll));
                       
                        ExtensionPluginsToRecompile.Add(targetDll);
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Actualiza un fichero en el directorio indicado
        /// </summary>
        private static void UpdateFile(string targetDirectoryPath, string sourceFilePath)
        {
            var fileName = Path.GetFileName(sourceFilePath);

            if (string.IsNullOrEmpty(fileName)) return;

            var targetFilePath = Path.Combine(targetDirectoryPath, fileName);
            
            File.Copy(sourceFilePath, targetFilePath, true);
            
            Logger.Write(string.Format("Copiado fichero '{0}'", targetFilePath));
        }

        /// <summary>
        /// Actualiza el csproj para añadir o quitar los archivos al proyecto web
        /// </summary>
        /// <param name="action">Acción a realizar con el fichero</param>
        /// <param name="filePath">Ruta del fichero sobre el que realizar la acción</param>
        /// <param name="xmlCsproj">Fichero csproj del proyecto web donde hacer los cambios</param>
        /// <returns>True si no hay errores</returns>
        internal static bool ModifyCsprojEntry(FileActions action, string filePath, XmlDocument xmlCsproj)
        {
            var contentNode = FindContentNode(xmlCsproj, filePath);

            if (contentNode == null)
            {
                if (FileActions.Add == action)
                {
                    // Añado el nodo
                    var rootNode = xmlCsproj.DocumentElement;

                    if (rootNode == null) return false;
                    var manager = new XmlNamespaceManager(new NameTable());

                    manager.AddNamespace("x", "http://schemas.microsoft.com/developer/msbuild/2003");

                    var itemGroupNodes = rootNode.SelectNodes("//x:ItemGroup", manager);

                    if (itemGroupNodes == null) return false;

                    foreach (var itemGroup in itemGroupNodes)
                    {
                        var xmlNode = itemGroup as XmlNode;
                        if (xmlNode != null)
                        {
                            if (xmlNode.FirstChild.Name == "Content")
                            {
                                // Añado el nodo (si no existe ya)
                                XmlNode node = xmlCsproj.CreateNode(XmlNodeType.Element, "Content",
                                                              "http://schemas.microsoft.com/developer/msbuild/2003");

                                if (node.Attributes != null)
                                {
                                    var includeAttribute = xmlCsproj.CreateAttribute("Include");
                                    includeAttribute.Value = filePath;
                                    node.Attributes.Append(includeAttribute);
                                    Logger.Write(string.Format("Referenciado fichero {0} al proyecto web", filePath));
                                }

                                xmlNode.AppendChild(node);
                                return true;
                            }
                        }
                    }
                }
            }
            else
            {
                // Si la acción es añadir y ya existe no hago nada, la referencia ya está, con modificar el fichero físico queda actualizado

                if (FileActions.Delete == action)
                {
                    var parent = contentNode.ParentNode;

                    if (parent != null)
                    {
                        parent.RemoveChild(contentNode);
                        Logger.Write(string.Format("Desreferenciado fichero {0} del proyecto web", filePath));
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Busca un nodo en el xml proporcionado
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        internal static XmlNode FindContentNode(XmlDocument doc, string filePath)
        {
            foreach (var element in doc.GetElementsByTagName("Content"))
            {
                var node = element as XmlNode;
                if (node != null && node.Attributes != null)
                {
                    var includeAttribute = node.Attributes["Include"];
                    if (includeAttribute != null)
                    {
                        if (includeAttribute.Value == filePath)
                        {
                            return node;
                        }
                    }
                }
            }
            return null;
        }

        public static string GetConnectionString(string user, string password)
        {
            return GetConnectionString(user, password, string.Empty);
        }

        /// <summary>
        /// Obtiene la cadena de conexión con los parámetros indicados, la base de datos se conectará a la del proyecto abox a actualizar
        /// </summary>        
        public static string GetConnectionString(string user, string password, string dataBaseName)
        {
            var aboxconnectionString = GetConnectionString();            

            var serverName = string.Empty;
            var dataBase = "master";

            var connectionParams = aboxconnectionString.Split(';');

            foreach (var param in connectionParams)
            {
                if (param.ToLower().Contains("data source"))
                {
                    serverName = param.Split('=')[1];
                    continue;
                }

                if (string.IsNullOrEmpty(dataBaseName) && param.ToLower().Contains("initial catalog"))
                {
                    dataBaseName = param.Split('=')[1];
                    ConfigurationSettings.SetValue(UpdaterArguments.DataBaseName.ToString(), dataBaseName);
                }
            }                       

            if (!string.IsNullOrEmpty(dataBaseName))
            {
                dataBase = dataBaseName;
            }

            var adminConnectionString = string.Format(@"Server={0};uid={1};pwd={2};database={3}", serverName, user, password, dataBase);

            return adminConnectionString;
        }        

        /// <summary>
        /// Obtiene la cadena de conexión que utiliza el abox a actualizar
        /// </summary>
        /// <returns></returns>
        public static string GetConnectionString()
        {
            var hibernateConfigXmlPath = Path.Combine(AboxPath, @"htdocs\hibernate.cfg.xml");

            if (AboxUpdaterType == UpdaterType.Project.ToString())
            {
                hibernateConfigXmlPath = Path.Combine(AboxPath, @"src\Adapting.Web\hibernate.cfg.xml");
            }

            if (!File.Exists(hibernateConfigXmlPath))
            {
                Logger.Write(string.Format("No se encuentra hibernate.cfg.xml en esta ruta: {0}", hibernateConfigXmlPath));
                return string.Empty;
            }

            var xmlDoc = new XmlDocument();

            xmlDoc.Load(hibernateConfigXmlPath);

            var namespaces = new XmlNamespaceManager(xmlDoc.NameTable);
            namespaces.AddNamespace("ns", "urn:nhibernate-configuration-2.2");

            var connectionStringNode = xmlDoc.SelectSingleNode("/ns:hibernate-configuration/ns:session-factory/ns:property[@name='connection.connection_string']", namespaces);

            if (connectionStringNode == null)
            {
                Logger.Write("Error obteniendo la cadena de conexión del fichero hibernate.cfg.xml. No se encuentra el nodo 'connection_string'");
                return string.Empty;
            }

            return connectionStringNode.InnerText;
        }

        public static bool UpdateFiles(string xmlName)
        {
            IsAnyFileNotUpdatedInSvn = false;

            if (!IsValidUpdaterXml(xmlName))
            {
                return false;
            }

            VersionBeforeUpdate = GetCurrentAboxVersion();

            if (VersionBeforeUpdate == null)
            {
                Logger.Write("No se ha podido determinar la versión actual de abox");
                return false;
            }
            
            Logger.Write("Actualizando ficheros desde la versión " + VersionBeforeUpdate.FileVersion);            

            ThemeModifications = new List<string>();
            CustomizedFilesToMerge = new List<string>();

            var versionInfo = new VersionInfo(VersionBeforeUpdate.FileMajorPart, VersionBeforeUpdate.FileMinorPart, VersionBeforeUpdate.FileBuildPart);

            if (!UpdateFiles(xmlName, versionInfo))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Valida tanto la estructura como la información del xml
        /// </summary>
        /// <param name="xmlName"></param>
        /// <returns>True si es válido</returns>
        public static bool IsValidUpdaterXml(string xmlName)
        {
            var xmlPath = Path.Combine(UpdaterPath, xmlName);

            if (!File.Exists(xmlPath))
            {
                Logger.Write("No se encuentra el fichero xml del actualizador en la ruta: " + xmlPath);
                return false;
            }

            var xsdPath = Path.Combine(UpdaterPath, "aboxFilesUpdater.xsd");

            if (!File.Exists(xsdPath))
            {
                Logger.Write("No se encuentra el fichero xsd del actualizador en la ruta: " + xsdPath);
                return false;
            }

            // Valido estructura del xml a partir del xsd
            var xmlFileStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read);

            var xsdFileStream = new FileStream(xsdPath, FileMode.Open, FileAccess.Read);

            var sc = new XmlSchemaSet();
            var xsdReader = XmlReader.Create(xsdFileStream);

            // Add the schema to the collection.
            sc.Add("updater-configuration", xsdReader);

            // Set the validation settings.
            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                Schemas = sc
            };

            using (XmlReader reader = XmlReader.Create(xmlFileStream, settings))
            {
                try
                {
                    while (reader.Read())
                    {
                    }
                }
                catch (XmlSchemaException ex)
                {
                    Logger.Write("El xml del actualizador no es válido. " + ex.Message);
                    return false;
                }
                catch (XmlException ex)
                {
                    Logger.Write("El xml del actualizador no es válido. " + ex.Message);
                    return false;
                }
                finally
                {
                    xmlFileStream.Close();

                    xsdFileStream.Close();
                }
            }

            // Valido datos del xml
            using (XmlReader reader = XmlReader.Create(xmlPath))
            {
                var doc = new XPathDocument(reader);
                var nav = doc.CreateNavigator(); // Para desplazarse por el documento

                nav.MoveToRoot();

                nav.MoveToFirstChild(); // abox-files-updater

                nav.MoveToFirstChild(); // version

                // Validamos que las versiones son consecutivas
                var toAuxVersion = string.Empty;

                do
                {
                    var fromVersion = nav.GetAttribute("from", string.Empty);

                    if (!string.IsNullOrEmpty(toAuxVersion))
                    {
                        if (toAuxVersion != fromVersion)
                        {
                            Logger.Write("Error: Las versiones del xml no son consecutivas. No pueden haber saltos de versiones.");
                            return false;
                        }
                    }

                    toAuxVersion = nav.GetAttribute("to", string.Empty);

                } while (nav.MoveToNext());
            }

            return true;
        }

        /// <summary>
        /// Actualiza los ficheros de la instalación o proyecto
        /// </summary>
        /// <param name="xmlName">Nombre del xml que contiene las acciones a realizar</param>
        /// <param name="baseVersionInfo">Versión del proyecto o instalación de abox a actualizar</param>
        /// <returns>True si la actualización ha sido correcta</returns>
        public static bool UpdateFiles(string xmlName, VersionInfo baseVersionInfo)
        {
            var xml = Path.Combine(UpdaterPath, xmlName);
            
            // Recorrer el xml desde la versión instalada hasta el final
            var updaterXml = new XmlDocument();            
            
            updaterXml.Load(xml);

            var rootNode = updaterXml.DocumentElement;

            if (rootNode == null) return false;            

            XmlDocument xmlCsproj = null;

            var csprojPath = Path.Combine(AboxPath, @"src\Adapting.Web\Adapting.Web.csproj");

            if (AboxUpdaterType == UpdaterType.Project.ToString())
            {                
                xmlCsproj = new XmlDocument();
                
                xmlCsproj.Load(csprojPath);
            }

            // Actualizamos por bloques los ficheros de cada versión
            while (baseVersionInfo != null)
            {
                var updatedVersionInfo = UpdateFilesVersion(baseVersionInfo, rootNode, xmlCsproj);

                if (updatedVersionInfo != null)
                {
                    Logger.Write(string.Format("Actualizados ficheros de la versión {0} a la {1}", baseVersionInfo.Value, updatedVersionInfo.Value));

                    // Si la versión ya no está en el xml, salgo
                    var manager = new XmlNamespaceManager(new NameTable());

                    manager.AddNamespace("u", "updater-configuration");

                    var query = string.Format("//u:version[@from='{0}']", updatedVersionInfo.Value);

                    var nodes = rootNode.SelectNodes(query, manager);

                    if (nodes == null || nodes.Count == 0)
                    {
                        Logger.Write("Fin de actualización de ficheros");
                        break;
                    }

                    baseVersionInfo = updatedVersionInfo;
                }
                else
                {
                    return false;
                }                
            }

            if (xmlCsproj != null)
            {
                xmlCsproj.Save(csprojPath);
            }

            UpdateReadme();

            return true;
        }        

        internal static VersionInfo UpdateFilesVersion(VersionInfo baseVersionInfo, XmlElement rootNode, XmlDocument xmlCsproj)
        {
            return UpdateFilesVersion(baseVersionInfo, rootNode, xmlCsproj, false);
        }

        private static void UpdateReadme()
        {
            var readmePath = Path.Combine(UpdaterPath, "Readme-Abox.txt");

            Logger.Write("Actualizando Readme: " + readmePath);           

            using (var readme = new System.IO.StreamWriter(readmePath, true))
            {
                readme.WriteLine("************************************************************************");

                if (IsAnyFileNotUpdatedInSvn)
                {
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine("No se han podido actualizar los ficheros en el repositorio SVN, añada o elimine los ficheros manualmente.");
                    readme.WriteLine("En el log de la actualización encontrará los ficheros que debe añadir o quitar del SVN");
                    readme.WriteLine();
                }

                // Añadimos los ficheros que se tienen que hacer merge al Readme-Abox.txt
                if (CustomizedFilesToMerge != null && CustomizedFilesToMerge.Any())
                {
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine("MERGE DE FICHEROS PERSONALIZADOS");
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine("Se han detectado los siguientes ficheros personalizados:");
                    readme.WriteLine();

                    foreach (var file in CustomizedFilesToMerge)
                    {
                        readme.WriteLine("\t* " + file);
                        Logger.Write("Añadido al readme el fichero " + file);
                    }

                    readme.WriteLine();
                    readme.WriteLine("Compare estos ficheros con los actualizados para unificarlos");
                }

                if (ExtensionPluginsToRecompile != null && ExtensionPluginsToRecompile.Any())
                {
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine("PLUGINS DE ABOX DETECTADOS");
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine("Se han detectado los siguientes plugin de abox, que se tienen que volver a poner en bin y compilar el proyecto:");
                    readme.WriteLine();

                    foreach (var file in ExtensionPluginsToRecompile)
                    {
                        readme.WriteLine("\t* " + file);
                        Logger.Write("Añadido al readme el fichero " + file);
                    }

                    readme.WriteLine();
                }

                if (ThemeModifications != null && ThemeModifications.Any())
                {
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine("MODIFICACIONES EN LOS TEMAS");
                    readme.WriteLine();
                    readme.WriteLine();
                    readme.WriteLine("Los siguientes ficheros se han añadido/modificado, se deben comparar los ficheros de los temas que afecten al proyecto actualizado:");
                    readme.WriteLine();

                    foreach (var file in ThemeModifications)
                    {
                        readme.WriteLine("\t* " + file);
                        Logger.Write("Añadido al readme el fichero " + file);
                    }

                    readme.WriteLine();
                }
            }
        }

        /// <summary>
        /// Actualiza los ficheros de una versión concreta de abox
        /// </summary>
        /// <param name="baseVersionInfo">Versión desde la que se actualiza</param>
        /// <param name="rootNode">Nodo con la información de las acciones a realizar</param>
        /// <param name="xmlCsproj">Csproj del proyecto web (solo para actualizaciones de proyectos)</param>
        /// <param name="isTest">Si es true no ejecuta las acciones del fichero xml</param>
        /// <returns>Versión a la que se ha actualizado</returns>       
        internal static VersionInfo UpdateFilesVersion(VersionInfo baseVersionInfo, XmlElement rootNode, XmlDocument xmlCsproj, bool isTest)
        {
            var manager = new XmlNamespaceManager(new NameTable());

            manager.AddNamespace("u", "updater-configuration");
            
            var query = string.Format("//u:version[@from='{0}']", baseVersionInfo.Value);

            var nodes = rootNode.SelectNodes(query, manager);
            //var nodes = rootNode.SelectNodes(query);

            if (nodes == null || nodes.Count == 0)
            {
                Logger.Write(string.Format("Este actualizador no está disponible para su versión de abox ({0})", baseVersionInfo.Value));

                return null;
            }

            foreach (var node in nodes[0].ChildNodes)
            {
                if (isTest) break;

                var isSuccess = ExecuteAction(node as XmlNode, xmlCsproj);
                if (!isSuccess)
                {
                    return null;
                }
            }

            // Versión a la que se ha actualizado
            if (nodes[0] != null)
            {
                var attributes = nodes[0].Attributes;

                if (attributes != null)
                {
                    return new VersionInfo(attributes["to"].Value);
                }
            }
            
            return null;
        }

        public static bool ExecuteAction(XmlNode node, XmlDocument xmlCsproj)
        {
            if (node == null) return false;

            if (string.IsNullOrEmpty(node.InnerText))
            {
                Logger.Write("Hay una entrada en aboxFilesUpdater.xml que no tiene valor.");
                return true;
            }

            var rootPath = Path.Combine(AboxPath, @"htdocs");

            if (AboxUpdaterType == UpdaterType.Project.ToString())
            {
                rootPath = Path.Combine(AboxPath, @"src\Adapting.Web");
            }
                        
            var attributes = node.Attributes;

            if (attributes == null || attributes["action"] == null) return false; // Esto no se produce nunca pues ya se valida el xsd

            // BORRAR
            if (attributes["action"].Value.ToLower() == FileActions.Delete.ToString().ToLower())
            {
                if (!DeleteItemAction(node, rootPath, xmlCsproj))
                {
                    return false;
                }
            }

            // COPIAR
            if (attributes["action"].Value.ToLower() == FileActions.Add.ToString().ToLower())
            {
                if (!AddItemAction(node, rootPath, xmlCsproj))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Añade un fichero al proyecto (si ya existe lo machaca)
        /// </summary>        
        private static bool AddItemAction(XmlNode node, string rootPath, XmlDocument xmlCsproj)
        {
            if (node.Attributes == null || node.Attributes["action"] == null) return false;

            var updaterType = ConfigurationSettings.GetValue(UpdaterArguments.UpdaterType.ToString());

            // Los ficheros de scripts no son necesarios para los abox de tipo instalación                    
            if (node.InnerText.ToLower().StartsWith("scripts"))
            {
                if (!DoScriptFileActions(node))
                {
                    return true;
                }
            }

            var copyFrom = Path.Combine(UpdaterPath, node.InnerText);
            var copyTo = Path.Combine(rootPath, node.InnerText);

            // Si el fichero a actualizar está en Themes, anoto en el readme que ha cambiado
            if (node.InnerText.StartsWith("Themes"))
            {
                ThemeModifications.Add(copyFrom);
            }
            
            bool isDirectory = false;

            try
            {
                if (!File.Exists(copyFrom) && !Directory.Exists(copyFrom))
                {
                    Logger.Write(string.Format("El fichero a copiar para esta versión ({0}) no existe en la versión final a la que se quiere actualizar, por lo que se ha omitido su copia", copyFrom));
                    return true;
                }                

                var attr = File.GetAttributes(copyFrom);
                
                // Copiamos una carpeta y su contenido
                if ((attr & FileAttributes.Directory) == FileAttributes.Directory)
                {
                    isDirectory = true;

                    if (UpdaterType.Project.ToString() == updaterType)
                    {
                        // Añadimos la carpeta a subversión si no existía
                        if (!Directory.Exists(copyTo))
                        {                           
                            try
                            {
                                if (!AddSvnFile(copyTo))
                                {
                                    IsAnyFileNotUpdatedInSvn = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                IsAnyFileNotUpdatedInSvn = true;
                                Logger.Write(string.Format("Error intentando agregar el fichero {0} al svn: {1}", copyTo, ex.Message));
                                return true;
                            }
                        }                        
                    }
                  
                    // Copiamos TODOS los ficheros que contiene
                    FileExtensions.CopyFolder(copyFrom, copyTo);                  
                }
                else
                {
                    if (UpdaterType.Project.ToString() == ConfigurationSettings.GetValue(UpdaterArguments.UpdaterType.ToString()))
                    {
                        if (copyFrom.EndsWith(".dll"))
                        {
                            // Las dlls en un proyecto van fuera de src\Adapting.Web                            
                            copyTo = Path.Combine(Path.Combine(AboxPath, @"lib"), node.InnerText);                            
                        }

                        // si no existía lo añadimos al subversion
                        if (!File.Exists(copyTo))
                        {
                            // si no existe la carpeta destino, la creo
                            var copyToDirectory = Path.GetDirectoryName(copyTo);
                            if (copyToDirectory != null && !Directory.Exists(copyToDirectory))
                            {
                                Directory.CreateDirectory(copyToDirectory);
                                try
                                {
                                    if (!AddSvnFile(copyToDirectory))
                                    {
                                        IsAnyFileNotUpdatedInSvn = true;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    IsAnyFileNotUpdatedInSvn = true;
                                    Logger.Write(string.Format("Error intentando agregar la carpeta {0} al svn: {1}", copyToDirectory, ex.Message));
                                    return true;
                                }
                            }

                            File.Copy(copyFrom, copyTo, true);
                            try
                            {
                                if (!AddSvnFile(copyTo))
                                {
                                    IsAnyFileNotUpdatedInSvn = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                IsAnyFileNotUpdatedInSvn = true;
                                Logger.Write(string.Format("Error intentando agregar el fichero {0} al svn: {1}", copyTo, ex.Message));
                                return true;
                            }
                        }
                        else
                        {
                            File.Copy(copyFrom, copyTo, true);
                        }
                    }
                    else
                    {
                        File.Copy(copyFrom, copyTo, true);
                    }
                    Logger.Write(string.Format("Copiado fichero: {0}", copyTo));

                    // Si existe un .custom es porque el fichero estaba personalizado, 
                    // lo guardamos para notificar que hagan el merge de estos ficheros tras la actualización
                    var extension = Path.GetExtension(copyTo);

                    if (!string.IsNullOrEmpty(extension))
                    {
                        var customizedFile = copyTo.Remove(copyTo.Length - extension.Length, extension.Length) + ".custom" + extension;

                        if (!CustomizedFilesToMerge.Contains(copyTo) && File.Exists(customizedFile))
                        {                            
                            CustomizedFilesToMerge.Add(copyTo);

                            Logger.Write(string.Format("Hacer merge manual del fichero: {0}", copyTo));
                        }
                    }
                }
            }
            catch (IOException ex)
            {
                Logger.Write(string.Format("Error al copiar el fichero {0}: {1}", node.InnerText, ex.ToString()));
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                Logger.Write(string.Format("Error al copiar el fichero {0}: {1}", node.InnerText, ex.ToString()));
                return false;
            }

            // Actualizo la referencia al proyecto
            if (!isDirectory && UpdaterType.Project.ToString() == ConfigurationSettings.GetValue(UpdaterArguments.UpdaterType.ToString()))
            {
                ModifyCsprojEntry(FileActions.Add, node.InnerText, xmlCsproj);                
            }

            return true;
        }

        private static bool DeleteItemAction(XmlNode node, string rootPath, XmlDocument xmlCsproj)
        {
            var filePath = Path.Combine(rootPath, node.InnerText);

            if (filePath.EndsWith(@"\Data"))
            {
                Logger.Write("Intento denegado de borrar la carpeta Data");
                return true;
            }

            try
            {
                if (!File.Exists(filePath) && !Directory.Exists(filePath))
                {
                    Logger.Write(string.Format("No se ha eliminado el fichero {0} pues ya no existía", node.InnerText));
                    return true;
                }

                var attr = File.GetAttributes(filePath);

                var isDirectory = (attr & FileAttributes.Directory) == FileAttributes.Directory; 

                if (isDirectory)
                {
                    // Si es un directorio...
                    if (UpdaterType.Project.ToString() == ConfigurationSettings.GetValue(UpdaterArguments.UpdaterType.ToString()))
                    {
                        // Si tiene svn, lo quitamos primero de subversion
                        try
                        {
                            if (!DeleteSvnFile(filePath))
                            {
                                IsAnyFileNotUpdatedInSvn = true;                                
                            }
                            else
                            {
                                // Borramos TODOS los ficheros que contiene
                                Directory.Delete(filePath, true);
                            }
                        }
                        catch (Exception ex)
                        {
                            IsAnyFileNotUpdatedInSvn = true;
                            Logger.Write(string.Format("Error intentando borrar el fichero {0} del svn: {1}", filePath, ex.Message));
                            return true;
                        }
                    }
                    else
                    {
                        // Borramos TODOS los ficheros que contiene
                        Directory.Delete(filePath, true);
                    }
                    
                    Logger.Write(string.Format("Eliminada la carpeta {0} y todo su contenido", filePath));
                }
                else
                {
                    // Primero lo desreferenciamos del proyecto
                    if (UpdaterType.Project.ToString() == ConfigurationSettings.GetValue(UpdaterArguments.UpdaterType.ToString()))
                    {
                        ModifyCsprojEntry(FileActions.Delete, node.InnerText, xmlCsproj);
                    }

                    if (File.Exists(filePath))
                    {
                        if (UpdaterType.Project.ToString() == ConfigurationSettings.GetValue(UpdaterArguments.UpdaterType.ToString()))
                        {
                            // Si tiene svn, lo quitamos primero de subversion
                            try
                            {
                                if (!DeleteSvnFile(filePath))
                                {
                                    IsAnyFileNotUpdatedInSvn = true;
                                }
                                else
                                {
                                    File.Delete(filePath);
                                }
                            }
                            catch (Exception ex)
                            {
                                IsAnyFileNotUpdatedInSvn = true;
                                Logger.Write(string.Format("Error intentando borrar el fichero {0} del svn: {1}", filePath, ex.Message));
                                return true;
                            }
                        }
                        else
                        {
                            // Lo podemos borrar directamente
                            File.Delete(filePath);    
                        }
                                                
                        Logger.Write(string.Format("Eliminado el fichero: {0}", filePath));
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Logger.Write(string.Format("Error al borrar {0}: {1}", node.InnerText, ex.ToString()));
                return false;
            }
            catch (FileNotFoundException ex)
            {
                Logger.Write(string.Format("No se ha encontrado el archivo a borrar {0}: {1}", node.InnerText, ex.ToString()));
                return true;
            }
            catch (DirectoryNotFoundException ex)
            {
                Logger.Write(string.Format("No se ha encontrado el directorio a borrar {0}: {1}", node.InnerText, ex.ToString()));
                return true;
            }
            catch (IOException ex)
            {
                Logger.Write(string.Format("Error al borrar {0}: {1}", node.InnerText, ex.ToString()));
                return false;
            }

            return true;
        }

        internal static bool DeleteSvnFile(string filePath)
        {           
            using (var client = new SvnClient())
            {
                Guid repositoryId;
                try
                {
                    if (!client.TryGetRepositoryId(AboxPath, out repositoryId))
                    {
                        // El directorio de trabajo no está en SVN
                        return true;
                    }

                    if (!client.Delete(filePath))
                    {                       
                        Logger.Write(string.Format("No se ha podido eliminar \"{0}\" de subversion", filePath));
                        return false;
                    }
                }
                catch (SvnException ex)
                {                    
                    Logger.Write(string.Format("Error al intentar eliminar \"{0}\" de subversion: {1}", filePath, ex.Message));
                    return false;
                }
                catch (FileLoadException ex)
                {                    
                    Logger.Write(
                        string.Format(
                            "Error al intentar eliminar \"{0}\" de subversion. Asegúrese que está utilizando una versión del svn 1.7 o superior. Error: {1}",
                            filePath,
                            ex.Message));
                    return false;
                }
            }

            return true;
        }

        internal static bool AddSvnFile(string filePath)
        {
            using (var client = new SvnClient())
            {
                Guid repositoryId;

                if (!client.TryGetRepositoryId(AboxPath, out repositoryId))
                {
                    // El directorio de trabajo no está en SVN
                    return true;
                }

                try
                {
                    if (!client.Add(filePath))
                    {
                        IsAnyFileNotUpdatedInSvn = true;
                        Logger.Write(string.Format("No se ha podido añadir \"{0}\" a subversion", filePath));
                        return false;
                    }
                }                
                catch (SvnException ex)
                {
                    IsAnyFileNotUpdatedInSvn = true;
                    Logger.Write(string.Format("Error al intentar añadir \"{0}\" a subversion", ex.Message));
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Los ficheros de script tienen un tratamiento especial, pues no son necesarios en los proyectos de instalación
        /// </summary>
        /// <param name="node"></param>
        /// <returns>Indica si hay que seguir o no tratando el fichero</returns>
        private static bool DoScriptFileActions(XmlNode node)
        {
            if (ConfigurationSettings.GetValue(UpdaterArguments.UpdaterType.ToString()) == UpdaterType.Installation.ToString())
            {
                Logger.Write(string.Format("Ignorado fichero {0} al no ser necesario para este tipo de instalación", node.InnerText));
                return false;
            }
            
            // Estamos en tipo proyecto:
            // Por si acaso no existe la carpeta en un proyecto abox, la creamos (tampoco son necesarios, pero pueden ser útiles al desarrollador)
            var directoryName = Path.GetDirectoryName(node.InnerText);
            if (directoryName == null)
            {
                Logger.Write(string.Format("El fichero indicado no tiene una ruta válida: {0}", node.InnerText));
                return false;
            }

            var directory = Path.Combine(AboxPath, Path.Combine(@"src\Adapting.Web", directoryName));
            if (!Directory.Exists(directory))
            {
                try
                {
                    Directory.CreateDirectory(directory);
                }
                catch (IOException ex)
                {
                    Logger.Write(string.Format("Error creando el directorio {0}: {1}", directory, ex.Message));
                    return false;
                }
            }
            
            return true;
        }

        public static FileVersionInfo GetCurrentAboxVersion()
        {
            var dllPath = Path.Combine(AboxPath, @"htdocs\bin\Adapting.Core.dll");

            if (AboxUpdaterType == UpdaterType.Project.ToString())
            {
                dllPath = Path.Combine(AboxPath, @"lib\Abox\Adapting.Core.dll");
            }

            if (!File.Exists(dllPath))
            {
                Logger.Write(string.Format("No se ha podido determinar la versión de abox instalada en la ruta indicada: {0}", AboxPath));
                return null;
            }

            return FileVersionInfo.GetVersionInfo(dllPath);
        }

        public static bool ExecuteScriptUpdater(string userDb, string passwordDb)
        {
            var scriptUpdater = Path.Combine(UpdaterPath, @"Scripts\aboxUpdater.sql");

            if (!File.Exists(scriptUpdater))
            {
                Logger.Write(string.Format("No se ha encontrado el srcript para actualizar la base de datos en la ruta: {0}", scriptUpdater));

                return false;
            }

            var connectionString = GetConnectionString(userDb, passwordDb);

            using (var sqlConnection = new SqlConnection(connectionString))
            {
                Logger.Write("Iniciando ejecución del script de actualización de la base de datos");

                try
                {
                    sqlConnection.Open();
                }
                catch (Exception ex)
                {
                    Logger.Write(string.Format("Error al establecer la conexión con la base de datos: {0}", ex));

                    return false;
                }

                var sqlText = new StreamReader(scriptUpdater).ReadToEnd();

                var result = DataBaseHelper.ExecuteScript(sqlText, sqlConnection);

                if (!string.IsNullOrEmpty(result))
                {
                    //MessageBox.Show(result, "Se ha producido un error en el script de actualización de la BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.Write(string.Format("Se ha producido un error en el script {0} de actualización de la BD: {1}", scriptUpdater, result));

                    return false;
                }
            }

            return true;
        }

        public static bool ExecuteScriptUtils(string userDb, string passwordDb)
        {
            var connectionStringMaster = GetConnectionString(userDb, passwordDb, "master");

            if (string.IsNullOrEmpty(connectionStringMaster))
            {                
                Logger.Write("No se ha podido encontrar la cadena de conexión a la base de datos.");
                return false;
            }

            var scriptUtilsPath = Path.Combine(UpdaterPath, @"Scripts\aboxUpdaterUtils.sql");

            if (!File.Exists(scriptUtilsPath))
            {
                Logger.Write(string.Format("No se ha encontrado el srcript: {0}", scriptUtilsPath));

                return false;
            }

            using (var sqlConnection = new SqlConnection(connectionStringMaster))
            {
                try
                {
                    sqlConnection.Open();
                }
                catch (Exception ex)
                {
                    Logger.Write(string.Format("Error al establecer la conexión con la base de datos : {0}", ex));

                    return false;
                }

                var sqlCreateUserDb = new StreamReader(scriptUtilsPath).ReadToEnd();

                var result = DataBaseHelper.ExecuteScript(sqlCreateUserDb, sqlConnection);

                if (!string.IsNullOrEmpty(result))
                {
                    Logger.Write(string.Format("Se ha producido un error en el script {0} de actualización de la BD: {1}", scriptUtilsPath, result));

                    return false;
                }
            }

            return true;
        }

        public static bool ExecuteUserScript(string scriptName)
        {
            var script = Path.Combine(AboxPath, @"Scripts\" + scriptName);

            if (!File.Exists(script))
            {
                Logger.Write(string.Format("No existe ningún script {0} para modificaciones a medida de la bd.", script));

                return true;
            }

            using (var sqlConnection = new SqlConnection(GetConnectionString()))
            {
                Logger.Write(string.Format("Iniciando ejecución del script {0}", script));

                try
                {
                    sqlConnection.Open();
                }
                catch (Exception ex)
                {
                    Logger.Write(string.Format("Error al establecer la conexión con la base de datos: {0}", ex));

                    return false;
                }

                var sqlText = new StreamReader(script).ReadToEnd();

                var result = DataBaseHelper.ExecuteScript(sqlText, sqlConnection);

                if (!string.IsNullOrEmpty(result))
                {                    
                    Logger.Write(string.Format("Se ha producido un error en el script {0}: {1}", script, result));

                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Comprueba que en el web.config no se haya dejado el parámetro de compilation debug=true
        /// </summary>
        public static bool CheckDebugModeIsDisabled()
        {
            if (AboxUpdaterType == UpdaterType.Installation.ToString())
            {
                return CommonService.CheckDebugModeIsDisabled(Path.Combine(AboxPath, @"htdocs\Web.config"));    
            }

            return false;
        }
    }

    /// <summary>
    /// Enumerable de los argumentos que se utilizarán entre los diferentes formularios de la actualización
    /// </summary>
    public enum UpdaterArguments
    {
        UpdaterPath, // Ruta donde el actualizador dejará los archivos necesarios para la actualización
        AboxPath, // Ruta donde está el sitio web físico de abox
        UpdaterType,
        UserDb, // Usuarios sys_admin de la base de datos
        PasswordDb, //  Contraseña del sys_admin de la base de datos
        DataBaseName // Nombre de la base de datos del abox a actualizar
    }

    /// <summary>
    /// Tipos de actualizaciones posibles
    /// </summary>
    public enum UpdaterType
    {
        Installation, // se trata de una actualización sobre una instalación de abox
        Project // se trata de actualizar un proyecto de desarrollo/extensión de abox
    }

    /// <summary>
    /// Posibles acciones a realizar con los ficheros de la actualización
    /// </summary>
    public enum FileActions
    {
        Add,
        Delete
    }
}
