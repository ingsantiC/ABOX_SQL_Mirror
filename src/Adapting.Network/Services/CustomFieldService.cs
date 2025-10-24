namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Security.Principal;
    using System.Web;
    using Common.Culture;
    using Common.Data;
    using Common.Attributes;
    using Common.Events;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Providers;
    using Common.Serializers;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Settings;
    using CodeGenerators.Context;
    using Core.Workflow;
    using NHibernate;
    using NHibernate.Criterion;
    using Serializers;
    using System.IO;
    using System.Drawing;
    using System.Web.Mvc;
    using Adapting.Core.Web.Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Common.Util;
    using Adapting.Network.Providers;
    using System.ComponentModel.Composition.Hosting;
    using System.Text.RegularExpressions;

    [Service]
    public class CustomFieldService : ICustomFieldService
    {
        private IRepository<Field> FieldRepository { get; set; }

        private IRepository<FieldValue> FieldValueRepository { get; set; }

        private IRepository<ListElement> ListElementRepository { get; set; }

        private IRepository<Schema> SchemaRepository { get; set; }

        private IRepository<EntityTypeBase> EntityTypeRepository { get; set; }

        private IRepository<MasterList> MasterListRepository { get; set; }

        private IRepository<MasterListElement> MasterListElementRepository { get; set; }

        private IRepository<StaticContent> StaticContentRepository { get; set; }

        public CodeGenerationProvider CodeGenerationProvider { get; set; }

        public FieldProvider FieldProvider { get; set; }

        public CustomFieldService(IRepository<Field> fieldRepository, IRepository<FieldValue> fieldValueRepository, IRepository<Schema> sectionRepository, IRepository<ListElement> listElementRepository, IRepository<EntityTypeBase> entityTypeRepository, IRepository<MasterList> masterListRepository, IRepository<MasterListElement> masterListElementRepository, IRepository<StaticContent> staticContentRepository)
        {
            this.FieldRepository = fieldRepository;
            this.FieldValueRepository = fieldValueRepository;
            this.SchemaRepository = sectionRepository;
            this.ListElementRepository = listElementRepository;
            this.EntityTypeRepository = entityTypeRepository;
            this.MasterListRepository = masterListRepository;
            this.MasterListElementRepository = masterListElementRepository;
            this.StaticContentRepository = staticContentRepository;
        }

        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        #region Fields
        public Field GetField(int id)
        {
            return this.FieldRepository.Get(id);
        }

        public Field GetField(string code)
        {
            return FieldRepository.FindOne(x => x.Code == code);
        }

        public Field GetField(Schema schema, int position)
        {
            return (from field in FieldRepository.FindAll()
                    where field.Schema == schema && field.Position == position
                    select field).SingleOrDefault();
        }

        public Field SaveField(Field field)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingField(field, e);

            if (!e.Cancel)
            {
                var savedField = FieldRepository.SaveOrUpdate(field);

                OnAfterSavingField(field, e);

                return savedField;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Field UpdateField(Field field)
        {
            return SaveField(field);
        }

        public bool ExistsField(string code)
        {
            return this.FindAllFields().Any(x => x.Code.ToLower() == code.ToLower());
        }

        public bool HasFieldValues(Field field)
        {
            var fvs = FindAllFieldValuesQueryOver().Where(x => x.Field == field && x.RawValue != "").RowCount();
            if (fvs > 0)
            {
                return true;
            }
            else
            {
                return false;
            }                       
        }

        public void DeleteField(Field field)
        {
            OnDeleteField(field);

            this.FieldRepository.Delete(field);
        }

        public void DeleteField(int id)
        {
            var field = this.FieldRepository.Get(id);

            OnDeleteField(field);

            this.FieldRepository.Delete(field);
        }

        private bool OnDeleteField(Field field)
        {
            var e = new DeleteEventArgs();

            OnDeletingFieldValidation(field, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingField(field, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            // Reordenamos los campos posteriores
            var fields = this.FindAllFields().Where(x => x.Schema == field.Schema && x.Position > field.Position);

            foreach (var f in fields)
            {
                f.Position--;
                FieldRepository.Update(f);
            }

            return true;
        }

        public IQueryable<Field> FindAllFields()
        {
            return this.FieldRepository.FindAll();
        }

        public IList<Field> FindFieldsBySection(int schemaId)
        {
            return (from field in this.FieldRepository.FindAll()
                    where field.Schema.Id == schemaId
                    select field).ToList();
        }

        public IList<Field> FindFieldsBySection(string schemaCode)
        {
            return (from field in this.FieldRepository.FindAll()
                    where field.Schema != null && field.Schema.Code == schemaCode
                    select field).ToList();
        }

        public IList<Field> FindSearchableFieldsByEntity(string entityName)
        {
            var result = new List<Field>();

            var allEntityTypes = FindEntityTypesByEntityName(entityName);

            foreach (var entityType in allEntityTypes)
            {
                foreach (var schema in entityType.Schemas)
                {
                    foreach (var field in schema.Fields.Where(x => x.Searchable))
                    {
                        if (!result.Contains(field))
                        {
                            result.Add(field);
                        }
                    }
                }
            }
            return result;
        }

        public IList<Field> FindFieldByCodeExceptActual(string code, int id)
        {
            return this.FieldRepository.FindAll().Where(field => field.Code == code && field.Id != id).ToList();
        }

        public string GenerateFieldCode(Schema schema)
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Field), GlobalSettings.Current.FieldsCodeGenerator);
            var context = new FieldCodeGenerationContext(this, schema);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public bool IsFieldCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Field), GlobalSettings.Current.FieldsCodeGenerator);

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return true;
        }

        public Field CreateAndSaveFieldCopy(Field original, Schema schema)
        {
            var e = new SaveEventArgs();

            OnBeforeCopingField(original, e);


            var copy = CreateBaseFieldCopy(original, schema);


            OnAfterCopingField(copy, e);

            return copy;
        }


        public string GenerateSchemaCode()
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Schema), GlobalSettings.Current.SchemasCodeGenerator);
            var context = new SchemaCodeGenerationContext(this);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public bool IsSchemaCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Schema), GlobalSettings.Current.SchemasCodeGenerator);

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return true;
        }

        #endregion

        #region Field Value
        public FieldValue GetFieldValue(int id)
        {
            return this.FieldValueRepository.Get(id);
        }

        public FieldValue SaveFieldValue(FieldValue fieldValue)
        {
            return this.FieldValueRepository.SaveOrUpdate(fieldValue);
        }

        public FieldValue UpdateFieldValue(FieldValue fieldValue)
        {
            return this.FieldValueRepository.SaveOrUpdate(fieldValue);
        }

        public void DeleteFieldValue(FieldValue fieldValue)
        {
            this.FieldValueRepository.Delete(fieldValue);
        }

        public void DeleteFieldValue(int id)
        {
            this.FieldValueRepository.Delete(this.FieldValueRepository.Get(id));
        }

        public FieldValue GetFieldValueContent(StaticContent sc, string fieldCode)
        {
            var result = (from v in sc.FieldValues where v.Field.Code.ToLower() == fieldCode.ToLower() select v).FirstOrDefault();
            
            if (result != null) return result;

            var field = GetField(fieldCode);
            var obj = sc.GetType().GetProperties().SingleOrDefault(x => x.Name.ToLower() == "entitytype");
            if (obj == null || field == null) return null;

            var entityType = obj.GetValue(sc, null) as EntityTypeBase;
            if (entityType == null) return null;

            var schemas = FindAllSchemas(entityType);
            if (schemas.Any(x => x.Code == field.Schema.Code))
            {
                var fieldValue = new FieldValue { Field = field, Value = field.GetDefaultValue() };
                sc.FieldValues.Add(fieldValue);
                return fieldValue;
            }
            return null;
        }

        public string GetValueFromFieldContent(StaticContent sc, string fieldCode)
        {
            var result = sc.GetFieldValue(fieldCode);
            if (result != null) return result.Field.GetFieldRawValue(result.Value,sc);

            var field = GetField(fieldCode);
            var obj = sc.GetType().GetProperties().SingleOrDefault(x => x.Name.ToLower() == "entitytype");
            if (obj == null || field == null) return null;

            var entityType = obj.GetValue(sc, null) as EntityTypeBase;
            if (entityType == null) return null;

            var schemas = FindAllSchemas(entityType);
            if (schemas.Any(x => x.Code == field.Schema.Code))
            {
                return field.GetDefaultValue();
            }
            return null;
        }

        public StaticContent GetStaticContent(string code)
        {
            return StaticContentRepository.FindOne(x => x.Code == code);
        }

        public void DeleteAllFieldValues(StaticContent content)
        {

            if (content != null)
            {
                var fieldValuesIds = content.FieldValues.Select(fieldValue => fieldValue.Id).ToList();

                foreach (var id in fieldValuesIds)
                {
                    if (id > 0)
                    {
                        var fieldValue = GetFieldValue(id);

                        // Quitamos dependencias con StaticContent
                        content.FieldValues.Remove(fieldValue);

                        DeleteFieldValue(fieldValue);
                    }
                }
            }
        }

        public IQueryable<FieldValue> FindAllFieldValues()
        {
            return (from fieldValue in this.FieldValueRepository.FindAll() select fieldValue).ToList().AsQueryable();
        }

        public IQueryOver<FieldValue, FieldValue> FindAllFieldValuesQueryOver()
        {
            return FieldValueRepository.FindAllQueryOver();
        }

        #endregion

        #region Sections
        public Schema GetSchema(int id)
        {
            return this.SchemaRepository.Get(id);
        }

        public Schema SaveSchema(Schema schema)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingSchema(schema, e);

            if (!e.Cancel)
            {
                var savedField = this.SchemaRepository.SaveOrUpdate(schema);

                OnAfterSavingSchema(schema, e);

                return savedField;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Schema UpdateSchema(Schema schema)
        {
            return this.SchemaRepository.SaveOrUpdate(schema);
        }

        public Schema GetSchema(string code)
        {
            return this.SchemaRepository.FindOne(x => x.Code == code);
        }

        public void DeleteSchema(Schema schema)
        {
            var e = new DeleteEventArgs();

            OnDeletingSchemaValidation(schema, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingSchema(schema, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            //Borramos el schema
            SchemaRepository.Delete(schema);
        }

        public void DeleteSchema(int id)
        {
            var schema = this.SchemaRepository.Get(id);

            DeleteSchema(schema);
        }

        public Schema GetPreviousSchema(Schema schema)
        {
            return SchemaRepository.FindOne(x => x.Entity == schema.Entity && x.Position == schema.Position - 1);
        }

        public Schema GetNextSchema(Schema schema)
        {
            return SchemaRepository.FindOne(x => x.Entity == schema.Entity && x.Position == schema.Position + 1);
        }

        public Schema GetLastSchema(Schema schema)
        {
            return SchemaRepository.FindAll().Where(x => x.Entity == schema.Entity).OrderByDescending(x => x.Position).FirstOrDefault();
        }

        public Schema GetFirstSchema(Schema schema)
        {
            return SchemaRepository.FindAll().Where(x => x.Entity == schema.Entity).OrderBy(x => x.Position).FirstOrDefault();
        }

        public void ToggleSchemaElementPosition(Schema fromElementPosition, Schema toElementPosition)
        {
            if (fromElementPosition != null && toElementPosition != null && fromElementPosition.Position > 0 && toElementPosition.Position > 0)
            {
                int auxPosition = fromElementPosition.Position;
                fromElementPosition.Position = toElementPosition.Position;
                toElementPosition.Position = auxPosition;

                SchemaRepository.SaveOrUpdate(fromElementPosition);
                SchemaRepository.SaveOrUpdate(toElementPosition);
            }
        }

        public IList<Schema> FindSchemaByCodeExceptActual(string code, int id)
        {
            return this.SchemaRepository.FindAll().Where(field => field.Code == code && field.Id != id).ToList();
        }

        /// <summary>
        /// Crea una copia del esquema de metadatos duplicando tambien los metadatos
        /// </summary>
        /// <param name="original">esquema original</param>
        /// <returns></returns>
        public Schema CreateAndSaveSchemaCopy(Schema original)
        {
            var e = new SaveEventArgs();

            OnBeforeCopingSchema(original, e);

            var copy = original.Clone() as Schema;

            //Cambiamos el nombre
            copy.Code = GenerateSchemaCode();

            GenerateSchemaNameCopy(copy);

            //Ponemos de ultimo el nuevo esquema creado
            copy.Position = this.FindSchemasByEntityName(copy.Entity).Count + 1;

            //Asociamos el esquema a los mismos tipos del esquema original
            if (original.Types != null)
            {
                copy.Types = new List<EntityTypeBase>();

                foreach (var entityType in original.Types)
                {
                    copy.Types.Add(entityType);
                }
            }

            this.SaveSchema(copy);

            //Creamos una copia de los metadatos
            if (original.Fields != null)
            {
                foreach (var field in original.Fields)
                {
                    CreateBaseFieldCopy(field, copy);
                }
            }

            OnAfterCopingSchema(copy, e);

            return copy;
        }



        internal Field CreateBaseFieldCopy(Field original, Schema schema)
        {
            var copy = original.Clone() as Field;

            copy.Code = GenerateFieldCode(schema);

            schema.AddField(copy);

            GenerateFieldNameCopy(copy);

            var lastField = this.GetLastField(copy);

            copy.Position = lastField != null ? lastField.Position + 1 : 1;

            //Copiamos los roles que pueden ver el campo.
            if (original.ViewRoles != null)
            {
                foreach (var role in original.ViewRoles)
                {
                    copy.ViewRoles.Add(role);
                }
            }

            //Copiamos los roles que pueden editar el campo
            if (original.EditRoles != null)
            {
                foreach (var role in original.EditRoles)
                {
                    copy.EditRoles.Add(role);
                }
            }

            return this.SaveField(copy);

        }

        internal void GenerateFieldNameCopy(Field copy)
        {

            var fields = this.FindFieldsBySection(copy.Schema.Id);

            var field = fields.Where(x => x.Name.SingleString == copy.Name.SingleString).FirstOrDefault();

            if (field != null && field != copy)
            {
                var nameValues = copy.Name.Languages.ToDictionary(language => language, language => string.Format("{0}({1})", copy.Name.ToString(language), "copy"));

                copy.Name = new CultureString(nameValues, copy.Name.DefaultLanguage);

                GenerateFieldNameCopy(copy);
            }

        }

        internal void GenerateSchemaNameCopy(Schema copy)
        {

            var nameValues = copy.Name.Languages.ToDictionary(language => language, language => string.Format("{0}({1})", copy.Name.ToString(language), "copy"));

            copy.Name = new CultureString(nameValues, copy.Name.DefaultLanguage);

            var schemas = this.FindSchemasByEntityName(copy.Entity);

            var schema = schemas.Where(x => x.Name.SingleString == copy.Name.SingleString).FirstOrDefault();

            if (schema != null)
            {
                GenerateSchemaNameCopy(copy);
            }

        }

        internal void GenerateSchemaCodeCopy(Schema copy)
        {
            copy.Code = string.Format("{0}(copy)", copy.Code);

            if (this.GetSchema(copy.Code) != null)
            {
                GenerateSchemaCodeCopy(copy);
            }
        }



        public IList<Schema> FindAllSchemas()
        {
            return SchemaRepository.FindAll().ToList();
        }

        public IList<Schema> FindOwnSchemas(EntityTypeBase entityType)
        {
            return (from schema in this.SchemaRepository.FindAll() where schema.Types.Contains(entityType) select schema).ToList();
        }

        public IList<Schema> FindSchemasByEntityName(string entityName)
        {
            return SchemaRepository.FindAll()
                .Where(x => x.Entity == entityName.ToLower())
                .ToList();
        }

        /// <summary>
        /// Intercambia las posiciones de los campos pasados como parámetro
        /// </summary>
        /// <param name="section1"></param>
        /// <param name="schema2"></param>
        public void ChangeSchemaEntryPositions(Schema section1, Schema schema2)
        {
            if (section1 != null && schema2 != null && section1.Position > 0 && schema2.Position > 0)
            {
                int aux = section1.Position;
                section1.Position = schema2.Position;
                schema2.Position = aux;

                SchemaRepository.Update(section1);
                SchemaRepository.Update(schema2);
            }
        }

        /// <summary>
        /// Cambia el esquema del metadato definido por el parametro <paramref name="field"/>, y le
        /// define como nuevo esquema el identificado por el parametro <paramref name="newSchema"/>.
        /// </summary>
        /// <param name="field">Metadato al que se desea cambiar el esquema.</param>
        /// <param name="newSchema">Nuevo esquema.</param>
        /// <returns>Valor que define si la operación fue exitosa.</returns>
        public bool ChangeFieldSchema(Field field,Schema newSchema)
        {
            field.Schema = newSchema;
            FieldRepository.Update(field);
            return true;
        }

        #endregion

        public ListElement GetListElement(int id)
        {
            return this.ListElementRepository.Get(id);
        }

        public ListElement SaveListElement(ListElement listElement)
        {
            return this.ListElementRepository.SaveOrUpdate(listElement);
        }

        public ListElement UpdateListElement(ListElement listElement)
        {
            return this.ListElementRepository.SaveOrUpdate(listElement);
        }

        public void DeleteListElement(ListElement listElement)
        {
            this.ListElementRepository.Delete(listElement);
        }

        public void DeleteAllOrphanListElements()
        {
            var orphanListElements = this.ListElementRepository.FindAll().Where(x => x.Field == null);

            foreach (var orphanListElement in orphanListElements)
            {
                DeleteListElement(orphanListElement);
            }
        }

        public void DeleteListElement(int id)
        {
            this.ListElementRepository.Delete(this.ListElementRepository.Get(id));
        }

        public void DeleteAllListElements(Field field)
        {
            if (field != null && field.Type == FieldType.List)
            {
                foreach (var element in (field).ListElements)
                {
                    this.ListElementRepository.Delete(element);
                }
            }
        }

        public void DeleteAllMasterListElements(Guid masterListId)
        {
            var masterList = MasterListRepository.Get(masterListId);

            if (masterList != null)
            {
                foreach (var element in masterList.ListElements)
                {
                    var duplicates = MasterListElementRepository.FindAll().Where(x => x.Code == element.Code);

                    if (duplicates.Count() > 0)
                    {
                        foreach (var duplicate in duplicates)
                        {
                            MasterListElementRepository.Delete(duplicate);

                        }
                    }
                }
            }
        }

        public void DeleteMasterListElement(MasterListElement element)
        {
            var masterListElements = MasterListElementRepository.FindAll().Where(x => x.Position > element.Position);

            foreach (var masterListElement in masterListElements)
            {
                masterListElement.Position--;
                MasterListElementRepository.SaveOrUpdate(masterListElement);
            }

            MasterListElementRepository.Delete(element);
        }

        public IQueryable<ListElement> FindAllListElements()
        {
            return this.ListElementRepository.FindAll();
        }

        public IQueryable<ListElement> FindAllListElementsOrdered()
        {
            return this.ListElementRepository.FindAll().OrderBy(x => x.Position);
        }

        public IQueryable<ListElement> FindListElementsByName(string searchString)
        {
            throw new NotImplementedException();
        }

        public MasterList GetMasterList(Guid id)
        {
            return this.MasterListRepository.Get(id);
        }

        public MasterList GetMasterList(string code)
        {
            return this.MasterListRepository.FindOne(x => x.Code == code);
        }

        public IList<MasterListElement> FindAllMasterListElementsByMasterList(MasterList masterList)
        {
            return this.MasterListElementRepository.FindAll().Where(x => x.MasterList == masterList).ToList();
        }

        public IList<MasterListElement> FindAllMasterListElementsByMasterListAndCode(MasterList masterList, string masterListElementCode)
        {
            return this.MasterListElementRepository.FindAll().Where(x => x.MasterList == masterList && x.Code == masterListElementCode).ToList();
        }

        public IList<MasterListElement> FindAllMasterListElementsByMasterListAndCodeExceptMasterListElement(MasterList masterList, string masterListElementCode, int elementId)
        {
            return this.MasterListElementRepository.FindAll().Where(x => x.MasterList == masterList && x.Code == masterListElementCode && x.Id != elementId).ToList();
        }

        public MasterListElement GetMasterListElement(int id)
        {
            return this.MasterListElementRepository.Get(id);
        }

        public MasterListElement GetMasterListElementByReferenceAndMasterListId(Guid masterListId, string code)
        {
            var masterList = this.MasterListRepository.Get(masterListId);

            return masterList.ListElements.SingleOrDefault(x => x.Code == code);
        }


        public MasterListElement SaveMasterListElement(MasterListElement element)
        {
            return this.MasterListElementRepository.SaveOrUpdate(element);
        }

        public IList<MasterList> FindAllMasterLists()
        {
            return this.MasterListRepository.FindAll().OrderBy(x => x.Name).ToList();
        }

        public bool CanDeleteMasterListElement(int id)
        {
            var masterListElement = GetMasterListElement(id);

            if (masterListElement == null)
            {
                return true;
            }

            var fieldValues = FindAllFieldValues().Where(x => x.Value != null && x.Field.Type == FieldType.MasterList);

            foreach (var masterListValue in fieldValues)
            {
                if (masterListValue.Value == null)
                {
                    continue;
                }
                if (masterListValue.Value.Contains(","))
                {
                    // Se trata de una lista anidada
                    if (masterListValue.Value.Split(',').Any(code => code == masterListElement.Code))
                    {
                        return false;
                    }
                }
                else
                {
                    // Lista no anidada
                    if (masterListValue.Value == masterListElement.Code)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public MasterListElement GetPreviousMasterListElement(MasterListElement masterListElement)
        {
            return MasterListElementRepository.FindOne(x => x.MasterList == masterListElement.MasterList && x.Position == masterListElement.Position - 1);
        }

        public MasterListElement GetNextMasterListElement(MasterListElement masterListElement)
        {
            return MasterListElementRepository.FindOne(x => x.MasterList == masterListElement.MasterList && x.Position == masterListElement.Position + 1);
        }

        public MasterListElement GetFirstMasterListElement(MasterListElement masterListElement)
        {
            return MasterListElementRepository.FindAll().Where(x => x.MasterList == masterListElement.MasterList).OrderBy(x => x.Position).FirstOrDefault();

        }

        public MasterListElement GetLastMasterListElement(MasterListElement masterListElement)
        {
            return MasterListElementRepository.FindAll().Where(x => x.MasterList == masterListElement.MasterList).OrderByDescending(x => x.Position).FirstOrDefault();
        }

        public void ToggleMasterListElementElementPosition(MasterListElement fromElementPosition, MasterListElement toElementPosition)
        {
            if (fromElementPosition != null && toElementPosition != null && fromElementPosition.Position > 0 && toElementPosition.Position > 0)
            {
                int auxPosition = fromElementPosition.Position;
                fromElementPosition.Position = toElementPosition.Position;
                toElementPosition.Position = auxPosition;

                MasterListElementRepository.SaveOrUpdate(fromElementPosition);
                MasterListElementRepository.SaveOrUpdate(toElementPosition);
            }
        }

        public void DeleteMasterList(MasterList masterList)
        {
            var e = new DeleteEventArgs();

            var fields = FindAllFields().Where(x => x.MasterList == masterList);

            if (fields.Count() > 0)
            {
                e.Message = string.Format("No se puede borrar la lista {0} porque esta asociada asociada al campo {1}.", masterList.Name, fields.ToList()[0].Name.SingleString);
                e.Cancel = true;
            }

            var listElements = FindAllMasterListElements().Where(x => x.ChildList == masterList);
            if (listElements.Count() > 0)
            {
                e.Message = string.Format("No se puede borrar la lista {0} porque esta siendo utilizada como lista anidada de {1}", masterList.Name, listElements.ToList()[0].ChildList.Name);
                e.Cancel = true;
            }

            if (!e.Cancel)
            {
                MasterListRepository.Delete(masterList);
            }
            else
            {
                throw new OperationNotPossibleException(e.Message);
            }
        }

        public void SaveMasterList(MasterList item)
        {
            MasterListRepository.SaveOrUpdate(item);
        }

        public IQueryable<MasterListElement> FindAllMasterListElements()
        {
            return MasterListElementRepository.FindAll().AsQueryable();
        }

        public EntityTypeBase GetEntityType(Guid id)
        {
            return this.EntityTypeRepository.Get(id);
        }

        public EntityTypeBase GetEntityType(string code)
        {
            return this.EntityTypeRepository.FindAll().FirstOrDefault(x => x.Code == code);
        }

        public EntityTypeBase SaveEntityType(EntityTypeBase entityType)
        {
            return this.EntityTypeRepository.SaveOrUpdate(entityType);
        }

        public EntityTypeBase UpdateEntityType(EntityTypeBase entityType)
        {
            return this.EntityTypeRepository.SaveOrUpdate(entityType);
        }

        public void DeleteEntityType(EntityTypeBase entityType)
        {
            this.EntityTypeRepository.Delete(entityType);
        }

        public void DeleteEntityType(int id)
        {
            this.EntityTypeRepository.Delete(this.EntityTypeRepository.Get(id));
        }

        public IQueryable<EntityTypeBase> FindAllEntityTypes()
        {
            // Como Entity es una propiedad calculada, sin ToList da problemas.
            return this.EntityTypeRepository.FindAll().ToList().AsQueryable();
        }

        public IQueryable<EntityTypeBase> FindAllEntitiesWithTypes()
        {
            return this.FindAllEntityTypes()
                .Distinct(new EntityTypeEntityComparer())
                .OrderBy(x => x.Entity).AsQueryable();
        }

        public IQueryOver<EntityTypeBase, EntityTypeBase> FindAllEntityTypesQueryOver()
        {
            return this.EntityTypeRepository.FindAllQueryOver();
        }

        public IList<string> FindAllTypesOfEntities()
        {
            return this.FindAllEntityTypesQueryOver().Select(
                Projections.Distinct(Projections.ProjectionList()
                    .Add(Projections.SqlProjection("type", new[] { "type" }, new NHibernate.Type.IType[] { NHibernateUtil.String })))).List<string>();
        }

        public bool ExistEntity(string entity)
        {
            return this.EntityTypeRepository.FindAll().ToList().Any(x => !string.IsNullOrEmpty(x.Entity) && x.Entity.ToLower().Equals(entity));
        }

        public IQueryable<EntityTypeBase> FindEntityTypesByEntityName(string searchString)
        {
            // Como Entity es una propiedad calculada, sin ToList da problemas.
            return this.FindAllEntityTypes().ToList().Where(x => x.Entity.ToLowerInvariant() == searchString.ToLowerInvariant()).AsQueryable();
        }

        public IQueryable<EntityTypeBase> FindAllEntitiesTypesBySchema(Schema schema)
        {
            return this.FindAllEntityTypes().Where(x => x.Schemas != null && x.Schemas.Contains(schema));
        }

        public IQueryable<EntityTypeBase> FindAllEntitiesTypesByWorkflow(Workflow workflow)
        {
            return this.FindAllEntityTypes().Where(x => x.Workflow != null && x.Workflow.Id == workflow.Id);
        }

        /// <summary>
        /// Obtiene el campo que está una posición por delante del campo pasado como parámetro (en el mismo esquema)
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        public Field GetPreviousField(Field field)
        {
            var previous = FieldRepository.FindOne(x => x.Schema == field.Schema && x.Position == field.Position - 1);

            return previous;
        }

        /// <summary>
        /// Obtiene el campo que está una posición por detrás del campo pasado como parámetro (en el mismo esquema)
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        public Field GetNextField(Field field)
        {
            var next = FieldRepository.FindOne(x => x.Schema == field.Schema && x.Position == field.Position + 1);

            return next;
        }


        /// <summary>
        /// Obtiene el campo que está en última posición de la sección del campo pasado como parámetro
        /// </summary>
        /// <param name="field"></param>
        /// <returns></returns>
        public Field GetLastField(Field field)
        {
            return FieldRepository.FindAll().Where(x => x.Schema == field.Schema).OrderByDescending(x => x.Position).FirstOrDefault();
        }

        /// <summary>
        /// Intercambia las posiciones de los campos pasados como parámetro
        /// </summary>
        /// <param name="field1"></param>
        /// <param name="field2"></param>
        public void ChangeEntryPositions(Field field1, Field field2)
        {
            if (field1 != null && field2 != null && field1.Position > 0 && field2.Position > 0)
            {
                int aux = field1.Position;
                field1.Position = field2.Position;
                field2.Position = aux;

                FieldRepository.SaveOrUpdate(field1);
                FieldRepository.SaveOrUpdate(field2);
            }
        }

        /// <summary>
        /// Comprueba si existe un esquema en la entidad o en alguno de sus padres
        /// </summary>
        /// <param name="schema"></param>
        /// <param name="entityType"></param>
        /// <returns></returns>
        public bool ExistsSchema<T>(T entityType, Schema schema) where T : EntityTypeBase, IComposite<T>
        {
            do
            {
                foreach (var s in entityType.Schemas)
                {
                    if (s.Code == schema.Code)
                    {
                        return true;
                    }
                }
                entityType = entityType.Parent as T;

            } while (entityType != null);

            return false;
        }

        public bool ExistsSchema(string code)
        {
            return this.FindAllSchemas().Count(x => x.Code.ToLower() == code.ToLower()) > 0;
        }


        public IList<Schema> FindAllSchemas<T>(T entityType) where T : EntityTypeBase
        {
            var schemas = new List<Schema>();

            do
            {
                foreach (var s in entityType.Schemas)
                {
                    if (!schemas.Contains(s))
                    {
                        schemas.Add(s);
                    }
                }

                var parentProperty = entityType.GetType().GetProperty("Parent");

                if (parentProperty != null)
                {
                    entityType = (T)parentProperty.GetValue(entityType, null);
                }
                else
                {
                    entityType = null;
                }

            } while (entityType != null);

            return schemas;
        }

        public EntityTypeBase AddSchemasToSimpleType<T>(T entityType, string schemasIds) where T : EntityTypeBase
        {
            // Desvinculamos todos los esquemas
            foreach (var schema in FindOwnSchemas(entityType))
            {
                entityType.RemoveSchema(schema);
            }

            // Vinculamos los nuevos esquemas
            if (!string.IsNullOrEmpty(schemasIds))
            {
                foreach (var s in schemasIds.Split(','))
                {
                    int schemaId;
                    if (int.TryParse(s, out schemaId))
                    {
                        var schema = GetSchema(schemaId);

                        entityType.AddSchema(schema);

                    }
                }
            }

            return entityType;
        }

        public EntityTypeBase AddSchemasToHierarchicalType<T>(T entityType, string schemasIds) where T : EntityTypeBase, IComposite<T>
        {
            // Desvinculamos todos los esquemas
            foreach (var schema in FindAllSchemas(entityType))
            {
                entityType.RemoveSchema(schema);
            }

            // Vinculamos los nuevos esquemas
            if (!string.IsNullOrEmpty(schemasIds))
            {
                foreach (var s in schemasIds.Split(','))
                {
                    int schemaId;
                    if (int.TryParse(s, out schemaId))
                    {
                        var schema = GetSchema(schemaId);

                        // Comprobamos si el esquem lo tiene asignado porque viene heredado
                        // en ese caso no se lo asignamos porque se duplicaría
                        bool isInherited = false;
                        var parent = entityType.Parent;
                        while (parent != null)
                        {
                            if (parent.Schemas.Contains(schema))
                            {
                                isInherited = true;
                                break;
                            }
                            parent = parent.Parent;
                        }

                        if (!isInherited)
                        {
                            entityType.AddSchema(schema);
                        }
                    }
                }
            }

            return entityType;
        }

        public bool SomeSchemaAvailable(EntityTypeBase entityType)
        {
            return SomeSchemaAvailable(entityType, false);
        }

        public bool SomeSchemaAvailable(EntityTypeBase entityType, bool editMode)
        {
            if (entityType != null && entityType.Schemas != null && entityType.Schemas.Count > 0)
            {
                // Comprobamos si hay algún esquema visible y con campos
                foreach (var schema in entityType.Schemas)
                {
                    if (HasSchemaVisibleFields(schema, editMode, false))
                        return true;

                }
            }

            // Comprobamos si tiene algún esquema por venir heredado
            if (entityType != null && entityType.GetType().GetProperty("Parent") != null)
            {
                if (SomeSchemaAvailable(entityType.GetType().GetProperty("Parent").GetValue(entityType, null) as EntityTypeBase, editMode))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Comprueba que el usuario actual tiene alguno de los roles indicados
        /// </summary>        
        public bool HasSomeRolePermission(IEnumerable<IEntity<Guid>> roles)
        {
            foreach (var role in roles)
            {
                if (IsInRole(role as Role))
                {
                    return true;
                }
            }

            return false;
        }

        public bool HasSchemaCompulsoryFields(Schema schema, bool isEditMode)
        {
            if (schema.Fields.Count > 0 && !schema.Hidden)
            {
                var user = HttpContext.Current.User;

                if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
                {
                    return true;
                }

                if (isEditMode)
                {
                    // Validamos que el usuario actual tenga permisos 
                    // para EDITAR algún campo del esquema
                    foreach (var field in schema.Fields)
                    {
                        foreach (var role in field.EditRoles)
                        {
                            if (IsInRole(role as Role) && field.Compulsory)
                            {
                                return true;
                            }
                        }
                    }
                }
                else
                {
                    // Validamos que el usuario actual tenga permisos 
                    // para VER algún campo del esquema
                    foreach (var field in schema.Fields)
                    {
                        foreach (var role in field.ViewRoles)
                        {
                            if (IsInRole(role as Role) && field.Compulsory)
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        public bool HasSchemaVisibleFields(Schema schema, bool isEditMode)
        {
            return HasSchemaVisibleFields(schema, isEditMode, false);
        }

        public bool HasVisibleFieldsOnNewMode(Schema schema)
        {
            if (schema.Fields.Count > 0 && !schema.Hidden)
            {
                var user = HttpContext.Current.User;

                if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
                {
                    return true;
                }

                foreach (var field in schema.Fields)
                {

                    if (CheckFieldPermission(field.EditRoles, user))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool HasSchemaVisibleFields(Schema schema, bool isEditMode, bool feature)
        {
            return HasSchemaVisibleFields(schema, isEditMode, feature, false);
        }

        /// <summary>
        /// Comprueba si un esquema concreto tiene algún campo visible, y con permisos para el usuario actual
        /// </summary>
        /// <param name="schema">Esquema donde se comprueba si hay algún campo visible</param>
        /// <param name="isEditMode">Indica si se está en la vista de ver o de editar</param>
        /// <param name="feature">Determina si solo debe buscar en los metadatos destacados</param>
        /// <param name="sign">indica si solo se va a verificar los metadatos de tipo firma</param>
        /// <returns></returns>
        public bool HasSchemaVisibleFields(Schema schema, bool isEditMode, bool feature, bool sign)
        {
            if (schema.Fields.Count > 0 && !schema.Hidden)
            {
                var user = HttpContext.Current.User;

                if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
                {
                    return true;
                }

                if (isEditMode)
                {
                    // Validamos que el usuario actual tenga permisos 
                    // para EDITAR algún campo del esquema
                    foreach (var field in schema.Fields)
                    {

                        if (CheckFieldPermission(field.EditRoles, user))
                        {
                            return true;
                        }

                        //Si no tiene permiso de editar pero si tiene permiso de ver.
                        if (CheckFieldAccess(user, field))
                        {
                            return true;
                        }

                    }
                }
                else
                {
                    // Validamos que el usuario actual tenga permisos 
                    // para VER algún campo del esquema

                    var fields = schema.Fields;

                    if (feature)
                    {
                        fields = fields.Where(x => x.Featured).ToList();
                    }

                    if (sign)
                    {
                        fields = fields.Where(x => x.Type == FieldType.SigninContent).ToList();
                    }

                    foreach (var field in fields)
                    {
                        if (CheckFieldAccess(user, field))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Comprueba si el usuario actual pertenece al rol indicado
        /// </summary>
        private bool IsInRole(Role role)
        {
            if (role == null)
            {
                return false;
            }

            return role.IsCurrentUserInRole();
        }
        public bool SomeSchemaAvailable(IEnumerable<Schema> schemas, bool editMode)
        {
            return SomeSchemaAvailable(schemas, editMode, false);
        }

        public bool SomeSchemaAvailable(IEnumerable<Schema> schemas, bool editMode, bool feature)
        {
            var hasSchemaAvailable = false;

            if (schemas.Count() > 0)
            {
                // Comprobamos si hay algún esquema visible y con campos
                foreach (var schema in schemas)
                {
                    hasSchemaAvailable = HasSchemaVisibleFields(schema, editMode, feature);

                    if (hasSchemaAvailable)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool SomeSchemaWithSign(IEnumerable<Schema> schemas, bool editMode)
        {
            if (schemas.Any())
            {
                // Comprobamos si hay algún esquema visible y con campos
                foreach (var schema in schemas)
                {
                    if (HasSchemaVisibleFields(schema, editMode, false, true))
                        return true;
                }
            }
            
            return false;
        }

        public SetMetadataSerializerResult SetSerializedMetadata(XmlMetadataSerializer metadata, StaticContent content, string entityTypeCode, bool isTest)
        {
            var entityType = this.GetEntityType(entityTypeCode);
            return SetSerializedMetadata(metadata, content, entityType, isTest);
        }

        public SetMetadataSerializerResult SetSerializedMetadata(XmlMetadataSerializer metadata, StaticContent content, EntityTypeBase entityType, bool isTest)
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var result = new SetMetadataSerializerResult() { IsValid = true };

            if (metadata != null)
            {
                foreach (var m in metadata)
                {
                    try
                    {
                        var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                        var root = repositoryService.GetRepository(FileRepository.CustomFileRepository).RootPath;

                        var fieldValue = content.GetFieldValue(m.Key);

                        var currentMetadata = m;

                        var field = fieldValue == null ? this.GetField(currentMetadata.Key) : fieldValue.Field;

                        string metadataValue = string.Empty;

                        if (fieldValue == null)
                        {
                            if (field != null)
                            {
                                if (field.Type.ToLower() == "image")
                                {

                                    if (System.IO.File.Exists(System.IO.Path.Combine(root, m.Value)))
                                    {
                                        var newName = Regex.Split(m.Value, "(\\\\|\\/)").Last();
                                        var file = new Core.Contents.File
                                        {
                                            Name = m.Value,
                                            Code = "field_" + m.Value + "_" + DateTime.Now.Ticks,
                                            Path = m.Value,
                                            Size = 2296,
                                            MimeType = MimeHelper.MimeType(m.Value),
                                            Parent = content,
                                            RepositoryName = FileRepository.CustomFileRepository
                                        };


                                        content.AddChildren(file);
                                        var id = contentService.SaveFile(file, true);
                                        file.Path = id.Id.ToString() + "_" + newName;
                                        metadataValue = id.Id.ToString();


                                        FileRepository fileRepository = repositoryService.GetRepository(FileRepository.CustomFileRepository);
                                        Stream imageFile = fileRepository.GetContent(m.Value);

                                        fileRepository.SaveContent(imageFile, file);

                                    }
                                    else
                                    {
                                        result.IsValid = false;
                                        result.WarningMessages.Add(string.Format("Error de validación para el campo {0} de la entidad {1}: no se encuentra el File especificado", currentMetadata.Key, content.Code));
                                    }
                                }
                                else
                                {
                                    metadataValue = m.Value;
                                }
                            }
                        }
                        else
                        {
                            if (fieldValue.Field.Type.ToLower() == "image")
                            {
                                if (System.IO.File.Exists(System.IO.Path.Combine(root, m.Value)))
                                {
                                    var newName = Regex.Split(m.Value, "(\\\\|\\/)").Last();
                                    var file = new Core.Contents.File
                                    {
                                        Name = m.Value,
                                        Code = "field_" + m.Value + "_" + DateTime.Now.Ticks,
                                        Path = "_" + newName,
                                        Size = 2296,
                                        MimeType = MimeHelper.MimeType(m.Value),
                                        Parent = content,
                                        RepositoryName = FileRepository.CustomFileRepository
                                    };
                                    content.AddChildren(file);
                                    var id = contentService.SaveFile(file);
                                    file.Path = id.Id.ToString() + "_" + newName;
                                    metadataValue = id.Id.ToString();

                                    FileRepository fileRepository = repositoryService.GetRepository(FileRepository.CustomFileRepository);
                                    Stream imageFile = fileRepository.GetContent(m.Value);

                                    fileRepository.SaveContent(imageFile, file);


                                }
                                else
                                {
                                    metadataValue = fieldValue.Value;
                                    result.IsValid = false;
                                    result.WarningMessages.Add(string.Format("Error de validación para el campo {0} de la entidad {1}: no se encuentra el File especificado", currentMetadata.Key, content.Code));
                                }
                            }
                            else
                            {
                                metadataValue = m.Value;
                            }
                        }


                        var validationMessage = string.Empty;

                        if (field != null)
                        {
                            if (entityType != null && !string.IsNullOrEmpty(entityType.Entity))
                            {
                                if (entityType.Entity.ToLower().Equals("document") ||
                                    entityType.Entity.ToLower().Equals("casefolder") ||
                                    entityType.Entity.ToLower().Equals("container"))
                                {
                                    validationMessage = field.ValidateValue(metadataValue, content);
                                }
                            }

                            if (string.IsNullOrEmpty(validationMessage))
                            {
                                if (field.Type == FieldType.MasterList)
                                {
                                    // Caso especial para listas maestras, trabajamos con id en lugar de code, pues sino hay problemas con los popups
                                    var masterListElement = this.FindAllMasterListElements().FirstOrDefault(x => x.Code == m.Value);

                                    if (masterListElement != null)
                                    {
                                        metadataValue = masterListElement.Id.ToString(CultureInfo.InvariantCulture);
                                    }
                                }

                                if (field.Type.Equals("Folder") ||
                                    field.Type.Equals("Organization") ||
                                    field.Type.Equals("User") ||
                                    field.Type.Equals("RoleLink"))
                                {
                                    metadataValue = field.FormatValue(null, metadataValue);
                                }
                                if (field.Type == FieldType.ContactDataBaseLink)
                                {
                                    var baseContact = new BaseContact();
                                    foreach (var Type in field.MinValue.Split(','))
                                    {
                                        var BaseContactService = this.GetBaseContactService(Type);
                                        if (BaseContactService == null)
                                        {
                                            validationMessage = string.Format("Tipo: {0} de contacto no encontrado", Type);
                                        }
                                        else
                                        {
                                            baseContact = BaseContactService.GetBaseContact(metadataValue);

                                            if (baseContact != null)
                                            {
                                                metadataValue = baseContact.Id.ToString();
                                                break;
                                            }
                                        }
                                    }
                                    if (baseContact==null)
                                    {
                                        validationMessage = string.Format("No existe el contacto: {0}",metadataValue);
                                    }
                                    
                                }
                                if (field.Type.Equals("Table"))
                                {
                                    var oldFieldValue = content.GetFieldValue(field.Code);
                                    metadataValue = ImportRowsInMetadataTable(oldFieldValue.RawValue, metadataValue, field);

                                }
                            }
                        }
                        else
                        {
                            validationMessage = "El campo no existe en abox";
                        }


                        if (!string.IsNullOrEmpty(validationMessage))
                        {
                            result.IsValid = false;
                            result.WarningMessages.Add(string.Format("Error de validación para el campo {0} de la entidad {1}: {2}", currentMetadata.Key, content.Code, validationMessage));
                        }
                        else
                        {
                            if (!isTest)
                            {
                                bool existFieldInSchemas = true;
                                if (entityType != null)
                                {
                                    // Validamos que el campo pertenezca al tipo del contenido
                                    var schemas = this.FindAllSchemas(entityType);
                                    existFieldInSchemas = schemas.Any(x => x.Fields.Contains(field));
                                }
                                if (existFieldInSchemas)
                                {

                                    // Añado o actualizo el valor del metadato

                                    content.SetFieldValue(field, metadataValue);

                                    if (entityType?.Entity.ToLower() == "user")
                                    {
                                        var fv = content.FieldValues.FirstOrDefault(x => x.Field == field);
                                        fv.AuditWithReference(content, "Actualización de metadatos.");
                                        contentService.SaveContent(content);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        result.WarningMessages.Add(e.Message);
                    }
                    
                }
            }

            return result;
        }

       
        /// <summary>
        /// Evalua si el usuario tiene permiso de ver el metadato
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public bool CheckFieldAccess(IPrincipal principal, Field field)
        {
            var roles = field.ViewRoles;

            return CheckFieldPermission(roles, principal);
        }

        /// <summary>
        /// Evalua si el usuario tiene pemiso de editar el metadato
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public bool CheckFieldEditPermission(IPrincipal principal, Field field)
        {
            var roles = field.EditRoles;

            return CheckFieldPermission(roles, principal);
        }

        private bool CheckFieldPermission(IEnumerable<IEntity<Guid>> roles, IPrincipal user)
        {
            if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner)) return true;
            //Comprobamos si el usuario tiene el rol necesario para editar el campo o es algún administrador
            foreach (Role role in roles)
            {

                if (role.IsCurrentUserInRole())
                {
                    return true;
                }
            }

            return false;
        }

        /*
         * EVENTS
         */

        public static event EventHandler<SaveEventArgs> BeforeSavingField;

        public void OnBeforeSavingField(Field field, SaveEventArgs e)
        {
            if (BeforeSavingField != null)
            {
                BeforeSavingField(field, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingField;

        public void OnAfterSavingField(Field field, SaveEventArgs e)
        {
            if (AfterSavingField != null)
            {
                AfterSavingField(field, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingSchema;

        public void OnBeforeSavingSchema(Schema schema, SaveEventArgs e)
        {
            if (BeforeSavingSchema != null)
            {
                BeforeSavingSchema(schema, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingSchema;

        public void OnAfterSavingSchema(Schema schema, SaveEventArgs e)
        {
            if (AfterSavingSchema != null)
            {
                AfterSavingSchema(schema, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> DeletingSchemaValidation;

        public void OnDeletingSchemaValidation(Schema schema, DeleteEventArgs e)
        {
            if (DeletingSchemaValidation != null)
            {
                DeletingSchemaValidation(schema, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingSchema;

        public void OnBeforeDeletingSchema(Schema schema, DeleteEventArgs e)
        {
            if (BeforeDeletingSchema != null)
            {
                BeforeDeletingSchema(schema, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> DeletingFieldValidation;

        private void OnDeletingFieldValidation(Field field, DeleteEventArgs e)
        {
            if (DeletingFieldValidation != null)
            {
                DeletingFieldValidation(field, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingField;

        private void OnBeforeDeletingField(Field field, DeleteEventArgs e)
        {
            if (BeforeDeletingField != null)
            {
                BeforeDeletingField(field, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeCopingSchema;

        public void OnBeforeCopingSchema(Schema schema, SaveEventArgs e)
        {
            if (BeforeCopingSchema != null)
            {
                BeforeCopingSchema(schema, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterCopingSchema;

        public void OnAfterCopingSchema(Schema copy, SaveEventArgs e)
        {
            if (AfterCopingSchema != null)
            {
                AfterCopingSchema(copy, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeCopingField;

        public void OnBeforeCopingField(Field field, SaveEventArgs e)
        {
            if (BeforeCopingField != null)
            {
                BeforeCopingField(field, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterCopingField;

        public void OnAfterCopingField(Field copy, SaveEventArgs e)
        {
            if (AfterCopingField != null)
            {
                AfterCopingField(copy, e);
            }
        }

        public BaseContact GetContactByType(Guid id, string TypeContactDataBaseLink)
        {
            var contactType = BaseContactProvider.GetContactType(TypeContactDataBaseLink);

            if (contactType == null) return null;

            var catalog = new AssemblyCatalog(contactType.Assembly);
            var container = new CompositionContainer(catalog);

            var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

            if (baseContactService != null)
            {
                return baseContactService.GetBaseContact(id);
            }

            return null;
        }

        public BaseContactProvider BaseContactProvider { get; set; }
        public BaseContact GetValueMetadataContactDataBaseLink(FieldValue originFv)
        {
            return GetValueMetadataContactDataBaseLink(originFv, true);
        }
        public BaseContact GetValueMetadataContactDataBaseLink(FieldValue originFv, bool isGetLocation)
        {
            BaseContact baseContact = null;
            Guid guid;
            if (originFv != null)
            {
                var contactsTypesDefined = originFv.Field.MinValue.Split(',');

                foreach (var contactTypeDefined in contactsTypesDefined)
                {
                    var contactType = BaseContactProvider.GetContactType(contactTypeDefined);

                    var catalog = new AssemblyCatalog(contactType.Assembly);
                    var container = new CompositionContainer(catalog);

                    var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                    if (baseContactService != null)
                    {
                        baseContact = (Guid.TryParse(originFv.Value, out guid)) ?baseContactService.GetBaseContact(guid) : baseContactService.GetBaseContact(originFv.Value);

                        if (baseContact != null)
                        {
                            if(isGetLocation)
                            {
                                break;
                            }
                            else
                            {
                                return baseContact;
                            }
                            
                        }
                    }
                }


                if (baseContact != null)
                {
                    var address = "";
                    var department = "";
                    var municipality = "";
                    var departments = GetMasterList("Dptos_COL");

                    if (!string.IsNullOrEmpty(baseContact.Address))
                    {
                        address = baseContact.Address;
                        if (address.Contains("#"))
                        {
                            address = baseContact.Address.Replace('#'.ToString(), "nro.");
                        }
                    }

                    if (!string.IsNullOrEmpty(baseContact.Department))
                    {
                        if (baseContact.Type.ToLower() == "espcontact")
                        {
                            department = GetDepartmentName(baseContact.Department, departments);
                        }
                        else
                        {
                            department = baseContact.Department;
                        }
                    }
                    else
                    {
                        //Buscar por Id
                        if (!string.IsNullOrEmpty(baseContact.Country))
                        {
                            var locationsIds = baseContact.Country.Split(',');

                            if (locationsIds.Length > 1)
                            {
                                if (int.TryParse(locationsIds[1], out int id))
                                {
                                    department = GetDepartmentNameByAboxId(id, departments);
                                }
                            }

                        }
                    }

                    if (!string.IsNullOrEmpty(baseContact.Municipality))
                    {
                        if (baseContact.Type.ToLower() == "espcontact")
                        {
                            municipality = GetMunicipalityName(baseContact.Municipality, baseContact.Department, departments);
                        }
                        else
                        {
                            municipality = baseContact.Municipality;
                        }
                    }
                    else
                    {
                        //Buscar por Id
                        if (!string.IsNullOrEmpty(baseContact.Country))
                        {
                            var locationsIds = baseContact.Country.Split(',');

                            if (locationsIds.Length > 2)
                            {
                                if (int.TryParse(locationsIds[1], out int depId))
                                {
                                    if (int.TryParse(locationsIds[2], out int munId))
                                    {
                                        department = GetMunicipalitytNameByAboxId(munId, depId, departments);
                                    }
                                }
                            }

                        }

                    }
                    baseContact.Address = address;
                    baseContact.Department = department;
                    baseContact.Municipality = municipality;
                    return baseContact;
                }
            }
            

            return baseContact;
        }

        private static string GetDepartmentName(string departmentCode, MasterList departments)
        {
            var rupDepartment = "";

            if (!string.IsNullOrEmpty(departmentCode))
            {
                rupDepartment = departmentCode.PadLeft(2, '0');
            }

            if (departments != null)
            {
                var department = departments.ListElements.Where(x => x.Code == rupDepartment).FirstOrDefault();

                if (department != null && department.Value != null)
                {
                    return department.Value.SingleString;
                }
            }

            return string.Empty;
        }

        public string GetCountryViewValue(string value)
        {
            var listlevel = 1;
            var nameResult = string.Empty;
            var countries = GetMasterList("Countries");
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var currentList = countries;

            if (countries != null)
            {
                foreach (var reference in value.Split(','))
                {
                    if (listlevel == 1)
                    {
                        var rootElement = (from e in countries.ListElements
                                           where e.Id == int.Parse(reference)
                                           select e).FirstOrDefault();

                        if (rootElement != null)
                        {
                            if (rootElement.IsInactive)
                            {
                                nameResult = string.Format("{0}", rootElement.Value.SingleString);
                            }
                            else
                            {
                                nameResult = string.Format("{0}", rootElement.Value.SingleString);
                            }

                            currentList = rootElement.ChildList;
                        }
                    }
                    else
                    {
                        if (reference != null && !string.IsNullOrEmpty(reference))
                        {
                            var result =
                                currentList.ListElements.SingleOrDefault(x => x.Id == int.Parse(reference));

                            if (result != null)
                            {
                                currentList = result.ChildList;

                                if (result.IsInactive)
                                {
                                    nameResult = nameResult + ", " + string.Format("{0}", result.Value.SingleString);
                                }
                                else
                                {
                                    nameResult = nameResult + ", " + string.Format("{0}", result.Value.SingleString);
                                }
                            }
                        }
                    }
                    listlevel++;
                }
            }

            return nameResult;
        }

        private static string GetDepartmentNameByAboxId(int elementId, MasterList departments)
        {
            if (departments != null)
            {
                var department = departments.ListElements.Where(x => x.Id == elementId).FirstOrDefault();

                if (department != null && department.Value != null)
                {
                    return department.Value.SingleString;
                }
            }

            return string.Empty;
        }


        private static string GetMunicipalityName(string municipalityCode, string departmentCode, MasterList departments)
        {
            var rupDepartment = "";

            if (!string.IsNullOrEmpty(departmentCode))
            {
                rupDepartment = departmentCode.PadLeft(2, '0');
            }

            if (departments != null)
            {
                var department = departments.ListElements.Where(x => x.Code == rupDepartment).FirstOrDefault();
                MasterListElement municipality;

                if (department != null)
                {
                    if (department.ChildList != null)
                    {
                        var rupMunicipality = "";
                        if (!string.IsNullOrEmpty(municipalityCode))
                        {
                            rupMunicipality = string.Format("{0}{1}", rupDepartment, municipalityCode.PadLeft(3, '0'));
                        }

                        municipality = department.ChildList.ListElements.Where(x => x.Code == rupMunicipality).FirstOrDefault();

                        if (municipality != null && municipality.Value != null)
                        {
                            return municipality.Value.SingleString;
                        }
                    }
                }

            }

            return string.Empty;
        }

        private static string GetMunicipalitytNameByAboxId(int municipalityId, int departmentId, MasterList departments)
        {
            if (departments != null)
            {
                var department = departments.ListElements.Where(x => x.Id == departmentId).FirstOrDefault();
                MasterListElement municipality;

                if (department != null)
                {
                    if (department.ChildList != null)
                    {

                        municipality = department.ChildList.ListElements.Where(x => x.Id == municipalityId).FirstOrDefault();

                        if (municipality != null && municipality.Value != null)
                        {
                            return municipality.Value.SingleString;
                        }
                    }
                }

            }

            return string.Empty;
        }

        public IBaseContactService GetBaseContactService(string typeContact)
        {
            var contactType = BaseContactProvider.GetContactType(typeContact);
            if (contactType == null) return null;
            var catalog = new AssemblyCatalog(contactType.Assembly);
            var container = new CompositionContainer(catalog);
            var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();
            return baseContactService;
        }

        private static string ImportRowsInMetadataTable(string oldfieldValue, string newfieldValue, Field metadata)
        {
        List<string> oldvaluesList= new List<string>();
        if (!string.IsNullOrEmpty(oldfieldValue))
        {
            oldvaluesList = oldfieldValue.Split('#').ToList();
        }
        List<string> newvaluesList;
        newvaluesList = newfieldValue.Split('#').ToList();
        foreach (var item in newvaluesList)
        {
            var listVirtual = item.Split('%').ToList();
            if (listVirtual.Count == 1)
            {
                    oldvaluesList.RemoveAt(0);
                    oldvaluesList.Insert(0, item);
                }
            else
            {
                if (int.TryParse(listVirtual[0], out int position))
                {
                    int number = position - 1;
                    if (number < 0)
                    {
                        continue;
                    }

                    var metadatabase = metadata.RawDefaultValue;

                    var metadatabasevalue = metadatabase.Split('#');

                    if (oldvaluesList.Count == 0)
                    {
                        for (int i = 1; i < position; i++)
                        {
                            oldvaluesList.Add("");
                        }
                        oldvaluesList.Add(listVirtual[1]);

                    }
                    else if (oldvaluesList.Count >= position)
                    {
                        oldvaluesList.RemoveAt(number);
                        oldvaluesList.Insert(number, listVirtual[1]);
                    }
                    else
                    {
                        var listFull = position - oldvaluesList.Count;
                        for (int i = 0; i < listFull - 1; i++)
                        {
                            oldvaluesList.Add("");
                        }
                        oldvaluesList.Add(listVirtual[1]);
                    }                    
                }
            }
        }
        string valuereturn = string.Join("#", oldvaluesList);
        return valuereturn;
        }

    }

}