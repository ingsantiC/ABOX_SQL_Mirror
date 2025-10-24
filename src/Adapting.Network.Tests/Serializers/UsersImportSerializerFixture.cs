namespace Adapting.Network.Tests.Serializers
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.IO;
    using System.Linq;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Metadata;
    using Common.Culture;
    using Network.Serializers;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class UsersImportSerializerFixture : ImportSerializerFixture
    {
             
        [SetUp]
        public void Setup()
        {
            var catalog = new AggregateCatalog(new AssemblyCatalog(typeof(UsersImportSerializer).Assembly));

            container = new CompositionContainer(catalog);          

            batch.AddPart(container);            
        }

        [Test]
        public void Compose_ImportSerilizers()
        {
            container.Compose(batch);

            Assert.That(this.ImportSerializers, Is.Not.Null);
            Assert.That(this.ImportSerializers.Count(), Is.GreaterThan(0));
        }

        [Test]
        public void GetImportSerializer_TypeofUser_ReturnsUserSerializer()
        {

            container.Compose(batch);

            importProvider.ImportSerializers = this.ImportSerializers;

            var serializer = this.importProvider.GetImporter(typeof(User));

            Assert.IsAssignableFrom(typeof(UsersImportSerializer), serializer);
        }

        [Test]
        public void ImportUsers_ValidXml_InsertUsers()
        {
            container.Compose(batch);

            string xmlPath = "TestItems/usersToImport.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var userType = new UserType { Code = "INT" };

            var role1 = new Role { Code = "ADV", UserTypes = new List<UserType> { userType } };
            var role2 = new Role { Code = "RES", UserTypes = new List<UserType> { userType } };

            var organization1 = new Organization { Code = "org1" };

            var field1 = new StringField { Code = "campo1" };

            using (mocks.Record())
            {
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUserType("INT")).IgnoreArguments().Return(userType);
                userService.Expect(x => x.GetRole("ADV")).Return(role1);
                userService.Expect(x => x.GetOrganization("org1")).Return(organization1).Repeat.Any();
                userService.Expect(x => x.GetUserGroup("g1")).Return(null).Repeat.Any();
                customFieldService.Expect(x => x.GetField(null)).IgnoreArguments().Return(field1);
                userService.Expect(x => x.GetRole("RES")).Return(role2);                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(User));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado 3 de 3 usuarios", importResult.WarningMessages[0]);
            }
        }

        [Test]
        public void ImportUsers_ExceededPassiveUsers_NoInsertUser()
        {
            container.Compose(batch);

            string xmlPath = "TestItems/usersToImport.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var userType = new UserType { Code = "INT" };

            var organization1 = new Organization { Code = "org1" };

            using (mocks.Record())
            {
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUserType("INT")).IgnoreArguments().Return(userType);               
                userService.Expect(x => x.GetOrganization("org1")).Return(organization1).Repeat.Any();
                userService.Expect(x => x.GetUserGroup("g1")).Return(null).Repeat.Any();
                userService.Expect(x => x.IsMaxActiveUsersLicenceExceeded()).Return(true);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(User));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.AreEqual(4, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado 0 de 3 usuarios", importResult.WarningMessages[importResult.WarningMessages.Count-1]);
            }
        }

        [Test]
        public void ImportUsers_UnexistingRole_Error()
        {
            container.Compose(batch);

            string xmlPath = "TestItems/usersToImport.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var userType = new UserType { Code = "INT" };

            var role1 = new Role { Code = "ADV", UserTypes = new List<UserType> { userType } };

            var organization1 = new Organization { Code = "org1" };

            var field1 = new StringField { Code = "campo1" };

            using (mocks.Record())
            {
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUserType("INT")).IgnoreArguments().Return(userType);
                userService.Expect(x => x.GetRole("ADV")).Return(role1);
                userService.Expect(x => x.GetOrganization("org1")).Return(organization1).Repeat.Any();
                userService.Expect(x => x.GetUserGroup("g1")).Return(null).Repeat.Any();
                customFieldService.Expect(x => x.GetField(null)).IgnoreArguments().Return(field1);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(User));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult);

                Assert.IsNotNull(importResult.WarningMessages);

                Assert.AreEqual(2, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado 2 de 3 usuarios", importResult.WarningMessages[1]);
            }
        }

        [Test]
        public void ImportUsers_RoleIsNotOfUserType_Error()
        {
            container.Compose(batch);

            string xmlPath = "TestItems/usersToImport.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var userType = new UserType { Code = "INT", Name = new CultureString("es", "Interno") };

            var role1 = new Role { Code = "ADV", UserTypes = new List<UserType> { userType } };
            var role2 = new Role { Code = "RES", UserTypes = new List<UserType>() };

            var field1 = new StringField { Code = "campo1" };

            var organization1 = new Organization { Code = "org1" };

            using (mocks.Record())
            {
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUserType("INT")).IgnoreArguments().Return(userType);
                userService.Expect(x => x.GetRole("ADV")).Return(role1);
                userService.Expect(x => x.GetOrganization("org1")).Return(organization1).Repeat.Any();
                userService.Expect(x => x.GetUserGroup("g1")).Return(null).Repeat.Any();
                customFieldService.Expect(x => x.GetField(null)).IgnoreArguments().Return(field1);
                userService.Expect(x => x.GetRole("RES")).Return(role2);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(User));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult.WarningMessages);

                Assert.AreEqual(2, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado 2 de 3 usuarios", importResult.WarningMessages[1]);
            }
        }

        [Test]
        public void ImportUsers_NoUserNameOrEmail_Error()
        {
            container.Compose(batch);

            string xmlPath = "TestItems/usersToImportWithErrors.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var userType = new UserType { Code = "INT", Name = new CultureString("es", "Interno") };

            var role1 = new Role { Code = "ADV", UserTypes = new List<UserType> { userType } };
           
            var organization1 = new Organization { Code = "org1" };

            using (mocks.Record())
            {
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUserType("INT")).IgnoreArguments().Return(userType);
                userService.Expect(x => x.GetRole("ADV")).Return(role1);
                userService.Expect(x => x.GetOrganization("org1")).Return(organization1).Repeat.Any();
                userService.Expect(x => x.GetUserGroup("g1")).Return(null).Repeat.Any();                
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(User));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult.WarningMessages);

                Assert.AreEqual(4, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado 1 de 3 usuarios", importResult.WarningMessages[importResult.WarningMessages.Count-1]);
            }
        }

        [Test]
        public void ImportUsers_InvalidLogOnExpirationDate_Error()
        {
            container.Compose(batch);

            string xmlPath = "TestItems/usersToImportWithErrors.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var userType = new UserType { Code = "INT", Name = new CultureString("es", "Interno") };

            var role1 = new Role { Code = "ADV", UserTypes = new List<UserType> { userType } };

            var organization1 = new Organization { Code = "org1" };

            using (mocks.Record())
            {
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUserType("INT")).IgnoreArguments().Return(userType);
                userService.Expect(x => x.GetRole("ADV")).Return(role1);
                userService.Expect(x => x.GetOrganization("org1")).Return(organization1).Repeat.Any();
                userService.Expect(x => x.GetUserGroup("g1")).Return(null).Repeat.Any();
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(User));

                var importResult = serializer.Deserialize(xmlStream, false, string.Empty, 0, 0);

                Assert.IsNotNull(importResult.WarningMessages);

                Assert.AreEqual(4, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado 1 de 3 usuarios", importResult.WarningMessages[3]);
            }
        }

        [Test]
        public void ImportUsers_UpdateExistingUser_Ok()
        {
            container.Compose(batch);

            string xmlPath = "TestItems/usersToImport.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var userType = new UserType { Code = "INT", Name = new CultureString("es", "Interno") };

            var role1 = new Role { Code = "ADV", UserTypes = new List<UserType> { userType } };
            var role2 = new Role { Code = "RES", UserTypes = new List<UserType> { userType } };

            var organization1 = new Organization { Code = "org1" };

            var field1 = new StringField { Code = "campo1" };

            using (mocks.Record())
            {
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUserType("INT")).IgnoreArguments().Return(userType);
                userService.Expect(x => x.GetRole("ADV")).Return(role1);
                userService.Expect(x => x.GetOrganization("org1")).Return(organization1).Repeat.Any();
                userService.Expect(x => x.GetUserGroup("g1")).Return(null).Repeat.Any();
                customFieldService.Expect(x => x.GetField(null)).IgnoreArguments().Return(field1);
                userService.Expect(x => x.GetRole("RES")).Return(role2);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(User));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult.WarningMessages);

                Assert.AreEqual(1, importResult.WarningMessages.Count);

                Assert.AreEqual("Se han importado/actualizado 3 de 3 usuarios", importResult.WarningMessages[0]);
            }
        }

        [Test]
        public void ImportUsers_UpdateExistingUser_CantChangeUserType()
        {
            container.Compose(batch);

            string xmlPath = "TestItems/usersToImport.xml";

            var xmlStream = new FileStream(xmlPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var userType = new UserType() { Code = "EXT", Name = new CultureString("es", "Interno") };

            var role1 = new Role() { Code = "ADV", UserTypes = new List<UserType>() { userType } };
            var role2 = new Role() { Code = "RES", UserTypes = new List<UserType>() { userType } };

            var organization1 = new Organization() { Code = "org1" };

            var user = new User() { UserName = "mferreira", Roles = new List<Role>() { role1 }, UserType = userType };

            var field1 = new StringField() { Code = "campo1" };

            using (mocks.Record())
            {
                userService.Expect(x => x.GetUser("mferreira")).Return(user);
                userService.Expect(x => x.GetUserByMail("c.millan@adapting.com")).IgnoreArguments().Return(null);
                userService.Expect(x => x.GetUserType("EXT")).IgnoreArguments().Return(userType);
                userService.Expect(x => x.GetRole("ADV")).Return(role1);
                userService.Expect(x => x.GetOrganization("org1")).Return(organization1).Repeat.Any();
                userService.Expect(x => x.GetUserGroup("g1")).Return(null).Repeat.Any();
                customFieldService.Expect(x => x.GetField(null)).IgnoreArguments().Return(field1);
                userService.Expect(x => x.GetRole("RES")).Return(role2);
            }

            using (mocks.Playback())
            {
                importProvider.ImportSerializers = this.ImportSerializers;

                var serializer = importProvider.GetImporter(typeof(User));

                var importResult = serializer.Deserialize(xmlStream, true, string.Empty, 0, 0);

                Assert.IsNotNull(importResult.WarningMessages);

                Assert.AreEqual(2, importResult.WarningMessages.Count);                
            }
        }
    }
}
