namespace Adapting.Network.Tests.TestServices
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Common.Culture;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Metadata;
    using Adapting.Core.Workflow;
    using Common.Interfaces;
    using NHibernate;

    using Common.Serializers;
    using Network.Serializers;

    public class TestCustomFieldService : ICustomFieldService
    {
        private IList<Field> fields;
        private IList<Schema> schemas;

        private IList<FieldValue> fieldValues;
        private IList<EntityTypeBase> entityTypes;
        private IList<MasterList> masterLists;
        private IList<Role> roles;


        //private FieldFormat stringFormat, intFormat, dateFormat, memoFormat, listFormat;        
        private Field campoString, campoEntero;
        private Schema section1;
        private FieldValue fieldValue1;
        private EntityTypeBase entityType1;
        private Role role1, role2;
        private MasterListElement masterListElement;
        private MasterList masterList;


        public TestCustomFieldService()
        {
            fields = new List<Field>();
            schemas = new List<Schema>();
            fieldValues = new List<FieldValue>();
            entityTypes = new List<EntityTypeBase>();
            masterLists = new List<MasterList>();
            roles = new List<Role>();

            role1 = new Role {Code = "role1", Name = "All"};
            role2 = new Role {Code = "role2", Name = "Comercial"};
            roles.Add(role1);
            roles.Add(role2);

            campoString = new StringField
                              {
                                  Code = "1",
                                  Name =
                                      new CultureString(
                                      "<string default=\"es-ES\"><value lang=\"es-ES\">codigo</value></string>"),
                                      Searchable = true,
                                Description = new CultureString("es-ES","descripcion")
                              };

            campoString.GetType().GetProperty("Id").SetValue(campoString, 1, null);
            campoString.EditRoles.Add(role1);
            campoString.EditRoles.Add(role2);
            campoString.Schema = section1;

            fields.Add(campoString);

            campoEntero = new IntField
                              {
                                  Code = "2",
                                  Name =
                                      new CultureString(
                                      "<string default=\"es-ES\"><value lang=\"es-ES\">codigo</value></string>"),
                                  Description = new CultureString("es-ES", "descripcion")
                              };

            campoEntero.EditRoles.Add(role1);
            campoEntero.EditRoles.Add(role2);
            campoEntero.GetType().GetProperty("Id").SetValue(campoEntero, 3, null);
            campoEntero.Schema = section1;
            fields.Add(campoEntero);

            section1 = new Schema {Code = "S1", Name = new CultureString("es","seccion1"), Position = 1, Hidden = false};
            section1.GetType().GetProperty("Id").SetValue(section1, 1, null);

            section1.AddField(campoString);
            section1.AddField(campoEntero);

            fieldValue1 = new FieldValue {Field = campoString, Value = "45864" };
            
            var testworkflow = new Workflow();
            testworkflow.GetType().GetProperty("Id").SetValue(testworkflow, new Guid("31C974E3-1366-4E79-85E1-A452DBB5A189"), null);
            
            entityType1 = new UserType { Name = new CultureString("es","Interno"), Code = "ABC", Workflow = testworkflow };
            entityType1.AddSchema(section1);


            entityTypes.Add(entityType1);

            masterList= new MasterList
                            {
                                Code="mL01",
                                Name = "MasterList1"
                            };
            masterList.GetType().GetProperty("Id").SetValue(masterList, Guid.NewGuid(), null);

            masterListElement =  new MasterListElement
                                     {
                                         Code = "r1",
                                         Value = new CultureString("es-ES","Elemento1"),
                                         MasterList = masterList
                                     };

        }

        public bool ChangeFieldSchema(Field field, Schema newSchema)
        {
            return true;
        }

        public IQueryOver<FieldValue, FieldValue> FindAllFieldValuesQueryOver()
        {
            throw new NotImplementedException();
        }

        public Field GetField(int id)
        {
            foreach (var field in fields)
            {
                if (field.Id == id)
                {
                    return field;
                }
            }

            return campoString;
        }

        public Field GetField(string code)
        {
            return campoString.Code == code ? campoString : null;
        }

        public Field GetField(Schema schema, int position)
        {
            throw new System.NotImplementedException();
        }

        public Field SaveField(Field field)
        {
            fields.Add(field);
            return field;
        }

        public Field UpdateField(Field field)
        {
            return field;
        }

        public void DeleteField(Field field)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteField(int id)
        {
            throw new System.NotImplementedException();
        }

        public bool ExistsField(string code)
        {
            return true;
        }

        public Field GetPreviousField(Field field)
        {
            return field;
        }

        public Field GetNextField(Field field)
        {
            throw new System.NotImplementedException();
        }

        public Field GetLastField(Field field)
        {
            return field;
        }

        public void ChangeEntryPositions(Field field1, Field field2)
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<Field> FindAllFields()
        {
            return fields.AsQueryable();
        }

        public IList<Field> FindFieldsByName(string searchString)
        {
            return fields;
        }

        public IList<Field> FindFieldsBySection(int schemaId)
        {
            return fields;
        }

        public IList<Field> FindFieldsBySection(string schemaCode)
        {
            throw new NotImplementedException();
        }

        public IList<Field> FindSearchableFieldsByEntity(string entityName)
        {
            throw new System.NotImplementedException();
        }

        public IList<Field> FindFieldByCodeExceptActual(string code, int id)
        {
            return new List<Field>();
        }

        public string GenerateFieldCode(Schema schema)
        {
            return string.Empty;
        }

        public bool IsFieldCodeEditable()
        {
            return true;
        }

        public Field CreateAndSaveFieldCopy(Field original, Schema schema)
        {
            throw new NotImplementedException();
        }

        public FieldValue GetFieldValue(int id)
        {
            return fieldValue1;
        }

        public FieldValue SaveFieldValue(FieldValue fieldValue)
        {
            fieldValues.Add(fieldValue);
            return fieldValue;
        }

        public FieldValue UpdateFieldValue(FieldValue fieldValue)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteFieldValue(FieldValue fieldValue)
        {
            fieldValues.Remove(fieldValue);
        }

        public void DeleteFieldValue(int id)
        {
            throw new NotImplementedException();
        }

        public FieldValue GetFieldValueContent(StaticContent sc, string fieldCode)
        {
            throw new NotImplementedException();
        }

        public string GetValueFromFieldContent(StaticContent sc, string fieldCode)
        {
            throw new NotImplementedException();
        }

        public void DeleteAllFieldValues(StaticContent content)
        {
            content.FieldValues.Clear();
        }

        public StaticContent GetStaticContent(string code)
        {
            throw new NotImplementedException();
        }

        public EntityTypeBase AddSchemasToHierarchicalType<T>(T entityType, string schemasIds) where T : EntityTypeBase, IComposite<T>
        {
            throw new NotImplementedException();
        }

        public EntityTypeBase AddSchemasToSimpleType<T>(T entityType, string schemasIds) where T : EntityTypeBase
        {
            throw new NotImplementedException();
        }

        public bool SomeSchemaAvailable(EntityTypeBase entityType, bool editMode)
        {
            return SomeSchemaAvailable(entityType);
        }

        public bool SomeSchemaAvailable(EntityTypeBase entityType)
        {
            return true;
        }

        public bool SomeSchemaAvailable(IEnumerable<Schema> schemas, bool editMode)
        {
            return true;
        }

        /// <summary>
        /// Comprueba si un tipo tiene algún esquema de metadatos visible, con campos, y con permisos del usuario para ver algún campo
        /// </summary>
        /// <param name="editMode">Para comprobar permisos de los campos en modo edición o en modo ver</param>
        /// <param name="feature">Determina si solo debe buscar en los metadatos destacados</param>
        /// <returns></returns>
        public bool SomeSchemaAvailable(IEnumerable<Schema> schemas, bool editMode, bool feature)
        {
            return true;
        }

        public bool SomeSchemaWithSign(IEnumerable<Schema> schemas, bool editMode)
        {
            throw new NotImplementedException();
        }

        public bool HasSchemaVisibleFields(Schema schema, bool isEditMode)
        {
            return true;
        }

        /// <summary>
        /// Comprueba si un esquema concreto tiene algún campo visible, y con permisos para el usuario actual
        /// </summary>
        /// <param name="schema">Esquema donde se comprueba si hay algún campo visible</param>
        /// <param name="isEditMode">Indica si se está en la vista de ver o de editar</param>
        /// <param name="feature">Determina si solo debe buscar en los metadatos destacados</param>
        /// <returns></returns>
        public bool HasSchemaVisibleFields(Schema schema, bool isEditMode, bool feature)
        {
            return true;
        }

        /// <summary>
        /// Comprueba si el esquema tiene algún campo visible. La visibilidad es diferente cuando el contenido es nuevo ya que si un usuario tiene permiso de ver y no de editar un campo ese campo no se debe mostrar ya q no hay un valor que se pueda ver.
        /// </summary>
        /// <param name="schema"></param>
        /// <returns></returns>
        public bool HasVisibleFieldsOnNewMode(Schema schema)
        {
            throw new NotImplementedException();
        }

        public bool HasSchemaCompulsoryFields(Schema schema, bool isEditMode)
        {
            return true;
        }

        public SetMetadataSerializerResult SetSerializedMetadata(XmlMetadataSerializer metadata, StaticContent content, string entityTypeCode, bool isTest)
        {
            return new SetMetadataSerializerResult();
        }

        /// <summary>
        /// Establece los metadatos obtenidos de la serialización de un contenido
        /// </summary>
        /// <param name="metadata">Información de los metadatos</param>
        /// <param name="content">Contenido estático a actualizar</param>
        /// <param name="entityType">Tipo del campo de metadatos</param>
        /// <param name="isTest">Indica si se trata de una validación, en ese caso no modificará content</param>        
        /// <returns>Información de la asignación de metadatos</returns>
        public SetMetadataSerializerResult SetSerializedMetadata(XmlMetadataSerializer metadata, StaticContent content, EntityTypeBase entityType, bool isTest)
        {
            return new SetMetadataSerializerResult();
        }

        /// <summary>
        /// Evalua si el usuario tiene permiso de ver el metadato
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public bool CheckFieldAccess(IPrincipal principal, Field field)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Evalua si el usuario tiene pemiso de editar el metadato
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public bool CheckFieldEditPermission(IPrincipal principal, Field field)
        {
            throw new NotImplementedException();
        }

        public IQueryable<FieldValue> FindAllFieldValues()
        {
            return fieldValues.AsQueryable();
        }

        public IList<FieldValue> FindFieldValuesByUser(User user)
        {
            return fieldValues;
        }

        public IList<FieldValue> FindFieldValuesByName(string searchString)
        {
            throw new System.NotImplementedException();
        }

        public Schema GetSchema(int id)
        {
            return section1;
        }

        public Schema SaveSchema(Schema schema)
        {
            schemas.Add(schema);
            return schema;
        }

        public Schema UpdateSchema(Schema schema)
        {
            return schema;
        }

        public void DeleteSchema(Schema schema)
        {
            schemas.Remove(schema);
        }

        public void DeleteSchema(int id)
        {
            throw new NotImplementedException();
        }

        public Schema GetPreviousSchema(Schema schema)
        {
            throw new NotImplementedException();
        }

        public Schema GetNextSchema(Schema schema)
        {
            throw new NotImplementedException();
        }

        public Schema GetLastSchema(Schema schema)
        {
            throw new NotImplementedException();
        }

        public Schema GetFirstSchema(Schema schema)
        {
            throw new NotImplementedException();
        }

        public void ToggleSchemaElementPosition(Schema fromElementPosition, Schema toElementPosition)
        {
            throw new NotImplementedException();
        }

        public IList<Schema> FindSchemaByCodeExceptActual(string code, int id)
        {
            return new List<Schema>();
        }

        public Schema CreateAndSaveSchemaCopy(Schema original)
        {
            throw new NotImplementedException();
        }

        public IList<Schema> FindAllSchemas()
        {
            return schemas;
        }

        public IList<Schema> FindOwnSchemas(EntityTypeBase type)
        {
            return schemas;
        }

        public IList<Schema> FindSchemasByName(string searchString)
        {
            return schemas;
        }

        
        public bool ExistsSchema<T>(T entityType, Schema schema) where T : EntityTypeBase, IComposite<T>
        {
            return true;
        }

        public bool ExistsSchema(string code)
        {
            return false;
        }

        public IList<Schema> FindAllSchemas<T>(T entityType) where T : EntityTypeBase
        {
            return new List<Schema>();
        }

        public string GenerateSchemaCode()
        {
            return string.Empty;
        }

        public bool IsSchemaCodeEditable()
        {
            return true;
        }

        public IList<Schema> FindSchemasByEntityName(string searchString)
        {
            var schemas = new List<Schema>();

            foreach (var entityTypeBase in FindEntityTypesByEntityName(searchString))
            {
                foreach (var schema in entityTypeBase.Schemas)
                {
                    if (!schemas.Contains(schema))
                    {
                        schemas.Add(schema);
                    }
                }   
            }

            return schemas;
        }

        public ListElement GetListElement(int id)
        {
            throw new System.NotImplementedException();
        }

        public ListElement SaveListElement(ListElement listElement)
        {
            throw new System.NotImplementedException();
        }

        public ListElement UpdateListElement(ListElement listElement)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteListElement(ListElement listElement)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteListElement(int id)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteAllListElements(Field field)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteAllOrphanListElements()
        {
            throw new NotImplementedException();
        }

        public IQueryable<ListElement> FindAllListElements()
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<ListElement> FindAllListElementsOrdered()
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<ListElement> FindListElementsByName(string searchString)
        {
            throw new System.NotImplementedException();
        }

        public MasterList GetMasterList(Guid id)
        {
            return new MasterList();
        }

        public MasterList GetMasterList(string code)
        {
            return null;
        }

        public IList<MasterList> FindAllMasterLists()
        {
            return masterLists;
        }

        public void DeleteMasterList(MasterList masterList)
        {
            throw new NotImplementedException();
        }

        public void SaveMasterList(MasterList item)
        {
            throw new NotImplementedException();
        }

        public IQueryable<MasterListElement> FindAllMasterListElements()
        {
            return new List<MasterListElement>().AsQueryable();
        }

        public IList<MasterListElement> FindAllMasterListElementsByMasterList(MasterList masterList)
        {
            return new List<MasterListElement>();
        }

        public IList<MasterListElement> FindAllMasterListElementsByMasterListAndCode(MasterList masterList, string masterListElementCode)
        {
            return new List<MasterListElement>();
        }

        public IList<MasterListElement> FindAllMasterListElementsByMasterListAndCodeExceptMasterListElement(MasterList masterList, string masterListElementCode, int elementId)
        {
            return new List<MasterListElement>();
        }

        public MasterListElement GetMasterListElement(int id)
        {
            return masterListElement;
        }

        public MasterListElement GetMasterListElementByReferenceAndMasterListId(Guid masterListId, string reference)
        {
            return new MasterListElement();
        }

        public MasterListElement SaveMasterListElement(MasterListElement element)
        {
            return new MasterListElement();
        }

        public void DeleteAllMasterListElements(Guid masterListId)
        {
            throw new NotImplementedException();
        }

        public void DeleteMasterListElement(MasterListElement element)
        {
            throw new NotImplementedException();
        }

        public bool CanDeleteMasterListElement(int id)
        {
            return true;
        }

        public MasterListElement GetPreviousMasterListElement(MasterListElement masterListElement)
        {
            throw new NotImplementedException();
        }

        public MasterListElement GetNextMasterListElement(MasterListElement masterListElement)
        {
            throw new NotImplementedException();
        }

        public MasterListElement GetFirstMasterListElement(MasterListElement masterListElement)
        {
            throw new NotImplementedException();
        }

        public MasterListElement GetLastMasterListElement(MasterListElement masterListElement)
        {
            throw new NotImplementedException();
        }

        public void ToggleMasterListElementElementPosition(MasterListElement fromElementPosition, MasterListElement toElementPosition)
        {
            throw new NotImplementedException();
        }

        public IList<MasterListElement> FindMasterListElementsByMasterList(MasterList list)
        {
            throw new System.NotImplementedException();
        }

        public EntityTypeBase GetEntityType(Guid id)
        {
            return entityType1;
        }

        public EntityTypeBase GetEntityType(string code)
        {
            return entityType1;
        }

        public EntityTypeBase SaveEntityType(EntityTypeBase entityType)
        {
            throw new System.NotImplementedException();
        }

        public EntityTypeBase UpdateEntityType(EntityTypeBase entityType)
        {
            throw new System.NotImplementedException();
        }

        public EntityTypeBase GetEntityTypeByName(string searchString)
        {
            throw new NotImplementedException();
        }

        public void DeleteEntityType(EntityTypeBase entityType)
        {
            throw new System.NotImplementedException();
        }

        public void DeleteEntityType(int id)
        {
            throw new System.NotImplementedException();
        }

        public IQueryable<EntityTypeBase> FindAllEntityTypes()
        {
            return entityTypes.AsQueryable();
        }

        public IList<EntityTypeBase> FindAllEntityTypesByEntityName(string entity)
        {
            return entityTypes;
        }

        public IList<string> FindAllTypesOfEntities()
        {
            throw new NotImplementedException();
        }

        public IQueryable<EntityTypeBase> FindAllEntitiesTypesBySchema(Schema schema)
        {
            return entityTypes.AsQueryable();
        }

        public IQueryable<EntityTypeBase> FindAllEntitiesTypesByWorkflow(Workflow workflow)
        {
            return entityTypes.AsQueryable();
        }

        public IQueryable<EntityTypeBase> FindEntityTypesByEntityName(string searchString)
        {
            return FindAllEntitiesWithTypes().Where(x => x.Entity == searchString).AsQueryable();
        }

        public IQueryable<EntityTypeBase> FindAllEntitiesWithTypes()
        {
            return entityTypes.AsQueryable();
        }

        public IQueryOver<EntityTypeBase, EntityTypeBase> FindAllEntityTypesQueryOver()
        {
            throw new NotImplementedException();
        }

        public void Initialize()
        {
            throw new System.NotImplementedException();
        }

        public Schema GetSchema(string code)
        {
            return schemas.Where(x => x.Code == code).SingleOrDefault();
        }

        public bool ExistEntity(string entity)
        {
            return entityTypes.Any(x => x.Entity.Equals(entity));
        }

        public bool HasFieldValues(Field field)
        {
            throw new NotImplementedException();
        }

        public BaseContact GetValueMetadataContactDataBaseLink(FieldValue originFv)
        {
            throw new NotImplementedException();
        }

        public BaseContact GetValueMetadataContactDataBaseLink(FieldValue originFv, bool isGetLocation)
        {
            throw new NotImplementedException();
        }

        public IBaseContactService GetBaseContactService(string typeContact)
        {
            throw new NotImplementedException();
        }

        public BaseContact GetContactByType(Guid id, string TypeContactDataBaseLink)
        {
            throw new NotImplementedException();
        }

        public string GetCountryViewValue(string value)
        {
            throw new NotImplementedException();
        }
    }

}