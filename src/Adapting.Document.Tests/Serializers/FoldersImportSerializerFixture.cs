namespace Adapting.Document.Tests.Serializers
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using Core.Membership;
    using Common.Serializers;
    using Document.Domain;
    using Document.Serializers;
    using NUnit.Framework;
    using Network.Serializers;
    using Rhino.Mocks;

    [TestFixture]
    public class FoldersImportSerializerFixture : ImportSerializerFixture
    {
        [SetUp]
        public void Setup()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(FolderImportSerializer).Assembly));

            container = new CompositionContainer(catalog);

            batch.AddPart(container);

            container.Compose(batch);

            var principal = new GenericPrincipal(new GenericIdentity("user1"), new[] { Role.Partner, Role.Registered });            
        }

        [Test]
        public void Compose_ImportSerilizers()
        {
            Assert.That(this.ImportSerializers, Is.Not.Null);
            Assert.That(this.ImportSerializers.Count(), Is.GreaterThan(0));
        }

        [Test]
        public void GetImportSerializer_TypeofFolder_ReturnsFolderSerializer()
        {
            importProvider.ImportSerializers = this.ImportSerializers;

            var serializer = this.importProvider.GetImporter(typeof(Folder));

            Assert.IsAssignableFrom(typeof(FolderImportSerializer), serializer);
        }

        [Test]
        public void ImportFolders_ValidXml_InsertFolders()
        {
            const string XmlPath = "TestItems/Importations/Folders/folders.xml";

            var xmlStream = new FileStream(XmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var folderType = new FolderType { Code = FolderType.RootCode };

            var folder = new Folder { Code = Folder.RootCode, EntityType = folderType };

            using (mocks.Record())
            {              
                documentService.Expect(x => x.GetFolderType(FolderType.RootCode)).IgnoreArguments().Return(folderType);
                documentService.Expect(x => x.GetFolder(Folder.RootCode)).IgnoreArguments().Return(folder);
                documentService.Expect(x => x.GetKeyword(string.Empty)).IgnoreArguments().Return(new Keyword()).Repeat.Any();
                customFieldService.Expect(x => x.SetSerializedMetadata(new XmlMetadataSerializer(), folder, folderType.Code, false)).IgnoreArguments().Return(new SetMetadataSerializerResult() { IsValid = true, WarningMessages = new List<string>() });
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Folder));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].StartsWith("Se han importado/actualizado un total de 77 carpetas"));
            }
        }

        /// <summary>
        /// Valida que al cambiar el padre se reconstruyen los permisos
        /// </summary>
        [Test]        
        public void ImportFolder_WithDifferentParent_RebuildPermissions()
        {
            const string XmlPath = "TestItems/Importations/Folders/folder_with_different_parent.xml";

            var xmlStream = new FileStream(XmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var folderType = new FolderType { Code = FolderType.RootCode };

            var folderParent = new Folder() { Code = "01", Name = "Folder 4" };

            var folder = new Folder { Code = "01.01", EntityType = folderType, Parent = folderParent };

            var newFolderParent = new Folder() { Code = "newParent01", Name = "Folder parent new" };

            using (mocks.Record())
            {
                documentService.Expect(x => x.GetFolder(folder.Code)).Return(folder);
                documentService.Expect(x => x.GetKeyword(string.Empty)).IgnoreArguments().Return(new Keyword()).Repeat.Any();
                customFieldService.Expect(x => x.SetSerializedMetadata(new XmlMetadataSerializer(), folder, folderType.Code, false)).IgnoreArguments().Return(new SetMetadataSerializerResult() { IsValid = true, WarningMessages = new List<string>() });
                documentService.Expect(x => x.GetFolder(newFolderParent.Code)).Return(newFolderParent);
                documentService.Expect(x => x.SaveFolder(folder, true)).Return(folder);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Folder));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].StartsWith("Se han importado/actualizado un total de 1 carpetas"));
            }
        }

        /// <summary>
        /// Valida errores básicos de la importación (nombre vacío, sin código, etc.)
        /// </summary>
        [Test]
        public void ImportFolder_FoldersWithErrors_InvalidImport()
        {
            const string XmlPath = "TestItems/Importations/Folders/folders_with_errors.xml";

            var xmlStream = new FileStream(XmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var folderType = new FolderType { Code = FolderType.RootCode };

            var folderParent = new Folder() { Code = "01", Name = "Folder 4" };

            var folder = new Folder { Code = "01.01", EntityType = folderType, Parent = folderParent };


            using (mocks.Record())
            {
                documentService.Expect(x => x.GetFolder(folder.Code)).Return(folder);                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Folder));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(4, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[3].StartsWith("Se han importado/actualizado un total de 0 carpetas"));
            }
        }
    }
}
