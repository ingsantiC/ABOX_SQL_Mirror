namespace Adapting.Network.Tests.Serializers
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.IO;
    using System.Linq;    
    using Adapting.Core.Metadata;    
    using Common.Culture;
    using NUnit.Framework;
    using Network.Serializers;
    using Rhino.Mocks;

    [TestFixture]
    public class MasterListsImportSerializerFixture : ImportSerializerFixture
    {
        [SetUp]
        public void Setup()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof (MasterListsImportSerializer).Assembly));

            container = new CompositionContainer(catalog);

            batch.AddPart(container);

            container.Compose(batch);
        }

        [Test]
        public void Compose_ImportSerilizers()
        {
            Assert.That(this.ImportSerializers, Is.Not.Null);
            Assert.That(this.ImportSerializers.Count(), Is.GreaterThan(0));
        }

        [Test]
        public void GetImportSerializer_TypeofMasterList_ReturnsMasterListSerializer()
        {
            importProvider.ImportSerializers = this.ImportSerializers;

            var serializer = this.importProvider.GetImporter(typeof(MasterList));

            Assert.IsAssignableFrom(typeof(MasterListsImportSerializer), serializer);
        }

        [Test]
        public void ImportMasterLists_ValidData_Success()
        {
            var xmlPath = "TestItems/MasterList.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var master1 = new MasterList() { Code = "Countries", Name = "master 1" };

            using (mocks.Record())
            {
                customFieldService.Expect(x => x.GetMasterList("Countries")).Return(master1);               
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(MasterList));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty,0,0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado/actualizado 1 de 1 listas maestras", importResult.WarningMessages[0]);
            }
        }

        [Test]
        public void ImportMasterListElements_ValidData_Success()
        {
            var xmlPath = "TestItems/MasterListElements.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var master1 = new MasterList() { Code = "Countries", Name = "master 1" };

            var masterListElement1 = new MasterListElement() {Code = "SPN", Value = new CultureString("España"), MasterList = master1, Position = 1};
            var masterListElement2 = new MasterListElement() { Code = "GRM", Value = new CultureString("Alemania"), MasterList = master1, Position = 2 };

            master1.ListElements = new List<MasterListElement>() { masterListElement1, masterListElement2 };

            var master2 = new MasterList() { Code = "States", Name = "master 2" };

            using (mocks.Record())
            {
                // Lista 1
                customFieldService.Expect(x => x.GetMasterList(master1.Code)).Return(master1);
                customFieldService.Expect(x => x.GetMasterList(master2.Code)).Return(master2);
                customFieldService.Expect(x => x.GetMasterListElementByReferenceAndMasterListId(master1.Id, masterListElement1.Code)).Return(masterListElement1);
                
                // Lista 2                
                customFieldService.Expect(x => x.GetMasterListElementByReferenceAndMasterListId(master1.Id, masterListElement2.Code)).Return(masterListElement2);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(MasterListElement));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado/actualizado 2 de 2 elementos de lista maestra", importResult.WarningMessages[0]);
            }
        }

        [Test]
        public void ImportMasterListElements_InvalidData_Error()
        {
            var xmlPath = "TestItems/masterListElements_withErrors.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);            

            var masterListElement1 = new MasterListElement() { Code = "SPN", Value = new CultureString("España"), Position = 1 };
            var masterListElement2 = new MasterListElement() { Code = "GRM", Value = new CultureString("Alemania"), Position = 2 };
            var masterListElement3 = new MasterListElement() { Code = "FR", Value = new CultureString("Francia"), Position = 3 };

            var master1 = new MasterList() { Code = "Countries", Name = "master 1", ListElements = new List<MasterListElement>()
                {
                    masterListElement1, masterListElement2, masterListElement3
                }};

            var master2 = new MasterList() { Code = "States", Name = "master 1" };
            

            using (mocks.Record())
            {
                // Elemento 1 - Sin código de elemento de lista maestra
                //customFieldService.Expect(x => x.GetMasterList(master1.Code)).Return(master1);

                // Elemento 2 - Sin código de lista maestra
                customFieldService.Expect(x => x.GetMasterList(string.Empty)).Return(null);

                // Elemento 3 - Con lista hija inexistente
                customFieldService.Expect(x => x.GetMasterList(master1.Code)).Return(master1);
                customFieldService.Expect(x => x.GetMasterListElementByReferenceAndMasterListId(master1.Id, masterListElement3.Code)).Return(masterListElement3);
                customFieldService.Expect(x => x.GetMasterList("invalidChidlList")).Return(null);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(MasterListElement));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(4, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado/actualizado 0 de 3 elementos de lista maestra", importResult.WarningMessages[3]);
            }
        }
    }
}
