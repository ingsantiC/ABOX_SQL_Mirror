
namespace Adapting.Core.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Common.Interfaces;
    using Common.Serializers;
    using Contents;
    using NHibernate;
    using Network.Serializers;
    using Workflow;
    using Adapting.Core.Membership;

    public interface ICustomFieldService : IService
    {

        IQueryOver<FieldValue, FieldValue> FindAllFieldValuesQueryOver();

        #region Fields
        Field GetField(int id);
        Field GetField(string code);
        Field GetField(Schema schema, int position);
        Field SaveField(Field field);
        Field UpdateField(Field field);
        void DeleteField(Field field);
        void DeleteField(int id);
        bool ExistsField(string code);
        bool HasFieldValues(Field field);
        Field GetPreviousField(Field field);
        Field GetNextField(Field field);
        Field GetLastField(Field field);
        void ChangeEntryPositions(Field field1, Field field2);

        bool ChangeFieldSchema(Field field, Schema newSchema);

        IQueryable<Field> FindAllFields();
        IList<Field> FindFieldsBySection(int schemaId);
        IList<Field> FindFieldsBySection(string schemaCode);
        IList<Field> FindSearchableFieldsByEntity(string entityName);
        IList<Field> FindFieldByCodeExceptActual(string code, int id);
        
        string GenerateFieldCode(Schema schema);

        //Indica si el generador de códigos de metadatos de metadatos, permite editar el código o no
        bool IsFieldCodeEditable();

        /// <summary>
        /// Crea una copia del campo original en el esquema indicado.
        /// </summary>
        /// <param name="original"></param>
        /// <param name="schema">Esquema donde se va a guardar el nuevo campo</param>
        /// <returns></returns>
        Field CreateAndSaveFieldCopy(Field original, Schema schema);
        #endregion

        #region Field Values
        FieldValue GetFieldValue(int id);
        FieldValue SaveFieldValue(FieldValue fieldValue);
        FieldValue UpdateFieldValue(FieldValue fieldValue);
        void DeleteFieldValue(FieldValue fieldValue);
        void DeleteFieldValue(int id);
        /// <summary>
        /// Obtiene el fieldvalue del metadato de un contenido.
        /// </summary>
        /// <param name="sc">Contenido</param>
        /// <param name="fieldCode">Código del metadato</param>
        /// <returns>FieldValue del contenido</returns>
        FieldValue GetFieldValueContent(StaticContent sc, string fieldCode);
        /// <summary>
        /// Obtiene el fieldvalue del metadato de un contenido. Si viene nulo es porque el metadato no existe en el contenido.
        /// </summary>
        /// <param name="sc">Contenido</param>
        /// <param name="fieldCode">Esquema donde se va a guardar el nuevo campo</param>
        /// <returns>Valor del metadato del contenido</returns>
        string GetValueFromFieldContent(StaticContent sc, string fieldCode);

        IQueryable<FieldValue> FindAllFieldValues();
        #endregion

        #region Schemas
        Schema GetSchema(int id);
        Schema SaveSchema(Schema schema);
        Schema UpdateSchema(Schema schema);
        Schema GetSchema(string code);
        void DeleteSchema(Schema schema);
        void DeleteSchema(int id);
        Schema GetPreviousSchema(Schema schema);
        Schema GetNextSchema(Schema schema);
        Schema GetLastSchema(Schema schema);
        Schema GetFirstSchema(Schema schema);
        void ToggleSchemaElementPosition(Schema fromElementPosition, Schema toElementPosition);
        IList<Schema> FindSchemaByCodeExceptActual(string code, int id);

        /// <summary>
        /// Crea una copia del esquema de metadatos duplicando tambien los metadatos
        /// </summary>
        /// <param name="original">esquema original</param>
        /// <returns></returns>
        Schema CreateAndSaveSchemaCopy(Schema original);

        /// <summary>
        /// Obtiene todos los esquemas de metadatos del sistema
        /// </summary>
        /// <returns></returns>
        IList<Schema> FindAllSchemas();

        /// <summary>
        /// Obtiene los esquemas de metadatos propios del tipo de entidad (no tiene en cuenta los heredados)
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        IList<Schema> FindOwnSchemas(EntityTypeBase type);

        /// <summary>
        /// Obtiene los esquema de metadatos de todos los tipos de una entidad (user, organization, document, etc.)
        /// </summary>
        /// <param name="searchString"></param>
        /// <returns></returns>
        IList<Schema> FindSchemasByEntityName(string searchString);
               
        /// <summary>
        /// Comprueba si existe un esquema para ese tipo o en alguno de sus padres
        /// </summary>
        bool ExistsSchema<T>(T entityType, Schema schema) where T : EntityTypeBase, IComposite<T>;

        /// <summary>
        /// Comprueba si existe algun esquema con ese código (independietnemente del tipo al que pertenezca el esquema)
        /// </summary>        
        bool ExistsSchema(string code);

        /// <summary>
        /// Obtiene todos los esquemas de un tipo, tanto los propios como los heredados
        /// </summary>
        /// <typeparam name="T">Representa un tipo de entidad jerárquico</typeparam>
        /// <param name="entityType">El tipo de entidad</param>
        /// <returns></returns>
        IList<Schema> FindAllSchemas<T>(T entityType) where T : EntityTypeBase;                       

        string GenerateSchemaCode();

        /// <summary>
        /// Obtiene el valor del metadato tipo ContactDataBaseLink en el documento.
        /// </summary>
        BaseContact GetValueMetadataContactDataBaseLink(FieldValue originFv);
        /// <summary>
        /// Obtiene el valor del metadato tipo ContactDataBaseLink en el documento.
        /// </summary>
        BaseContact GetValueMetadataContactDataBaseLink(FieldValue originFv, bool isGetLocation);

        IBaseContactService GetBaseContactService(string typeContact);

        /// <summary>
        /// Obtiene metadato tipo ContactDataBaseLink por id y tipo.
        /// eje tipos: BusinessContact, EspContact, EstateContact, UserContact.
        /// </summary>
        BaseContact GetContactByType(Guid id, string TypeContactDataBaseLink);

        //Indica si el generador de códigos de esquemas de metadatos, permite editar el código o no
        bool IsSchemaCodeEditable();

        #endregion  

        #region ListElement
        ListElement GetListElement(int id);
        ListElement SaveListElement(ListElement listElement);
        ListElement UpdateListElement(ListElement listElement);
        void DeleteListElement(ListElement listElement);
        void DeleteListElement(int id);
        void DeleteAllListElements(Field field);
        void DeleteAllOrphanListElements();

        IQueryable<ListElement> FindAllListElements();
        IQueryable<ListElement> FindAllListElementsOrdered();
        IQueryable<ListElement> FindListElementsByName(string searchString);
        #endregion

        // MASTER LISTS
        MasterList GetMasterList(Guid id);
        MasterList GetMasterList(string code);
        IList<MasterList> FindAllMasterLists();
        void DeleteMasterList(MasterList masterList);
        void SaveMasterList(MasterList item);

        // MASTER LISTS ELEMENTS        
        IQueryable<MasterListElement> FindAllMasterListElements();
        IList<MasterListElement> FindAllMasterListElementsByMasterList(MasterList masterList);
        IList<MasterListElement> FindAllMasterListElementsByMasterListAndCode(MasterList masterList, string masterListElementCode);
        IList<MasterListElement> FindAllMasterListElementsByMasterListAndCodeExceptMasterListElement(MasterList masterList, string masterListElementCode, int elementId);
        MasterListElement GetMasterListElement(int id);
        MasterListElement GetMasterListElementByReferenceAndMasterListId(Guid masterListId,string reference);
        MasterListElement SaveMasterListElement(MasterListElement element);
        void DeleteAllMasterListElements(Guid masterListId);
        void DeleteMasterListElement(MasterListElement element);
        bool CanDeleteMasterListElement(int id);
        MasterListElement GetPreviousMasterListElement(MasterListElement masterListElement);
        MasterListElement GetNextMasterListElement(MasterListElement masterListElement);
        MasterListElement GetFirstMasterListElement(MasterListElement masterListElement);
        MasterListElement GetLastMasterListElement(MasterListElement masterListElement);
        void ToggleMasterListElementElementPosition(MasterListElement fromElementPosition, MasterListElement toElementPosition);

        // ENTITY TYPES
        EntityTypeBase GetEntityType(Guid id);
        EntityTypeBase GetEntityType(string code);
        EntityTypeBase SaveEntityType(EntityTypeBase entityType);
        EntityTypeBase UpdateEntityType(EntityTypeBase entityType);
        void DeleteEntityType(EntityTypeBase entityType);
        void DeleteEntityType(int id);
        IQueryable<EntityTypeBase> FindAllEntityTypes();
        IQueryable<EntityTypeBase> FindAllEntitiesWithTypes();
        IQueryOver<EntityTypeBase, EntityTypeBase> FindAllEntityTypesQueryOver();
        IList<string> FindAllTypesOfEntities();
        IQueryable<EntityTypeBase> FindAllEntitiesTypesBySchema(Schema schema);
        IQueryable<EntityTypeBase> FindAllEntitiesTypesByWorkflow(Workflow workflow);
        
        /// <summary>
        /// Indica si existe una entidad con el código enviado.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool ExistEntity(string entity);
        
        /// <summary>
        /// Obtiene todos los entityTypes de una entidad (user, organization, document, etc.)
        /// </summary>
        /// <param name="searchString"></param>
        /// <returns></returns>
        IQueryable<EntityTypeBase> FindEntityTypesByEntityName(string searchString);        
        void DeleteAllFieldValues(StaticContent content);
        StaticContent GetStaticContent(string code);

        /// <summary>
        /// Añade los esquemas de metadatos a un tipo jerárquico (que implementa IComposite)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityType"></param>
        /// <param name="schemasIds"></param>
        /// <returns></returns>
        EntityTypeBase AddSchemasToHierarchicalType<T>(T entityType, string schemasIds) where T : EntityTypeBase, IComposite<T>;

        /// <summary>
        /// Añade los esquemas de metadatos a un tipo simple (no jerárquico)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityType"></param>
        /// <param name="schemasIds"></param>
        /// <returns></returns>
        EntityTypeBase AddSchemasToSimpleType<T>(T entityType, string schemasIds) where T : EntityTypeBase;

        /// <summary>
        /// Comprueba si un tipo tiene algún esquema de metadatos visible, con campos, y con permisos del usuario para ver algún campo
        /// </summary>        
        /// <param name="entityType"></param>
        /// <param name="editMode">Para comprobar permisos de los campos en modo edición o en modo ver</param>
        /// <returns></returns>
        bool SomeSchemaAvailable(EntityTypeBase entityType, bool editMode);
        bool SomeSchemaAvailable(EntityTypeBase entityType);
        bool SomeSchemaAvailable(IEnumerable<Schema> schemas, bool editMode);

        /// <summary>
        /// Comprueba si un tipo tiene algún esquema de metadatos visible, con campos, y con permisos del usuario para ver algún campo
        /// </summary>
        /// <param name="editMode">Para comprobar permisos de los campos en modo edición o en modo ver</param>
        /// <param name="feature">Determina si solo debe buscar en los metadatos destacados</param>
        /// <returns></returns>
        bool SomeSchemaAvailable(IEnumerable<Schema> schemas, bool editMode, bool feature);

        /// <summary>
        /// Comprueba si un tipo tiene algún esquema de metadatos visible, con campos, y con permisos del usuario para ver algún campo (metadato de firma)
        /// </summary>
        /// <param name="schemas"></param>
        /// <param name="editMode"></param>
        /// <returns></returns>
        bool SomeSchemaWithSign(IEnumerable<Schema> schemas, bool editMode);

        /// <summary>
        /// Comprueba si un esquema concreto tiene algún campo visible, y con permisos para el usuario actual
        /// </summary>
        /// <param name="schema">Esquema donde se comprueba si hay algún campo visible</param>
        /// <param name="isEditMode">Indica si se está en la vista de ver o de editar</param>
        /// <returns></returns>
        bool HasSchemaVisibleFields(Schema schema, bool isEditMode);

        /// <summary>
        /// Comprueba si un esquema concreto tiene algún campo visible, y con permisos para el usuario actual
        /// </summary>
        /// <param name="schema">Esquema donde se comprueba si hay algún campo visible</param>
        /// <param name="isEditMode">Indica si se está en la vista de ver o de editar</param>
        /// <param name="feature">Determina si solo debe buscar en los metadatos destacados</param>
        /// <returns></returns>
        bool HasSchemaVisibleFields(Schema schema, bool isEditMode, bool feature);

        /// <summary>
        /// Comprueba si el esquema tiene algún campo visible. La visibilidad es diferente cuando el contenido es nuevo ya que si un usuario tiene permiso de ver y no de editar un campo ese campo no se debe mostrar ya q no hay un valor que se pueda ver.
        /// </summary>
        /// <param name="schema"></param>
        /// <returns></returns>
        bool HasVisibleFieldsOnNewMode(Schema schema);
        /// <summary>
        /// Comprueba si un esquema tiene algún campo obligatorio, y con permisos para el usuario actual
        /// </summary>
        /// <param name="schema">Esquema donde se comprueba si hay algún campo obligatorio</param>
        /// <param name="isEditMode">Indica si se está en la vista de ver o de editar</param>
        /// <returns></returns>
        bool HasSchemaCompulsoryFields(Schema schema, bool isEditMode);

        /// <summary>
        /// Establece los metadatos obtenidos de la serialización de un contenido
        /// </summary>
        /// <param name="metadata">Información de los metadatos</param>
        /// <param name="content">Contenido estático a actualizar</param>
        /// <param name="entityTypeCode">Tipo del campo de metadatos</param>
        /// <param name="isTest">Indica si se trata de una validación, en ese caso no modificará content</param>        
        /// <returns>Información de la asignación de metadatos</returns>
        SetMetadataSerializerResult SetSerializedMetadata(XmlMetadataSerializer metadata, StaticContent content, string entityTypeCode, bool isTest);

        /// <summary>
        /// Establece los metadatos obtenidos de la serialización de un contenido
        /// </summary>
        /// <param name="metadata">Información de los metadatos</param>
        /// <param name="content">Contenido estático a actualizar</param>
        /// <param name="entityType">Tipo del campo de metadatos</param>
        /// <param name="isTest">Indica si se trata de una validación, en ese caso no modificará content</param>        
        /// <returns>Información de la asignación de metadatos</returns>
        SetMetadataSerializerResult SetSerializedMetadata(XmlMetadataSerializer metadata, StaticContent content, EntityTypeBase entityType, bool isTest);

        /// <summary>
        /// Evalua si el usuario tiene permiso de ver el metadato
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        bool CheckFieldAccess(IPrincipal principal, Field field);

        /// <summary>
        /// Evalua si el usuario tiene pemiso de editar el metadato
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        bool CheckFieldEditPermission(IPrincipal principal, Field field);

        /// <summary>
        /// obtiene la ubicacion.
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        string GetCountryViewValue(string value);

    }
}