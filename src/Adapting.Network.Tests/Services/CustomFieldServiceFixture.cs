namespace Adapting.Network.Tests.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Application;
    using Adapting.Core.TestHelpers.Helpers;
    using Adapting.Core.Web.Settings;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Attributes;
    using Common.Culture;
    using Common.Data;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Metadata;
    using Common.Interfaces;
    using Common.Providers;
    using Common.Windsor;
    using Microsoft.Practices.ServiceLocation;
    using Network.Services;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class CustomFieldServiceFixture
    {
        private IServiceLocator locator;

        protected WindsorContainer Container;

        private MockRepository mocks;

        private IRepository<Field> fieldRepository;
        private IRepository<FieldValue> fieldValueRepository;
        private IRepository<Schema> sectionRepository;
        private IRepository<ListElement> listElementRepository;
        private IRepository<EntityTypeBase> entityTypeRepository;
        private IRepository<MasterList> masterListRepository;
        private IRepository<MasterListElement> masterListElementRepository;
        private IRepository<StaticContent> staticContentRepositroy;

        private CustomFieldService customFieldService;
        private IGlobalSettings globalSettings;
        private IConfigurationService configurationService;
        private CodeGenerationProvider codeGeneration;
        private Schema schema1, schema2;
        private OrganizationType organizationType1, organizationType2;
        private ICodeGenerator schemaCodeGenerator;

        [SetUp]
        public void Init()
        {
            mocks = new MockRepository();

            fieldRepository = mocks.StrictMock<IRepository<Field>>();
            fieldValueRepository = mocks.StrictMock<IRepository<FieldValue>>();
            sectionRepository = mocks.StrictMock<IRepository<Schema>>();
            listElementRepository = mocks.StrictMock<IRepository<ListElement>>();
            sectionRepository = mocks.StrictMock<IRepository<Schema>>();
            entityTypeRepository = mocks.StrictMock<IRepository<EntityTypeBase>>();
            masterListRepository = mocks.StrictMock<IRepository<MasterList>>();
            masterListElementRepository = mocks.StrictMock<IRepository<MasterListElement>>();
            staticContentRepositroy = mocks.StrictMock<IRepository<StaticContent>>();
            globalSettings = mocks.StrictMock<IGlobalSettings>();
            configurationService = mocks.StrictMock<IConfigurationService>();
            codeGeneration = new CodeGenerationProvider();

            var codeGenerator = mocks.DynamicMock<ICodeGenerator>();

            schemaCodeGenerator = mocks.DynamicMock<ICodeGenerator>();

            var generators = new List<Lazy<ICodeGenerator, ICodeGeneratorMetadata>>
                                 {
                                     new Lazy<ICodeGenerator, ICodeGeneratorMetadata>(() => codeGenerator,
                                                                                      new CodeGeneratorAttribute(
                                                                                          typeof (Field))
                                                                                          {Name = "BaseCodeGen"}),
                                                                                          
                                                                                             new Lazy<ICodeGenerator, ICodeGeneratorMetadata>(() => schemaCodeGenerator,
                                                                                      new CodeGeneratorAttribute(
                                                                                          typeof (Schema))
                                                                                          {Name = "BaseCodeGen"})
                                 };

            codeGeneration.Generators = generators;


            // Inicializar contenedor
            Container = new WindsorContainer(new XmlInterpreter());

            this.Container.Register(Component.For<IConfigurationService>().Instance(configurationService));
            this.Container.Register(Component.For<IGlobalSettings>().Instance(globalSettings));
            this.Container.Register(Component.For<CodeGenerationProvider>().Instance(codeGeneration));

            this.locator = new WindsorServiceLocator(Container);
            ServiceLocator.SetLocatorProvider(() => this.locator);

            customFieldService = new CustomFieldService(fieldRepository, fieldValueRepository, sectionRepository, listElementRepository, entityTypeRepository, masterListRepository, masterListElementRepository, staticContentRepositroy);
            customFieldService.CodeGenerationProvider = codeGeneration;

        }

        [Test]
        public void CanCreateGetAndDeleteFields()
        {
            Field f1 = new StringField { Name = new CultureString("<string default=\"es\"><value lang=\"es\">texto</value></string>") };
            Field f2 = new MemoField { Name = new CultureString("<string default=\"es\"><value lang=\"es\">memo</value></string>") };
            var fields = new List<Field> { f1, f2 };
            using (mocks.Record())
            {

                Expect.Call(fieldRepository.SaveOrUpdate(f1)).Return(f1);
                Expect.Call(fieldRepository.Get(1)).IgnoreArguments().Return(f2);
                Expect.Call(fieldRepository.FindAll()).Return(fields.AsQueryable());
                Expect.Call(() => fieldRepository.Delete(f2));
            }

            using (mocks.Playback())
            {
                var field1 = customFieldService.SaveField(f1);
                customFieldService.DeleteField(field1.Id);

                Assert.AreEqual(field1, f1);
            }
        }

        [Test]
        public void CanSaveGetAndDelete_FieldList_WithListElements()
        {
            var f1 = new ListField
                           {
                               Name = new CultureString("<string default=\"es\"><value lang=\"es\">Provincias</value></string>")
                           };

            var listElement1 = new ListElement { Value = new CultureString("<string default=\"es\"><value lang=\"es\">Alicante</value></string>") };
            var listElement2 = new ListElement { Value = new CultureString("<string default=\"es\"><value lang=\"es\">Castellón</value></string>") };
            var listElement3 = new ListElement { Value = new CultureString("<string default=\"es\"><value lang=\"es\">Valencia</value></string>") };

            f1.ListElements.Add(listElement1);
            f1.ListElements.Add(listElement2);
            f1.ListElements.Add(listElement3);

            var fields = new List<Field> { f1 };

            using (mocks.Record())
            {
                Expect.Call(listElementRepository.SaveOrUpdate(listElement1)).Return(listElement1);
                Expect.Call(listElementRepository.SaveOrUpdate(listElement2)).Return(listElement2);
                Expect.Call(listElementRepository.SaveOrUpdate(listElement3)).Return(listElement3);
                Expect.Call(fieldRepository.SaveOrUpdate(f1)).Return(f1);
                Expect.Call(fieldRepository.Get(1)).IgnoreArguments().Return(f1);
                Expect.Call(fieldRepository.FindAll()).Return(fields.AsQueryable()).Repeat.Twice();
                Expect.Call(() => fieldRepository.Delete(f1)).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                customFieldService.SaveListElement(listElement1);
                customFieldService.SaveListElement(listElement2);
                customFieldService.SaveListElement(listElement3);

                var field1 = (ListField)customFieldService.SaveField(f1);

                customFieldService.DeleteField(field1.Id);
                customFieldService.DeleteField(field1);

                Assert.AreEqual(field1, f1);
                Assert.AreEqual(3, field1.ListElements.Count);
            }
        }

        [Test]
        public void CanFindAllFieldValuesTests()
        {
            IList<FieldValue> expected = new List<FieldValue>();

            var fieldValue = new FieldValue();

            expected.Add(fieldValue);

            using (mocks.Record())
            {
                SetupResult.For(fieldValueRepository.FindAll()).Return(expected.AsQueryable());
            }

            using (mocks.Playback())
            {
                var fieldValues = customFieldService.FindAllFieldValues();

                Assert.AreEqual(fieldValues.ToList(), expected);
            }
        }


        [Test]
        public void CanCheckThanAnSchemaExistsInAHierarchicalType()
        {
            var schema1 = new Schema { Code = "schema1" };
            var schema2 = new Schema { Code = "schema2" };

            var organizationTypeParent = new OrganizationType { Code = "org1", Name = new CultureString("es", "org1") };
            var organizationTypeChild = new OrganizationType { Code = "org2", Name = new CultureString("es", "org2") };

            organizationTypeParent.AddChildren(organizationTypeChild);
            organizationTypeParent.AddSchema(schema1);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                Assert.IsFalse(customFieldService.ExistsSchema(organizationTypeParent as EntityTypeBase, schema2));

                Assert.IsTrue(customFieldService.ExistsSchema(organizationTypeChild as EntityTypeBase, schema1));
            }
        }

        [Test]
        public void FindAllSchemas_SubclassICompositeEntityType_ReturnsListSchemas()
        {
            var parentSchema = new Schema { Code = "sc1" };
            var childSchema = new Schema { Code = "sc2" };

            var parentOrganizationType = new OrganizationType { Code = "1", Name = new CultureString("es", "Parent") };
            parentOrganizationType.AddSchema(parentSchema);

            var organizationType = new OrganizationType { Code = "1.1", Name = new CultureString("es", "Children") };
            organizationType.AddSchema(childSchema);

            parentOrganizationType.AddChildren(organizationType);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var algo = organizationType as EntityTypeBase;

                var result = this.customFieldService.FindAllSchemas(algo);

                Assert.AreEqual(2, result.Count);
                Assert.Contains(childSchema, result.ToList());
                Assert.Contains(parentSchema, result.ToList());
            }
        }

        [Test]
        public void FindAllSchemas_SubclassNoICompositeEntityType_ReturnsListSchemas()
        {
            var childSchema = new Schema { Code = "sc2" };

            var userType = new UserType { Code = "1.1", Name = new CultureString("es", "UserType") };
            userType.AddSchema(childSchema);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var entityType = userType as EntityTypeBase;

                var result = this.customFieldService.FindAllSchemas(entityType);

                Assert.AreEqual(1, result.Count);
                Assert.Contains(childSchema, result.ToList());
            }
        }

        [Test]
        public void CanDeleteMasterListElement_BelongToField_False()
        {
            var masterListElement = new MasterListElement { Code = "AB" };

            var masterListField = new MasterListField { Code = "fmaster" };

            var fieldValue = new FieldValue { Field = masterListField, Value = "AB" };

            using (mocks.Record())
            {
                Expect.Call(masterListElementRepository.Get(240)).Return(masterListElement);

                Expect.Call(fieldValueRepository.FindAll()).Return(new List<FieldValue> { fieldValue }.AsQueryable());
            }
            using (mocks.Playback())
            {
                var result = customFieldService.CanDeleteMasterListElement(240);

                Assert.IsFalse(result);
            }
        }

        [Test]
        public void CanDeleteMasterListElement_NoBelongToAnyField_True()
        {
            var masterListElement = new MasterListElement { Code = "AB" };

            var masterListField = new MasterListField { Code = "fmaster" };

            var fieldValue = new FieldValue { Field = masterListField, Value = "ABC" };

            using (mocks.Record())
            {
                Expect.Call(masterListElementRepository.Get(240)).Return(masterListElement);

                Expect.Call(fieldValueRepository.FindAll()).Return(new List<FieldValue> { fieldValue }.AsQueryable());
            }
            using (mocks.Playback())
            {
                var result = customFieldService.CanDeleteMasterListElement(240);

                Assert.IsTrue(result);
            }
        }

        [Test]
        public void CanDeleteMasterListElement_BelongToCascadeField_False()
        {
            var masterListElement = new MasterListElement { Code = "AB" };

            var masterListField = new MasterListField { Code = "fmaster" };

            var fieldValue = new FieldValue { Field = masterListField, Value = "ES,AB" };

            using (mocks.Record())
            {
                Expect.Call(masterListElementRepository.Get(240)).Return(masterListElement);

                Expect.Call(fieldValueRepository.FindAll()).Return(new List<FieldValue> { fieldValue }.AsQueryable());
            }
            using (mocks.Playback())
            {
                var result = customFieldService.CanDeleteMasterListElement(240);

                Assert.IsFalse(result);
            }
        }

        [Test]
        public void CanDeleteMasterListElement_NoBelongToCascadeField_True()
        {
            var masterListElement = new MasterListElement { Code = "AB" };

            var masterListField = new MasterListField { Code = "fmaster" };

            var fieldValue = new FieldValue { Field = masterListField, Value = "ES,VA" };

            using (mocks.Record())
            {
                Expect.Call(masterListElementRepository.Get(240)).Return(masterListElement);

                Expect.Call(fieldValueRepository.FindAll()).Return(new List<FieldValue> { fieldValue }.AsQueryable());
            }
            using (mocks.Playback())
            {
                var result = customFieldService.CanDeleteMasterListElement(240);

                Assert.IsTrue(result);
            }
        }

        /// <summary>
        /// Crear una copia de un esquema de metadatos sin tipo y sin campos.
        /// Resultado: Crea y guarda la copia del esquema y le añade (copy) al código y  al nombre
        /// </summary>
        [Test]
        public void CreateAndSaveSchemaCopy_SchemaWithoutFields_ReturnsSchemaCopy()
        {
            CreateTestData();

            string expectedCode = string.Format("{0}(copy)", schema2.Code);
            using (mocks.Record())
            {
                Expect.Call(this.globalSettings.SchemasCodeGenerator).Return("BaseCodeGen");
                Expect.Call(this.schemaCodeGenerator.Generate(null)).IgnoreArguments().Return(expectedCode);

                Expect.Call(this.sectionRepository.SaveOrUpdate(null)).IgnoreArguments();
                Expect.Call(this.sectionRepository.FindAll()).Return(new List<Schema>() { schema1, schema2 }.AsQueryable()).Repeat.Twice();
            }

            using (mocks.Playback())
            {
                var copy = this.customFieldService.CreateAndSaveSchemaCopy(schema2);

                Assert.AreEqual(copy.Name.SingleString, string.Format("{0}(copy)", schema2.Name.SingleString));
                Assert.AreEqual(copy.Code, expectedCode);

            }
        }



        /// <summary>
        /// Crear una copia de un esquema de metadatos con metadatos.
        /// Resultado: Una copia del esquema con una copia de los metadatos.
        /// </summary>
        [Test]
        public void CreateAndSaveSchemaCopy_SchemaWithFields_ReturnsSchemaCopy()
        {
            CreateTestData();

            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };

            schema1.AddField(intField);

            string expectedCode = string.Format("{0}(copy)", schema1.Code);

            using (mocks.Record())
            {
                Expect.Call(this.globalSettings.SchemasCodeGenerator).Return("BaseCodeGen");
                Expect.Call(this.schemaCodeGenerator.Generate(null)).IgnoreArguments().Return(expectedCode);

                Expect.Call(this.sectionRepository.SaveOrUpdate(null)).IgnoreArguments();
                Expect.Call(this.sectionRepository.FindAll()).Return(new List<Schema>() { schema1, schema2 }.AsQueryable()).Repeat.Twice();

                Expect.Call(this.globalSettings.FieldsCodeGenerator).Return("BaseCodeGen");
                Expect.Call(this.fieldRepository.FindAll()).IgnoreArguments().Return(new List<Field>().AsQueryable()).Repeat.Twice();
                Expect.Call(this.fieldRepository.SaveOrUpdate(null)).IgnoreArguments().Return(new IntField());

            }

            using (mocks.Playback())
            {
                var copy = this.customFieldService.CreateAndSaveSchemaCopy(schema1);

                Assert.AreEqual(3, copy.Position);
                Assert.AreEqual(1, copy.Types.Count);
            }
        }

        ///// <summary>
        ///// HasSchemaVisibleFields -> Comprueba que el usuario puede ver el esquema porque tiene 1 metadato visible y 2 q no son visibles
        ///// </summary>
        [Test]
        public void HasSchemaVisibleFields_UserIsAdmin_ReturnTrue()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() {Code = Role.Admin, Name = "Admin"};
            var gerente = new Role() {Code = "Ger", Name = "Gerente"};
            user.Roles.Add(admin);
            user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(admin);

            var intField1 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField1.ViewRoles.Add(gerente);
            
            var intField2 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField2.ViewRoles.Add(gerente);

            schema1.AddField(intField);
            schema1.AddField(intField1);
            schema1.AddField(intField2);

            using (mocks.Record())
            {
                
            }

            using (mocks.Playback())
            {
                var result = customFieldService.HasSchemaVisibleFields(schema1, false);

                Assert.IsTrue(result);
            }
        }

        /// <summary>
        /// Comprueba que un usuario que solo es admin, no pueda ver un esquema q contiene metadatos que solo puede ver un rol gerente
        /// </summary>
        [Test]
        public void HasSchemaVisibleFields_UserIsAdmin_ReturnFalse()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() { Code = Role.Admin, Name = "Admin" };
            var gerente = new Role() { Code = "Ger", Name = "Gerente" };
            user.Roles.Add(admin);
            

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(gerente);

            var intField1 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField1.ViewRoles.Add(gerente);

            var intField2 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField2.ViewRoles.Add(gerente);

            schema1.AddField(intField);
            schema1.AddField(intField1);
            schema1.AddField(intField2);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var result = customFieldService.HasSchemaVisibleFields(schema1, false);

                Assert.IsFalse(result);
            }
        }

        /// <summary>
        /// Comprueba que un usuario que solo es admin y gerente,  pueda ver un esquema q contiene metadatos que solo puede ver un rol gerente
        /// </summary>
        [Test]
        public void HasSchemaVisibleFields_UserIsAdminAndGerente_ReturnTrue()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() { Code = Role.Admin, Name = "Admin" };
            var gerente = new Role() { Code = "Ger", Name = "Gerente" };
            user.Roles.Add(admin);
            user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(gerente);

            var intField1 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField1.ViewRoles.Add(gerente);

            var intField2 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField2.ViewRoles.Add(gerente);

            schema1.AddField(intField);
            schema1.AddField(intField1);
            schema1.AddField(intField2);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var result = customFieldService.HasSchemaVisibleFields(schema1, false);

                Assert.IsTrue(result);
            }
        }

        /// <summary>
        /// Comprueba que un usuario que solo es admin,  pueda ver un esquema q contiene un metadato que puede ver el rol admin
        /// </summary>
        [Test]
        public void HasSchemaVisibleFields_UserIsAdminAndMetadataHasAdminInViewRoles_ReturnTrue()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() { Code = Role.Admin, Name = "Admin" };
            var gerente = new Role() { Code = "Ger", Name = "Gerente" };
            user.Roles.Add(admin);
            //user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(gerente);

            var intField1 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField1.ViewRoles.Add(gerente);
            intField1.ViewRoles.Add(admin);

            var intField2 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField2.ViewRoles.Add(gerente);

            schema1.AddField(intField);
            schema1.AddField(intField1);
            schema1.AddField(intField2);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var result = customFieldService.HasSchemaVisibleFields(schema1, false);

                Assert.IsTrue(result);
            }
        }

        /// <summary>
        /// Comprueba que un usuario que solo es admin y gerente,  pueda ver un esquema q contiene un metadato que puede editar el rol admin
        /// </summary>
        [Test]
        public void HasSchemaVisibleFields_EditMode_UserIsAdminAndMetadataHasAdminInViewRoles_ReturnTrue()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() { Code = Role.Admin, Name = "Admin" };
            var gerente = new Role() { Code = "Ger", Name = "Gerente" };
            user.Roles.Add(admin);
            user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(gerente);
            intField.EditRoles.Add(admin);

            var intField1 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField1.ViewRoles.Add(gerente);
            intField1.ViewRoles.Add(admin);
            intField1.EditRoles.Add(gerente);

            var intField2 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField2.ViewRoles.Add(gerente);
            intField1.EditRoles.Add(gerente);

            schema1.AddField(intField);
            schema1.AddField(intField1);
            schema1.AddField(intField2);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                //En modo visible
                var result = customFieldService.HasSchemaVisibleFields(schema1, true);

                Assert.IsTrue(result);
            }
        }

        /// <summary>
        /// Comprueba que un usuario que solo es admin y gerente,  pueda ver un esquema q contiene un metadato que no puede editar pero que si puede ver el rol admin
        /// </summary>
        [Test]
        public void HasSchemaVisibleFields_EditMode_UserIsAdmin_ReturnTrue()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() { Code = Role.Admin, Name = "Admin" };
            var gerente = new Role() { Code = "Ger", Name = "Gerente" };
            user.Roles.Add(admin);
            //user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(gerente);
            intField.EditRoles.Add(gerente);

            var intField1 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField1.ViewRoles.Add(gerente);
            intField1.ViewRoles.Add(admin);
            intField1.EditRoles.Add(gerente);

            var intField2 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField2.ViewRoles.Add(gerente);
            intField1.EditRoles.Add(gerente);

            schema1.AddField(intField);
            schema1.AddField(intField1);
            schema1.AddField(intField2);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                //En modo visible
                var result = customFieldService.HasSchemaVisibleFields(schema1, true);

                Assert.True(result);
            }
        }



        /// <summary>
        /// Comprueba que un usuario que solo  gerente,  no pueda ver un esquema q contiene un metadato que puede ver el rol gerente pero que no son destacados.
        /// </summary>
        [Test]
        public void HasSchemaVisibleFields_Feature_UserIsGerente_ReturnFalse()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() { Code = Role.Admin, Name = "Admin" };
            var gerente = new Role() { Code = "Ger", Name = "Gerente" };
            //user.Roles.Add(admin);
            user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(gerente);
            intField.EditRoles.Add(gerente);

            var intField1 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField1.ViewRoles.Add(gerente);
            intField1.ViewRoles.Add(admin);
            intField1.EditRoles.Add(gerente);

            var intField2 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField2.ViewRoles.Add(gerente);
            intField1.EditRoles.Add(gerente);

            schema1.AddField(intField);
            schema1.AddField(intField1);
            schema1.AddField(intField2);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                //En modo visible y destacados.
                var result = customFieldService.HasSchemaVisibleFields(schema1,false,true);

                Assert.IsFalse(result);
            }
        }

        /// <summary>
        /// Comprueba que un usuario que solo  gerente,  no pueda ver un esquema q contiene un metadato que puede ver el rol gerente pero que no son destacados.
        /// </summary>
        [Test]
        public void HasSchemaVisibleFields_Feature_UserIsGerente_ReturnTrue()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() { Code = Role.Admin, Name = "Admin" };
            var gerente = new Role() { Code = "Ger", Name = "Gerente" };
            //user.Roles.Add(admin);
            user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(admin);
            intField.EditRoles.Add(admin);

            var intField1 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField"), Featured = true};
            intField1.ViewRoles.Add(gerente);
            intField1.ViewRoles.Add(admin);
            intField1.EditRoles.Add(gerente);

            var intField2 = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField2.ViewRoles.Add(admin);
            intField1.EditRoles.Add(admin);

            schema1.AddField(intField);
            schema1.AddField(intField1);
            schema1.AddField(intField2);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                //En modo visible y destacados.
                var result = customFieldService.HasSchemaVisibleFields(schema1, false, true);

                Assert.IsTrue(result);
            }
        }

        /// <summary>
        /// Comprueba que un usuario que es admin no puede ver un metadato que solo puede ver y editar un gerente.
        /// </summary>
        [Test]
        public void CheckFieldAccess_UserIsAdmin_ReturnFalse()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            var admin = new Role() { Code = Role.Admin, Name = "Admin" };
            var gerente = new Role() { Code = "Ger", Name = "Gerente" };
            user.Roles.Add(admin);
            //user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(gerente);
            intField.EditRoles.Add(gerente);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                //En modo visible
                var result = customFieldService.CheckFieldAccess(principal,intField);

                Assert.IsFalse(result);
            }
        }

        /// <summary>
        /// Comprueba que un usuario que solo tiene el rol _ALL_ puede ver un metadato.
        /// </summary>
        [Test]
        public void CheckFieldAccess_FieldHasAllViewPermission_ReturnTrue()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };

            //var admin = new Role() { Code = Role.Admin, Name = "Admin" };
           
            var roleAll = new Role() {Code = Role.All, Name = "Todos"};

            //user.Roles.Add(admin);
            //user.Roles.Add(gerente);

            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };
            intField.ViewRoles.Add(roleAll);
            intField.EditRoles.Add(roleAll);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                //En modo visible
                var result = customFieldService.CheckFieldAccess(principal, intField);

                Assert.IsTrue(result);
            }
        }

        /// <summary>
        /// Comprueba que el usuario partner siempre pueda ver un esquema sin importar los roles que puede ver los metadatos del esquema.
        /// </summary>
        [Test]
        public void HasSchemaVisibleFields_UserIsPartner_ReturnTrue()
        {
            CreateTestData();

            //Establecemos el usuario con el que se ejecuta la acción.
            var user = new User() { UserName = "partner" };
            user.Roles.Add(new Role() { Code = Role.Partner, Name = "Partner" });
            var principal = new UserPrincipal(user);
            FakeHttpRequest.SetHttpContextWithFakeRequest("localhost", "ecm", principal);

            //Definimos los metadatos del esquema
            var intField = new IntField() { Code = "2123", Name = new CultureString("es", "IntField") };

            schema1.AddField(intField);

            using (mocks.Record())
            {

            }

            using (mocks.Playback())
            {
                var result = customFieldService.HasSchemaVisibleFields(schema1, true);

                Assert.IsTrue(result);

                var result1 = customFieldService.HasSchemaVisibleFields(schema1, false);

                Assert.IsTrue(result1);
            }
        }

        void CreateTestData()
        {
            schema1 = new Schema { Code = "schema1", Name = new CultureString("es", "Schema1"), Hidden = false, IsProtected = false, Position = 1, Entity = "organization" };
            schema2 = new Schema { Code = "schema2", Name = new CultureString("es", "Schema1"), Hidden = false, IsProtected = false, Position = 2, Entity = "organization" };

            organizationType1 = new OrganizationType { Code = "org1", Name = new CultureString("es", "org1") };
            organizationType2 = new OrganizationType { Code = "org2", Name = new CultureString("es", "org2") };

            organizationType1.AddChildren(organizationType2);
            organizationType1.AddSchema(schema1);
        }

        [TearDown]
        public void End()
        {
            mocks.VerifyAll();

            FakeHttpRequest.RestoreHttpContext();
        }

    }
}
