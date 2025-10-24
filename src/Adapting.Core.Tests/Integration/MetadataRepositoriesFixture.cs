namespace Adapting.Core.Tests.Integration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using Common.Culture;
    using Common.Data;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Metadata;
    using Microsoft.Practices.ServiceLocation;
    using NUnit.Framework;

    [Category("NHibernate")]
    [TestFixture]
    public class MetadataRepositoriesFixture : CoreRepositoryFixtureBase
    {
        //private IRepository<FieldFormat> fieldFormatRepository;
        private IRepository<Field> fieldRepository;
        private IRepository<FieldValue> fieldValueRepository;
        private IRepository<Schema> schemaRepository;        
        private IRepository<OrganizationType> organizationTypeRepository;
        private IRepository<ListElement> listElementRepository;
        private IRepository<StaticContent> staticContentRepository; 
        private IRepository<User> userRepository;
        private IRepository<EntityTypeBase> userTypeRepository;
        private IRepository<Organization> organizationRepository;
        private IRepository<MasterList> masterListRepository;
        private IRepository<MasterListElement> masterListElementRepository;

        private Guid userTypeId1;

        private Guid userId;
        private Guid organizationId;

        protected override void Setup()
        {
            //fieldFormatRepository = ServiceLocator.Current.GetInstance<IRepository<FieldFormat>>();
            this.fieldRepository = ServiceLocator.Current.GetInstance<IRepository<Field>>();
            this.fieldValueRepository = ServiceLocator.Current.GetInstance<IRepository<FieldValue>>();
            this.listElementRepository = ServiceLocator.Current.GetInstance<IRepository<ListElement>>();
            this.userRepository = ServiceLocator.Current.GetInstance<IRepository<User>>();
            this.userTypeRepository = ServiceLocator.Current.GetInstance<IRepository<EntityTypeBase>>();
            this.organizationRepository = ServiceLocator.Current.GetInstance<IRepository<Organization>>();
            this.schemaRepository = ServiceLocator.Current.GetInstance<IRepository<Schema>>();
            this.organizationTypeRepository = ServiceLocator.Current.GetInstance<IRepository<OrganizationType>>();
            this.masterListRepository = ServiceLocator.Current.GetInstance<IRepository<MasterList>>();
            this.masterListElementRepository = ServiceLocator.Current.GetInstance<IRepository<MasterListElement>>();
            this.staticContentRepository = ServiceLocator.Current.GetInstance<IRepository<StaticContent>>();

            this.userTypeId1 = new Guid();
        }

        /// <summary>
        /// #1175 - Falla la inserción de valores largos de metadatos
        /// </summary>
        [Test]
        public void Field_WithLongValues_DoesNotFail()
        {
            var field1 = new MemoField { Code = "field1", Name = new CultureString("<string default=\"es\"><value lang=\"es\">field 1</value></string>"),Description = new CultureString("es_ES","Description") };

            var value = new FieldValue
                            {
                                Field = field1,
                                Value =
                                    "012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789"
                            };

            fieldRepository.SaveOrUpdate(field1);
            fieldValueRepository.SaveOrUpdate(value);

            fieldValueRepository.Delete(value);
            fieldRepository.Delete(field1);
        }


        /// <summary>
        /// #1175 - Falla la inserción de valores largos de metadatos
        /// </summary>
        [Test]
        public void Field_WithVeryLongValues_DoesNotFail()
        {
            var field1 = new MemoField { Code = "field1", Name = new CultureString("<string default=\"es\"><value lang=\"es\">field 1</value></string>"), Description = new CultureString("es_ES", "Description") };

            const string longValue = "012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890123456789";
            
            var sb = new StringBuilder();

            for (int i=0; i<30; i++)
            {
                sb.Append(longValue);
            }


            var value = new FieldValue
                            {
                                Field = field1,
                                Value =sb.ToString()
                   
                            };

            fieldRepository.SaveOrUpdate(field1);
            fieldValueRepository.SaveOrUpdate(value);

            fieldValueRepository.Delete(value);
            fieldRepository.Delete(field1);
        }


        [Test]
        public void CanDeleteSingleField()
        {
            var field1 = new BooleanField { Code = "field1", Name = new CultureString("<string default=\"es\"><value lang=\"es\">field 1</value></string>"), Description = new CultureString("es_ES", "Description") };
            var field2 = new BooleanField { Code = "field2", Name = new CultureString("<string default=\"es\"><value lang=\"es\">field 2</value></string>"), Description = new CultureString("es_ES", "Description") };

            this.fieldRepository.SaveOrUpdate(field1);
            this.fieldRepository.SaveOrUpdate(field2);

            var schema = new Schema { Code = "section1", Name = new CultureString("es","schema 1"), Entity = "user"};

            schema.AddField(field1);
            schema.AddField(field2);

            this.schemaRepository.SaveOrUpdate(schema);

            var fieldValue = new FieldValue { Field = field1, Value = "valor1" };

            this.fieldValueRepository.SaveOrUpdate(fieldValue);
            
            Assert.AreEqual(2, schema.Fields.Count);

            var field = schema.Fields[0];

            foreach (var value in this.fieldValueRepository.FindAll())
            {
                if (value.Field == field)
                {
                    this.fieldValueRepository.Delete(value);
                }
            }

            foreach (var s in this.schemaRepository.FindAll())
            {
                s.Fields.Remove(field);
            }

            this.fieldRepository.Delete(field);
            
            Assert.AreEqual(1, schema.Fields.Count);

            // Dejo la BD como estaba antes de empezar este test
            this.schemaRepository.Delete(schema);
        }

        [Test]
        public void FieldRepository()
        {
            IList<Field> fields = this.fieldRepository.FindAll().ToList();
            Field field1 = this.fieldRepository.Get(1);

            Assert.AreEqual(8, fields.Count);
            Assert.IsNotNull(field1);

            Assert.IsNotNull(field1.Schema);
        }

        [Test]
        public void FieldValueRepository()
        {
            IList<FieldValue> values = this.fieldValueRepository.FindAll().ToList();
            FieldValue value1 = this.fieldValueRepository.Get(1);

            Assert.AreEqual(2, values.Count);
            Assert.IsNotNull(value1);

            Assert.AreEqual("valorCampo1", value1.Value);
        }

        [Test]
        public void ListElementRepository()
        {
            IList<ListElement> listElements = this.listElementRepository.FindAll().ToList();
            ListElement listElement1 = this.listElementRepository.Get(1);            

            Assert.AreEqual(3, listElements.Count);
            Assert.IsNotNull(listElement1);
            Assert.AreEqual("valor1", listElement1.Value.ToString("es-ES"));

            var fields = this.fieldRepository.FindAll();

            foreach (var field in fields)
            {
                if (field.Type == FieldType.List)
                {
                    var listField = (ListField) field;

                    Assert.Greater(listField.ListElements.Count, 0);
                }
            }
        }

        [Test]
        public void SchemaHasFields()
        {
            Schema schema1 = this.schemaRepository.Get(1);
            Schema schema2 = this.schemaRepository.Get(2);

            Assert.IsNotNull(schema1);
            Assert.AreEqual(3, schema1.Fields.Count);
            Assert.IsNotNull(schema2);
            Assert.AreEqual(4, schema2.Fields.Count);
        }

        [Test]
        public void CanFilterByUserSections()
        {
            var userType = this.userTypeRepository.FindAll().ToList();

            Assert.That(userType[0].Schemas.Count, Is.GreaterThan(0));
        }

        [Test]
        public void UserHasFieldValues()
        {            
            var user = this.userRepository.Get(userId);
            var organization = this.organizationRepository.Get(organizationId);

            Assert.AreEqual(1, user.Content.FieldValues.Count);            
            Assert.AreEqual(1, organization.Content.FieldValues.Count);            
        }

        [Test]
        public void UserTypeHasSectionsWithFields()
        {
            var userType = this.userTypeRepository.FindAll().ToList()[0];

            Assert.AreEqual("Interno", userType.Name.ToString(Thread.CurrentThread.CurrentCulture.Name));
            Assert.AreEqual(2, userType.Schemas.Count);
            Assert.AreEqual(3, userType.Schemas[0].Fields.Count);
        }

        [Test]
        public void CanUpdateUserWithCustomFields()
        {
            var user = this.userRepository.Get(this.userId);
            Assert.Greater(user.Content.FieldValues.Count, 0);
            Assert.Greater(user.Organizations.Count, 0);

            user.UserName = "user2";
            this.userRepository.SaveOrUpdate(user);
        }

        [Test]
        public void CanSetHierarchycalMasterList()
        {
            var masterPaises = new MasterList { Name = "Paises", Code = "PS" };
            this.masterListRepository.SaveOrUpdate(masterPaises);

            var masterProvincias = new MasterList { Name = "Provincias de España", Code = "PROV"};
            this.masterListRepository.SaveOrUpdate(masterProvincias);

            // Test data: [España [Valencia, Alicante] , Francia]            
            var listElement3 = new MasterListElement { ChildList = null, Code = "valencia", Value = new CultureString("<string default=\"es-ES\"><value lang=\"es-ES\">Valencia</value></string>") };
            this.masterListElementRepository.SaveOrUpdate(listElement3);
            var listElement4 = new MasterListElement { ChildList = null, Code = "alicante", Value = new CultureString("<string default=\"es-ES\"><value lang=\"es-ES\">Alicante</value></string>") };
            this.masterListElementRepository.SaveOrUpdate(listElement4);
            var listElement1 = new MasterListElement { ChildList = masterProvincias, Code = "spain", Value = new CultureString("<string default=\"es-ES\"><value lang=\"es-ES\">España</value></string>") };
            this.masterListElementRepository.SaveOrUpdate(listElement1);
            var listElement2 = new MasterListElement { ChildList = null, Code = "france", Value = new CultureString("<string default=\"es-ES\"><value lang=\"es-ES\">Francia</value></string>") };
            this.masterListElementRepository.SaveOrUpdate(listElement2);
            
            masterPaises.ListElements.Add(listElement1);
            masterPaises.ListElements.Add(listElement2);
            this.masterListRepository.SaveOrUpdate(masterPaises);

            masterProvincias.ListElements.Add(listElement3);
            masterProvincias.ListElements.Add(listElement4);
            this.masterListRepository.SaveOrUpdate(masterProvincias);
            
            Assert.AreEqual(listElement1.ChildList, masterProvincias);

            var field = new MasterListField
                            {
                                Code = "MasterList",
                                Name = new CultureString("es-Es", "MasterList"),
                                MasterList = masterPaises,
                                Description = new CultureString("es_ES", "Description")
                            };
            
            var fieldId = this.fieldRepository.SaveOrUpdate(field).Id;

            var field2 = (MasterListField) this.fieldRepository.Get(fieldId);

            Assert.AreEqual(field2.MasterList, masterPaises);

            Assert.That(field2.MasterList.ListElements.Count, Is.GreaterThan(0));
        }

        [Test]
        public void TypeHasSchemasWithFields()
        {
            var type = userTypeRepository.FindOne(x => x.Code == "Int");

            Assert.AreEqual(2, type.Schemas.Count);

            foreach( var schema in type.Schemas)
            {
                Assert.Greater(schema.Fields.Count, 0);
            }
        }

        [Test]
        public void SchemaHasTypes()
        {
            var schema = schemaRepository.FindOne(x => x.Code == "domicilio");

            Assert.IsNotNull(schema);

            Assert.Greater(schema.Types.Count, 0);
        }

        [Test]
        public void AnEntityTypeHasHierarchicalSchemas()
        {
            var grandfather = new OrganizationType { Name= new CultureString("es","grandfather"), Code = "grandfather" };
            var father1 = new OrganizationType { Name= new CultureString("es","father1"), Code = "father1" };
            var father2 = new OrganizationType {Name=new CultureString("es","father2") ,Code = "father2" };
            var son = new OrganizationType {Name=new CultureString("es", "son"),Code = "son"};

            grandfather.AddChildren(father1);
            grandfather.AddChildren(father2);
            father1.AddChildren(son);

            var schema1 = schemaRepository.FindOne(x => x.Code == "familiares");
            var schema2 = schemaRepository.FindOne(x => x.Code == "domicilio");

            Assert.IsNotNull(schema1);
            Assert.IsNotNull(schema2);
            
            father1.AddSchema(schema1);
            son.AddSchema(schema2);
            father2.AddSchema(schema2);

            organizationTypeRepository.SaveOrUpdate(son);
            FlushAndEvict(son);
            organizationTypeRepository.SaveOrUpdate(father1);
            FlushAndEvict(father1);
            organizationTypeRepository.SaveOrUpdate(father2);
            FlushAndEvict(father2);
            organizationTypeRepository.SaveOrUpdate(grandfather);
            FlushAndEvict(grandfather);

            Assert.AreEqual(grandfather, son.Parent.Parent );
        }        

        [Test]
        public void CanDeleteAllFieldValues()
        {
            var organization = organizationRepository.FindOne(x => x.Name == "adapting");

            Assert.Greater(organization.Content.FieldValues.Count(), 0);

            var fieldValuesIds = organization.Content.FieldValues.Select(fieldValue => fieldValue.Id).ToList();

            foreach (var id in fieldValuesIds)
            {                
                var fieldValue = fieldValueRepository.Get(id);

                // Quitamos dependencias con StaticContent
                organization.Content.FieldValues.Remove(fieldValue);
                
                fieldValueRepository.Delete(fieldValue);                
            }

            //organizationRepository.SaveOrUpdate(organization);
            //FlushAndEvict(organization);

            organization = organizationRepository.FindOne(x => x.Name == "adapting");

            Assert.AreEqual(0, organization.Content.FieldValues.Count());
            
            Assert.IsNull(fieldValueRepository.FindOne(x => x.RawValue == "1999"));
        }

        protected override void CreateTestData()
        {
            Field campo1 = new StringField { Code = "Padre", Name = new CultureString("<string default=\"es-ES\"><value lang=\"es-ES\">Padre</value></string>"), Description = new CultureString("es_ES", "Description") };
            Field campo2 = new StringField { Code = "Madre", Name = new CultureString("<string default=\"es-ES\"><value lang=\"es-ES\">Madre</value></string>"), Description = new CultureString("es_ES", "Description") };
            Field campo3 = new IntField { Code = "NumHermanos", Name = new CultureString("<string default=\"es-ES\"><value lang=\"es-ES\">Num. hermanos</value></string>"), Description = new CultureString("es_ES", "Description") };
            Field campo4 = new IntField { Code = "int", Name = new CultureString("es-ES", "1999"), Description = new CultureString("es_ES", "Description") };
            Field campo5 = new ListField { Code = "List", Name = new CultureString("es-ES", "1999"), Description = new CultureString("es_ES", "Description") };
            Field campo6 = new StringField { Code = "string", Name = new CultureString("es-ES", "1999"), Description = new CultureString("es_ES", "Description") };
            Field campo7 = new StringField { Code = "string1", Name = new CultureString("es-ES", "1999"), Description = new CultureString("es_ES", "Description") };
            Field campo8 = new MemoField { Code = "memo", Name = new CultureString("<string default=\"es-ES\"><value lang=\"es-ES\">Descripción</value></string>"), Description = new CultureString("es_ES", "Description") };

            this.fieldRepository.SaveOrUpdate(campo1);
            this.fieldRepository.SaveOrUpdate(campo2);
            this.fieldRepository.SaveOrUpdate(campo3);
            this.fieldRepository.SaveOrUpdate(campo4);
            this.fieldRepository.SaveOrUpdate(campo5);
            this.fieldRepository.SaveOrUpdate(campo6);
            this.fieldRepository.SaveOrUpdate(campo7);
            this.fieldRepository.SaveOrUpdate(campo8);
            FlushAndEvict(campo1);
            FlushAndEvict(campo2);
            FlushAndEvict(campo3);
            FlushAndEvict(campo4);
            FlushAndEvict(campo5);
            FlushAndEvict(campo6);
            FlushAndEvict(campo7);
            FlushAndEvict(campo8);

            var userSchema1 = new Schema { Code = "familiares", Name = new CultureString("es", "Datos familiares"), Entity = "user" };

            userSchema1.AddField(campo1);
            userSchema1.AddField(campo2);
            userSchema1.AddField(campo3);

            this.schemaRepository.SaveOrUpdate(userSchema1);
            FlushAndEvict(userSchema1);

            var userSchema2 = new Schema { Code = "domicilio", Name = new CultureString("es", "Domicilio"), Entity = "user" };

            userSchema2.AddField(campo4);
            userSchema2.AddField(campo5);
            userSchema2.AddField(campo6);
            userSchema2.AddField(campo7);

            this.schemaRepository.SaveOrUpdate(userSchema2);
            FlushAndEvict(userSchema2);

            var organizationSchema = new Schema { Code = "actividad", Name = new CultureString("es", "Actividad comercial"), Entity = "organization" };

            organizationSchema.AddField(campo8);
            this.schemaRepository.SaveOrUpdate(organizationSchema);

            var elemento1 = new ListElement { Position = 1, Value = new CultureString("<string default=\"es\"><value lang=\"es\">valor1</value></string>"), Field = campo5 };
            var elemento2 = new ListElement { Position = 2, Value = new CultureString("<string default=\"es\"><value lang=\"es\">valor2</value></string>"), Field = campo5 };
            var elemento3 = new ListElement { Position = 3, Value = new CultureString("<string default=\"es\"><value lang=\"es\">valor3</value></string>"), Field = campo5 };
            this.listElementRepository.SaveOrUpdate(elemento1);
            this.listElementRepository.SaveOrUpdate(elemento2);
            this.listElementRepository.SaveOrUpdate(elemento3);
            FlushAndEvict(elemento1);
            FlushAndEvict(elemento2);
            FlushAndEvict(elemento3);

            var fieldList = campo5 as ListField;
            fieldList.ListElements.Add(elemento1);
            fieldList.ListElements.Add(elemento2);
            fieldList.ListElements.Add(elemento3);
            fieldRepository.SaveOrUpdate(fieldList);

            EntityTypeBase userType = new UserType { Name = new CultureString("es", "Interno"), Code = "Int" };
            userType.GetType().GetProperty("Id").SetValue(userType, this.userTypeId1, null);
            userType.AddSchema(userSchema1);
            userType.AddSchema(userSchema2);
            this.userTypeRepository.SaveOrUpdate(userType);

            schemaRepository.Update(userSchema2);
            FlushAndEvict(schemaRepository);

            var user = new User
                           {
                               UserType = (UserType)userType,
                               FirstName = "test",
                               UserName = "user1",
                               Password = "1234",
                               Salt = "1234",
                               Email = "c.millan@adapting.com",
                               DateCreated = DateTime.Now,
                               DateModified = DateTime.Now,
                               Content = new UserContent { Code = "test" }
                           };


            var organizationContent = new OrganizationContent {Code = "adapting"};

            this.staticContentRepository.SaveOrUpdate(organizationContent);
            FlushAndEvict(organizationContent);
            
            var organization = new Organization
                                   {
                                       Code = "adapting",
                                       Name = "adapting",
                                       DateCreated = DateTime.Now,
                                       DateModified = DateTime.Now,
                                       Content = organizationContent
                                   };

            //organization.GetType().GetProperty("Id").SetValue(organization, organizationId, null);

            
            this.organizationRepository.SaveOrUpdate(organization);
            FlushAndEvict(organization);

            this.userRepository.SaveOrUpdate(user);
            FlushAndEvict(user);

            user.Organizations.Add(organization);
            this.userRepository.SaveOrUpdate(user);

            var fieldValue1 = new FieldValue { Field = campo1, Value = "valorCampo1" };
            this.fieldValueRepository.SaveOrUpdate(fieldValue1);
            FlushAndEvict(fieldValue1);

            var fieldValue2 = new FieldValue { Field = campo8, Value = "1999" };
            this.fieldValueRepository.SaveOrUpdate(fieldValue2);
            FlushAndEvict(fieldValue2);

            organization.Content.FieldValues.Add(fieldValue2);
            this.organizationRepository.SaveOrUpdate(organization);
            FlushAndEvict(organization);

            user.Content.FieldValues.Add(fieldValue1);
            this.userRepository.SaveOrUpdate(user);
            FlushAndEvict(user);

            this.userId = user.Id;
            this.organizationId = organization.Id;
        }
    }
}