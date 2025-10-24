namespace Adapting.Network.Tests.Serializers
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.IO;
    using System.Linq;
    using Adapting.Common.Serializers;
    using Adapting.Core.Membership;
    using NUnit.Framework;
    using Network.Serializers;
    using Rhino.Mocks;

    [TestFixture]
    public class OrganizationsImportSerializerFixture : ImportSerializerFixture
    {
        [SetUp]
        public void Setup()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof (OrganizationsImportSerializer).Assembly));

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
        public void GetImportSerializer_TypeofOrganization_ReturnsOrganizationSerializer()
        {
            importProvider.ImportSerializers = this.ImportSerializers;

            var serializer = this.importProvider.GetImporter(typeof(Organization));

            Assert.IsAssignableFrom(typeof(OrganizationsImportSerializer), serializer);
        }

        [Test]
        public void ImportOrganizations_ValidData_Success()
        {
            var xmlPath = "TestItems/organizations.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var organizationType = new OrganizationType() { Code = OrganizationType.RootCode };

            var parentOrganization = new Organization() { Code = Organization.RootCode };

            var org1 = new Organization() { Code = "org1", Parent = parentOrganization, OrganizationType = organizationType };

            var user1 = new User() { UserName = "user1" };
            var user2 = new User() { UserName = "user2" };

            var oGroup1 = new OrganizationGroup() { Code = "ogroup1" };
            var oGroup2 = new OrganizationGroup() { Code = "ogroup2" };

            using (mocks.Record())
            {
                // organización 1
                userService.Expect(x => x.GetOrganization("org1")).Return(org1);
                userService.Expect(x => x.GetOrganizationType(OrganizationType.RootCode)).Return(organizationType);
                userService.Expect(x => x.GetOrganization(Organization.RootCode)).Return(parentOrganization);

                userService.Expect(x => x.GetUser("user1")).Return(user1);
                userService.Expect(x => x.GetUser("user2")).Return(user2);

                userService.Expect(x => x.GetOrganizationGroup("ogroup1")).Return(oGroup1);
                userService.Expect(x => x.GetOrganizationGroup("ogroup2")).Return(oGroup2);

                customFieldService.Expect(x => x.SetSerializedMetadata(new XmlMetadataSerializer(), org1.Content, org1.OrganizationType.Code, false)).IgnoreArguments().Return(new SetMetadataSerializerResult() { IsValid = true, WarningMessages = new List<string>() });

                // organización 2
                userService.Expect(x => x.GetOrganization("newOrg")).Return(null);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Organization));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado/actualizado 2 de 2 organizaciones", importResult.WarningMessages[0]);
            }
        }

        [Test]
        public void ImportOrganization_WithEmptyCode_Error()
        {
            string xmlPath = "TestItems/organizations_emptyCode.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            using (mocks.Record())
            {
                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof (Organization));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(2, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].Contains("código"));                

                Assert.AreEqual("Se han importado 0 de 1 organizaciones", importResult.WarningMessages[1]);
            }
        }

        [Test]
        public void ImportOrganization_InvalidUserAndEmptyName_Error()
        {
            string xmlPath = "TestItems/organizations_invalidUsers.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var organizationType = new OrganizationType() { Code = OrganizationType.RootCode };
            var parentOrganization = new Organization() {Code = Organization.RootCode};

            using (mocks.Record())
            {
                userService.Expect(x => x.GetOrganizationType(OrganizationType.RootCode)).IgnoreArguments().Return(organizationType);
                userService.Expect(x => x.GetOrganization("org1")).Return(null);
                userService.Expect(x => x.GetOrganization("org2")).Return(null);
                userService.Expect(x => x.GetOrganization("org3")).Return(null);
                userService.Expect(x => x.GetOrganization(Organization.RootCode)).Return(parentOrganization).Repeat.Times(3);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Organization));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(3, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].Contains("nombre"));
                Assert.IsTrue(importResult.WarningMessages[1].Contains("usuario"));

                Assert.AreEqual("Se han importado 1 de 3 organizaciones", importResult.WarningMessages[2]);
            }
        }

        [Test]
        public void ImportOrganization_EmptyCode_Error()
        {
            string xmlPath = "TestItems/organizations_emptyCode.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);
           
            using (mocks.Record())
            {
                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Organization));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(2, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].Contains("código"));
                
                Assert.AreEqual("Se han importado 0 de 1 organizaciones", importResult.WarningMessages[1]);
            }
        }

        /// <summary>
        /// El test intenta poner como padre de la org2, a una organización hija. También valida que exista la organización padre.
        /// </summary>
        [Test]        
        public void ImportOrganization_InvalidParent_Error()
        {
            string xmlPath = "TestItems/organizations_invalidParent.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var organizationType = new OrganizationType() { Code = OrganizationType.RootCode };

            var org1 = new Organization() { Code = "org1", Parent = null, OrganizationType = organizationType };
            var org2 = new Organization() { Code = "org2", Parent = org1, OrganizationType = organizationType };
            var org3 = new Organization() { Code = "org3", Parent = org2, OrganizationType = organizationType };
            var org4 = new Organization() { Code = "org4", Parent = org3, OrganizationType = organizationType };

            using (mocks.Record())
            {                
                userService.Expect(x => x.GetOrganization("org1")).Return(org1);
                userService.Expect(x => x.GetOrganization("InvalidOrganization")).Return(null);
                userService.Expect(x => x.GetOrganizationType(OrganizationType.RootCode)).IgnoreArguments().Return(organizationType).Repeat.Any();
                userService.Expect(x => x.GetOrganization("org2")).Return(org2);
                userService.Expect(x => x.GetOrganization("org3")).Return(org3);                
                userService.Expect(x => x.GetOrganization("org4")).Return(org4);                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(Organization));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(4, importResult.WarningMessages.Count);

                Assert.IsTrue(importResult.WarningMessages[0].Contains("organización"));                

                Assert.AreEqual("Se han importado/actualizado 1 de 4 organizaciones", importResult.WarningMessages[3]);
            }
        }
    }
}
