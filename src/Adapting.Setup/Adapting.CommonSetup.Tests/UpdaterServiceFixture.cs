namespace Adapting.CommonSetup.Tests
{
    using System;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using Microsoft.Build.Evaluation;
    using NUnit.Framework;
    using Rhino.Mocks;
    using global::CommonSetup;
    using global::CommonSetup.Helpers;
    using global::CommonSetup.Services;


    [TestFixture]
    public class UpdaterServiceFixture
    {
        /// <summary>
        /// Ruta donde el instalador deja los ficheros para actualizar
        /// </summary>
        private const string TestSourceInstallationPath = @"TestItems\UpdaterInstallation\sourceInstallationFiles";

        /// <summary>
        /// Ruta donde se encuentra el proyecto de abox a actualizar
        /// </summary>
        private const string TestAboxProjectPath = @"TestItems\UpdaterInstallation\projectTest1";

        /// <summary>
        /// Ruta donde se encuentra la web de abox a actualizar
        /// </summary>
        private const string TestAboxInstallationPath = @"TestItems\UpdaterInstallation\installationTest1";

        private MockRepository mocks;


        [SetUp]
        protected void Setup()
        {
            mocks = new MockRepository();

            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterPath.ToString(), TestSourceInstallationPath);
            ConfigurationSettings.SetValue(UpdaterArguments.AboxPath.ToString(), TestAboxInstallationPath);
        }

        [Test]
        public void UpdateDlls_InstallationType_Ok()
        {
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.Installation.ToString());

            Assert.IsTrue(UpdaterService.UpdateDlls());
        }

        [Test]
        public void UpdateDlls_ProjectType_Ok()
        {
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.Project.ToString());
            ConfigurationSettings.SetValue(UpdaterArguments.AboxPath.ToString(), TestAboxProjectPath);

            Assert.IsTrue(UpdaterService.UpdateDlls());
        }

        [Test]
        public void GetConnectionString_InstallationType_Ok()
        {
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.Installation.ToString());

            var connectionString = UpdaterService.GetConnectionString();

            Assert.IsNotNullOrEmpty(connectionString);

            Assert.IsTrue(connectionString.Contains("Catalog"));
        }

        [Test]
        public void GetConnectionString_ProjectType_Ok()
        {
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.Project.ToString());
            ConfigurationSettings.SetValue(UpdaterArguments.AboxPath.ToString(), TestAboxProjectPath);

            var connectionString = UpdaterService.GetConnectionString();

            Assert.IsNotNullOrEmpty(connectionString);

            Assert.IsTrue(connectionString.Contains("Catalog"));
        }

        [Test]
        public void GetCurrentAboxVersion_ExistsDll_Version()
        {
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.Installation.ToString());
            ConfigurationSettings.SetValue(UpdaterArguments.AboxPath.ToString(), TestAboxInstallationPath);

            var version = UpdaterService.GetCurrentAboxVersion();

            Assert.IsNotNull(version);

            Assert.IsNotNullOrEmpty(version.FileVersion);
        }

        [Test]
        public void UpdateFiles_ReadXml_Ok()
        {
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.Project.ToString());
            ConfigurationSettings.SetValue(UpdaterArguments.AboxPath.ToString(), TestAboxProjectPath);

            var versionInfo = new VersionInfo(3, 0, 0);

            var result = UpdaterService.UpdateFiles("aboxFilesUpdaterTest1.xml", versionInfo);

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Validamos que las versiones del xml de actualización son consecutivas
        /// </summary>
        [Test]
        public void IsValidUpdaterXml_ValidXml_True()
        {
            Assert.IsTrue(UpdaterService.IsValidUpdaterXml("aboxFilesUpdaterTest1.xml"));
            Assert.IsTrue(UpdaterService.IsValidUpdaterXml("aboxFilesUpdater.xml"));
        }

        /// <summary>
        /// Añadir un fichero a un proyecto de instalación también lo incluye en el proyecto
        /// </summary>
        [Test]
        public void ModifyCsprojEntry_AddAndDeleteReference_Ok()
        {
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.Project.ToString());
            ConfigurationSettings.SetValue(UpdaterArguments.AboxPath.ToString(), TestAboxProjectPath);

            var csprojPath = Path.Combine(TestAboxProjectPath, @"src\Adapting.Web\Adapting.Web.csproj");

            var xmlCsproj = new XmlDocument();

            xmlCsproj.Load(csprojPath);

            UpdaterService.ModifyCsprojEntry(FileActions.Add, @"Areas\Network\Views\Tags\Test1.ascx", xmlCsproj);

            Assert.IsNotNull(UpdaterService.FindContentNode(xmlCsproj, @"Areas\Network\Views\Tags\Test1.ascx"));

            UpdaterService.ModifyCsprojEntry(FileActions.Delete, @"Areas\Network\Views\Tags\Test1.ascx", xmlCsproj);

            Assert.IsNull(UpdaterService.FindContentNode(xmlCsproj, @"Areas\Network\Views\Tags\Test1.ascx"));
        }

        [Test]
        public void UpdateFileVersion_ValidVersion_TargetVersion()
        {
            var versionInfo = new VersionInfo(3, 0, 0);

            var xmlFilesPath = Path.Combine(TestSourceInstallationPath, @"aboxFilesUpdater.xml");

            var xmlFiles = new XmlDocument();

            xmlFiles.Load(xmlFilesPath);

            Assert.IsNotNull(UpdaterService.UpdateFilesVersion(versionInfo, xmlFiles.DocumentElement, null, true));
        }

        [Test]
        [Ignore("Por implementar: compilar el proyecto tras una actualización. Utilizar Microsoft.Build")]
        public void Build_AdaptingWebProject_Ok()
        {
            var csprojPath = Path.Combine(TestAboxProjectPath, @"src\Adapting.Web\Adapting.Web.csproj");

            var project = new Project(csprojPath);

            //var logger = new BuildLogger();

            //var buildResult = project.Build(logger);

            //Assert.IsTrue(buildResult);
        }

        /// <summary>
        /// Forma rápida para crear el fragmento de código xml a añadir a aboxFilesUpdater.xml
        /// Para obtener el txt original ejecutar en línea de comandos: svn diff -r versionAntigua:HEAD --summarize > ficheros.txt
        /// </summary>
        [Test]
        public void CreateXmlAboxVersionFiles_txtInput_xmlOutput()
        {
            var txtPath = @"TestItems\UpdaterInstallation\ficherosModificados.txt";
            var outputPath = @"TestItems\UpdaterInstallation\ficherosModificadosXml.txt";

            if (File.Exists(outputPath))
            {
                File.Delete(outputPath);
            }

            using (var txt = new System.IO.StreamReader(txtPath))
            {
                using (var outputFile = File.CreateText(outputPath))
                {
                    string line;
                    while ((line = txt.ReadLine()) != null)
                    {
                        var lineText = line.Replace(" ", string.Empty);
                        lineText = lineText.Replace("\t", string.Empty);

                        if (string.IsNullOrEmpty(lineText)) continue;

                        var action = lineText.Substring(0, 1);
                        var value = lineText.Substring(1, lineText.Length - 1);

                        if (value.StartsWith(@"src\Adapting.Web\") || line.StartsWith(@"scripts\"))
                        {
                            action = action == "D" ? "Delete" : "Add";

                            value = value.Replace(@"src\Adapting.Web\", string.Empty);

                            outputFile.WriteLine(string.Format("<file action=\"{0}\">{1}</file>", action, value));
                        }
                    }
                }
            }
        }

        [Test]
        [Ignore("Test para pruebas en local")]
        public void ExecuteScriptUtils_WithAdminUser_True()
        {
            var scriptUpdater = Path.Combine(TestSourceInstallationPath, @"Scripts\aboxUpdaterUtils.sql");

            if (!File.Exists(scriptUpdater))
            {
                Assert.IsTrue(false);
            }

            var connectionString = UpdaterService.GetConnectionString("abox", "abox", "master");

            using (var sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();
                }
                catch (Exception ex)
                {
                    Assert.IsTrue(false, ex.Message);
                }

                var sqlText = new StreamReader(scriptUpdater).ReadToEnd();

                var result = DataBaseHelper.ExecuteScript(sqlText, sqlConnection);

                if (!string.IsNullOrEmpty(result))
                {
                    Assert.IsTrue(false, result);
                }
            }

            Assert.IsTrue(true);
        }

        /// <summary>
        /// Valida que el web.config tiene el parámetro compilation debug="false"
        /// </summary>
        [Test]
        public void CheckDebugModeIsDisabled()
        {
            Assert.IsTrue(UpdaterService.CheckDebugModeIsDisabled());
        }


        [Test]
        [Ignore("Test para pruebas en local")]
        public void ExecuteScript_WithLocalBdUser_True()
        {
            var scriptUpdater = Path.Combine(TestSourceInstallationPath, @"Scripts\aboxUpdater.sql");

            if (!File.Exists(scriptUpdater))
            {
                Assert.IsTrue(false);
            }

            var connectionString = UpdaterService.GetConnectionString("aboxadp", "aboxadp", "abox_test");

            using (var sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();
                }
                catch (Exception ex)
                {
                    Assert.IsTrue(false, ex.Message);
                }

                var sqlText = new StreamReader(scriptUpdater).ReadToEnd();

                var result = DataBaseHelper.ExecuteScript(sqlText, sqlConnection);

                if (!string.IsNullOrEmpty(result))
                {
                    Assert.IsTrue(false, result);
                }
            }

            Assert.IsTrue(true);
        }

        [Test]
        [Ignore("Para que funcione hay que poner en TestItems\bin las dlls de la versión actual, sino las coje todas como plugins")]
        public void MovePluginDlls_OneExternalDll_MoveDll()
        {
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.Installation.ToString());
            ConfigurationSettings.SetValue(UpdaterArguments.AboxPath.ToString(), TestAboxInstallationPath);

            var dllsBeforeMovePlugins = System.IO.Directory.GetFiles(Path.Combine(TestAboxInstallationPath, @"htdocs\bin"));

            Assert.IsTrue(dllsBeforeMovePlugins.Any());

            UpdaterService.ManagePluginDlls(Path.Combine(TestAboxInstallationPath, @"htdocs\bin"), "bin-plugins");

            var dllsAfterMovePlugins = System.IO.Directory.GetFiles(Path.Combine(TestAboxInstallationPath, @"htdocs\bin"));

            Assert.Greater(dllsBeforeMovePlugins.Count(), dllsAfterMovePlugins.Count());

            var binPluginsPath = Path.Combine(TestAboxInstallationPath, @"htdocs\bin-plugins");
            
            Assert.IsTrue(Directory.Exists(binPluginsPath));

            var dllsMoved = System.IO.Directory.GetFiles(binPluginsPath);

            Assert.IsTrue(dllsMoved.Count() > 0);
        }
    }
}


