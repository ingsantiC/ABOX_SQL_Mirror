using System.Linq;
using System.Web.UI.WebControls;
using Castle.Components.DictionaryAdapter.Xml;

namespace Adapting.Core.Web.Util
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Text;
    using System.Xml;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Metadata;
    using Common.Culture;
    using Contents;
    using Core.Metadata;
    using Microsoft.Practices.ServiceLocation;
    using System.Configuration;
    using Core.Membership;
    using Adapting.Core.Web.Extensions;
    using static Adapting.Core.Web.Util.DelegateUtils;
	 using Adapting.Core.Tasks;
    using Adapting.Core.Web.Settings;
    using System.ComponentModel.Composition.Hosting;
    using Adapting.Core.Interfaces;
    using NHibernate;
    using NHibernate.Burrow;
    using System.Web.Mvc;

    public class SerializeXmlUtil
    {
        public virtual IUserService UserService
        {
            get { return ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        public virtual IContentService ContentService
        {
            get { return ServiceLocator.Current.GetInstance<IContentService>(); }
        }

        public virtual ICustomFieldService CustomFieldService
        {
            get { return ServiceLocator.Current.GetInstance<ICustomFieldService>(); }
        }
        internal static PropertyInfo[] GetProperties<T>(T item) where T: StaticContent
        {
            var properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            // TODO :: el método GetProperties no devuelve las propiedades siempre en el mismo orden,
            // se debería establecer el orden en que queremos obtener estas propiedades

            return properties;
        }

        internal static PropertyInfo[] GetProperties(IEnumerable items)
        {
            var listType = items.GetType().GetGenericArguments()[0];

            var properties = listType.GetProperties(BindingFlags.Public | BindingFlags.Instance);            

            // TODO :: el método GetProperties no devuelve las propiedades siempre en el mismo orden,
            // se debería establecer el orden en que queremos obtener estas propiedades
          
            return properties;
        }

        internal void BuildLabelXml(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, bool includeFoliation = false, string xmlFoliation = "", bool isCheck = false)
        {
            BuildLabelXml(item, writer, properties, excludedProperties, string.Empty, includeFoliation, xmlFoliation, isCheck);
        }

        internal void BuildLabelXml(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, string entityName, bool includeFoliation = false, string xmlFoliation = "", bool isCheck = false)
        {
            BuildLabelXml(item, writer, properties, excludedProperties, entityName, false, includeFoliation, xmlFoliation, isCheck);
        }

        internal void BuildLabelXml(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, bool includeFoliation = false, string xmlFoliation = "", bool isCheck = false)
        {
            var localName = "";
            if (string.IsNullOrEmpty(entityName))
            {
                if (item is BaseContent bca)
                {
                    localName = bca.GetTypeUnproxied().Name.ToLower();
                }
                else
                {
                    localName = item.GetType().Name.ToLower();
                    if (localName.ToLower().EndsWith("field"))
                    {
                        localName = "field";
                    }
                }
            }
            else
            {
                localName = entityName;
            }

            writer.WriteStartElement(localName);

            if (includeFoliation)
            {
                var indiceDate = properties.FirstOrDefault(x => x.Name == "RecordDateCreated");

                if (indiceDate != null)
                {
                    var propertyXmlName = XmlLabelName(indiceDate);
                    var objValue = indiceDate.GetValue(item, null);

                    var value = ParseValue(objValue, item, indiceDate);

                    if (!isCheck)
                    {
                        WriteXmlElement(writer, "DateIndex", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                    }
                    else
                    {
                        if (DateTime.TryParse(value, out DateTime _value))
                        {
                            WriteXmlElement(writer, "DateIndex", _value.ToString("dd/MM/yyyy HH:mm:ss"));
                        }
                        else
                        {
                            WriteXmlElement(writer, "DateIndex", value);
                        }
                    }
                }
            }

            if (item is Task)
            {
                var arrayProperty = new List<string> { "SourceCode", "SourceName", "Category", "SourceState"};
                foreach (var propertyArray in arrayProperty)
                {
                    var property = properties.FirstOrDefault(x=>x.Name == propertyArray);

                    if (excludedProperties != null && !excludedProperties.Contains(property.Name))
                    {
                        var value = string.Empty;

                        var propertyXmlName = XmlLabelName(property);

                        var objValue = property.GetValue(item, null);

                        if (propertyXmlName == "Class")
                        {
                            Class clase = objValue as Class;
                            value = clase?.Id != Guid.Empty ? ParseValue(objValue, item, property) : string.Empty;
                        }
                        else
                        {
                            value = ParseValue(objValue, item, property);
                        }

                        WriteXmlElement(writer, propertyXmlName, value);

                        if (includeFoliation && objValue is EntityTypeBase)
                        {
                            var valueName = ((EntityTypeBase)objValue).Name.SingleString;
                            WriteXmlElement(writer, "EntityTypeName", valueName);
                        }

                        if (property.Name == "Folder" && localName == "document")
                        {
                            var sc = item as StaticContent;
                            WriteXmlElement(writer, "NameFolder", sc.Parent.Name);
                        }
                    }
                }
                if (item is Task)
                {
                    var itemTask = item as Task;
                    var content = ContentService.GetContent(itemTask.SourceId);
                    var medatada = GlobalSettings.Current.ListMetadataForTask;
                    #region Asignar contact a tarea
                    if (!string.IsNullOrEmpty(medatada))
                    {
                        foreach (var codeMetadata in medatada.Split(','))
                        {
                            var metadataTitle = CustomFieldService.GetField(codeMetadata);
                            if (content != null)
                            {
                                var FieldValue = content.GetFieldValue(codeMetadata);
                                if (FieldValue != null)
                                {
                                    var datosContact = CustomFieldService.GetValueMetadataContactDataBaseLink(FieldValue, false);
                                    if (datosContact != null)
                                    {
                                        WriteXmlElement(writer, "CODE_" + metadataTitle.Code, datosContact.Code);
                                        WriteXmlElement(writer, "NAME_" + metadataTitle.Code, datosContact.Name);

                                    }
                                    else
                                    {
                                        WriteXmlElement(writer, "CODE_" + metadataTitle.Code, string.Empty);
                                        WriteXmlElement(writer, "NAME_" + metadataTitle.Code, string.Empty);
                                    }
                                }
                                else
                                {
                                    WriteXmlElement(writer, "CODE_" + metadataTitle.Code, string.Empty);
                                    WriteXmlElement(writer, "NAME_" + metadataTitle.Code, string.Empty);
                                }
                            }
                            else
                            {
                                WriteXmlElement(writer, "CODE_" + metadataTitle.Code, string.Empty);
                                WriteXmlElement(writer, "NAME_" + metadataTitle.Code, string.Empty);
                            }
                        }
                    }
                    #endregion
                    
                    excludedProperties = new List<string> { "SourceCode", "SourceName", "Category", "SourceState" };
                }
            }

            if (item is AclCacheEntry)
            {
                var arrayProperty = new List<string> { "EntityType", "Name" };
                var AclCacheEntry = item as AclCacheEntry;
                foreach (var property in arrayProperty)
                {
                    var value = string.Empty;
                    string propertyXmlName = property;

                    switch (property)
                    {
                        case "EntityType":

                            var propertiesAclCacheEntry = AclCacheEntry.Content.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                            var objEntityType = GetPropertyValue(propertiesAclCacheEntry, AclCacheEntry.Content, "EntityType");
                            if (objEntityType != null && objEntityType is EntityTypeBase)
                            {
                                value = ((EntityTypeBase)objEntityType).Code;
                            }
                            WriteXmlElement(writer, propertyXmlName, value);
                            break;
                        case "Name":
                            value = AclCacheEntry.Content.Name;
                            WriteXmlElement(writer, propertyXmlName, value);
                            break;
                        default:
                            break;
                    }
                }

            }


            foreach (var property in properties.OrderBy(x => x.Name))
            {
                if (excludedProperties != null && !excludedProperties.Contains(property.Name))
                {
                    var value = string.Empty;

                    var propertyXmlName = XmlLabelName(property);

                    switch (property.PropertyType.Name)
                    {
                        case "IList`1":

                            var objValues = (IList)property.GetValue(item, null);

                            var valueList = new List<string>();

                            var isListElements = false;
                            if(localName== "evaluator")
                            {
                                writer.WriteStartElement("Datas");
                                foreach (var datas in objValues)
                                {
                                    writer.WriteStartElement("Data");
                                    var resultado = datas.GetType()
                                                 .GetProperties()
                                                 .Where(x => x.Name != "Empty")
                                                 .ToDictionary(p => p.Name, p => p.GetValue(datas, null));
                                    foreach (var data in resultado)
                                    {
                                        switch (data.Key)
                                        {
                                            //Título:
                                            case "Title":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Tipo:
                                            case "Type":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Formato:
                                            case "Format":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Nombre:
                                            case "Name":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Separador:
                                            case "Separator":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Valor:
                                            case "Value":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Modo entrada:	
                                            case "ModeIn":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Modo salida:
                                            case "ModeOut":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Modo normal:
                                            case "ModeNormal":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Modo histórico:	
                                            case "ModeHistorical":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Indice Inicial:	
                                            case "StarIndex":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;
                                            //Longitud De Valor:
                                            case "ValueLength":
                                                WriteXmlElement(writer, data.Key, data.Value.ToString());
                                                break;


                                            default:
                                                break;
                                        }



                                    }
                                    writer.WriteEndElement();
                                }
                                writer.WriteEndElement();
                                break;
                            }
                            if (localName == "field")
                            {
                                var metadata = item as Field;
                                if (metadata != null && metadata.Type == FieldType.List && property.Name == "ListElements")
                                {
                                    isListElements = true;
                                }
                            }

                            if (isListElements)
                            {
                                //Los elementos del metadato tipo lista, se exportan con el formato que se usa en el importador nombre código 
                                foreach (var element in objValues)
                                {
                                    var listElement = element as ListElement;
                                    if (listElement != null)
                                    {
                                        var propertyName = listElement.Value.SingleString;
                                        var propertyCode = listElement.Code;
                                        valueList.Add(string.Format("{0} _{1}_", propertyName, propertyCode));
                                    }
                                }
                            }
                            else if (propertyXmlName == "Children" && (localName == "casefoldertype" || localName == "documenttype"))
                            {
                                valueList.Add(objValues.Count.ToString());
                            }
                            else
                            {
                                foreach (var element in objValues)
                                {
                                    valueList.Add(ParseValue(element, item, property));
                                }
                            }

                            foreach (var element in valueList.OrderBy(x => x))
                            {
                                value += string.Format("{0}{1}", element, string.IsNullOrEmpty(element) ? null : ",");
                            }

                            if (value.LastIndexOf(',') != -1 && value.LastIndexOf(',') == value.Length - 1)
                            {
                                value = value.Substring(0, value.Length - 1);
                            }

                            WriteXmlElement(writer, propertyXmlName, value);

                            break;

                        case "IDictionary`2":

                            var itemsMetadata = (IDictionary)property.GetValue(item, null);

                            if (itemsMetadata.Count > 0)
                            {
                                writer.WriteStartElement("Metadata");

                                var metadataLabels = new Dictionary<string, string>();

                                var contentService = ServiceLocator.Current.GetInstance<IContentService>();

                                foreach (var key in itemsMetadata.Keys)
                                {
                                    value = string.Empty;

                                    var field = itemsMetadata[key] as FieldValue;
                                    if (!filterFeaturedFields || (filterFeaturedFields && ((Field)key).Featured))
                                    {
                                        string propertyName = string.Format("_{0}", ((Field)key).Code);
                                        if (metadataLabels.ContainsKey(propertyName)) continue;
                                        if (field != null && (field.Field.GetType() == typeof(ImageField) || field.Field.GetType() == typeof(VideoField) || field.Field.GetType() == typeof(FileField)))
                                        {
                                            var guid = ((IPropertyValue)itemsMetadata[key]).Value;

                                            if (guid.IsGuid())
                                            {
                                                var fileGuid = new Guid(guid);

                                                var file = contentService.GetFile(fileGuid);
                                                value = file != null ? file.Name : guid;
                                            }
                                        }
                                        else
                                        {
                                            var typeMetadata = key.GetType();
                                            switch (typeMetadata.Name)
                                            {
                                                case "StringField":
                                                    value = ((IPropertyValue)itemsMetadata[key]).Value;
                                                    value = ParseIfBoolean(value);
                                                    metadataLabels.Add(propertyName, value);
                                                    break;
                                                case "RoleLinkField":
                                                    var resul = RolelinkValue(((IPropertyValue)itemsMetadata[key]).Value);
                                                    if (resul.EndsWith(",")) { resul = resul.TrimEnd(','); }
                                                    metadataLabels.Add(propertyName, resul);
                                                    break;
                                                case "OrganizationField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid id);
                                                    var org = UserService.GetOrganization(id);
                                                    if (org != null)
                                                    {
                                                        metadataLabels.Add(propertyName, org.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "CaseFolderField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idc);
                                                    var caseFolder = contentService.GetContent(idc);
                                                    if (caseFolder != null)
                                                    {
                                                        metadataLabels.Add(propertyName, caseFolder.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "FolderField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idf);
                                                    var folder = contentService.GetContent(idf);
                                                    if (folder != null)
                                                    {
                                                        metadataLabels.Add(propertyName, folder.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "DocumentField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid iddoc);
                                                    var document = contentService.GetContent(iddoc);
                                                    if (document != null)
                                                    {
                                                        metadataLabels.Add(propertyName, document.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "UserField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idu);
                                                    var user = UserService.GetUser(idu);
                                                    if (user != null)
                                                    {
                                                        metadataLabels.Add(propertyName, user.UserName);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }

                                                    break;
                                                default:
                                                    value = ((IPropertyValue)itemsMetadata[key]).Value;
                                                    value = ParseIfBoolean(value);
                                                    metadataLabels.Add(propertyName, value);
                                                    break;
                                            }
                                        }

                                    }
                                }

                                if (metadataLabels.Any())
                                {
                                    foreach (var metadataLabel in metadataLabels.OrderBy(x => x.Key))
                                    {
                                        WriteXmlElement(writer, metadataLabel.Key, metadataLabel.Value);
                                    }
                                }

                                writer.WriteEndElement();
                            }

                            break;

                        case "INode":
                            break;
                        case "Object":

                            value = GetValueCustomProperty(item, property);
                            WriteXmlElement(writer, propertyXmlName, value);

                            break;
                        default:

                            if (item is Task)
                            {
                                if (propertyXmlName == "SourceArea")
                                {
                                    var itemTask = item as Task;
                                    var content = ContentService.GetContent(itemTask.SourceId);
                                    if (content != null)
                                    {
                                        var itemContent = content as IWorkflableContent;
                                        WriteXmlElement(writer, "SourceEntityTypeName", itemContent.EntityType.Name.SingleString);
                                        WriteXmlElement(writer, "SourceEntityTypeCode", itemContent.EntityType.Code);
                                    }
                                    else
                                    {
                                        WriteXmlElement(writer, "SourceEntityTypeName", string.Empty);
                                        WriteXmlElement(writer, "SourceEntityTypeCode", string.Empty);
                                    }
                                }
                                else
                                {
                                    var objValue = property.GetValue(item, null);
                                    if (propertyXmlName == "Class")
                                    {
                                        Class clase = objValue as Class;
                                        value = clase?.Id != Guid.Empty ? ParseValue(objValue, item, property) : string.Empty;
                                    }
                                    else
                                    {
                                        value = ParseValue(objValue, item, property);
                                    }

                                    WriteXmlElement(writer, propertyXmlName, value);

                                    if (includeFoliation && objValue is EntityTypeBase)
                                    {
                                        var valueName = ((EntityTypeBase)objValue).Name.SingleString;
                                        WriteXmlElement(writer, "EntityTypeName", valueName);
                                    }
                                }

                            }
                            else
                            {
                                var objValue = property.GetValue(item, null);
                                if (propertyXmlName == "Class")
                                {
                                    Class clase = objValue as Class;
                                    value = clase?.Id != Guid.Empty ? ParseValue(objValue, item, property) : string.Empty;
                                }
                                else if (propertyXmlName == "TrdVersionId")
                                {   
                                   value =  ConvertTrdVersion(objValue.ToString());
                                }
                                else if (propertyXmlName == "TrdEntityType")
                                {
                                    value = ConvertIdTrdEntityType(Guid.Parse(objValue.ToString()));
                                }
                                else
                                {
                                    value = ParseValue(objValue, item, property);
                                }

                                WriteXmlElement(writer, propertyXmlName, value);

                                if (includeFoliation && objValue is EntityTypeBase)
                                {
                                    var valueName = ((EntityTypeBase)objValue).Name.SingleString;
                                    WriteXmlElement(writer, "EntityTypeName", valueName);
                                }
                            }

                            break;
                    }
                    if (property.Name == "Folder" && localName == "document")
                    {
                        var sc = item as StaticContent;
                        WriteXmlElement(writer, "NameFolder", sc.Parent.Name);
                    }
                }
            }


            var prop = properties.FirstOrDefault(x => x.Name == "Name");
            if (prop != null)
            {
                var propValue = prop.GetValue(item, null);
                var referencProp = ParseValue(propValue, item, prop);
                var split = referencProp.Split(',');
                if (split.Length > 1 && localName == "document")
                {
                    WriteXmlElement(writer, "IsReference", "1");
                }
                else if (localName == "document")
                {
                    WriteXmlElement(writer, "IsReference", "0");
                }
            }
            

            if (includeFoliation)
            {
                WriteXmlElement(writer, "\n"+xmlFoliation+"\n");
            }

               
            writer.WriteEndElement(); // entity tag
        }
        internal void BuildLabelCasefolderXml(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, int position)
        {
            var localName = "";
            if (string.IsNullOrEmpty(entityName))
            {
                if (item is BaseContent bca)
                {
                    localName = bca.GetTypeUnproxied().Name.ToLower();
                }
                else
                {
                    localName = item.GetType().Name.ToLower();
                    if (localName.ToLower().EndsWith("field"))
                    {
                        localName = "field";
                    }
                }
            }
            else
            {
                localName = entityName;
            }

            writer.WriteStartElement(localName);

            foreach (var property in properties.OrderBy(x => x.Name))
            {
                if (property.Name == "Contents" && position == 1)
                {
                    continue;
                }

                if (excludedProperties != null && !excludedProperties.Contains(property.Name))
                {
                    var value = string.Empty;

                    var propertyXmlName = XmlLabelName(property);

                    switch (property.PropertyType.Name)
                    {
                        case "IList`1":

                            var objValues = (IList)property.GetValue(item, null);

                            var valueList = new List<string>();

                            var isListElements = false;

                            if (localName == "field")
                            {
                                var metadata = item as Field;
                                if (metadata != null && metadata.Type == FieldType.List && property.Name == "ListElements")
                                {
                                    isListElements = true;
                                }
                            }

                            if (isListElements)
                            {
                                //Los elementos del metadato tipo lista, se exportan con el formato que se usa en el importador nombre _código_ 
                                foreach (var element in objValues)
                                {
                                    var listElement = element as ListElement;
                                    if (listElement != null)
                                    {
                                        var propertyName = listElement.Value.SingleString;
                                        var propertyCode = listElement.Code;
                                        valueList.Add(string.Format("{0} _{1}_", propertyName, propertyCode));
                                    }
                                }
                            }
                            else
                            {
                                foreach (var element in objValues)
                                {
                                    valueList.Add(ParseValue(element, item, property));
                                }
                            }

                            foreach (var element in valueList.OrderBy(x => x))
                            {
                                value += string.Format("{0}{1}", element, string.IsNullOrEmpty(element) ? null : ",");
                            }

                            if (value.LastIndexOf(',') != -1 && value.LastIndexOf(',') == value.Length - 1)
                            {
                                value = value.Substring(0, value.Length - 1);
                            }

                            WriteXmlElement(writer, propertyXmlName, value);

                            break;

                        case "IDictionary`2":

                            var itemsMetadata = (IDictionary)property.GetValue(item, null);

                            if (itemsMetadata.Count > 0)
                            {
                                writer.WriteStartElement("Metadata");

                                var metadataLabels = new Dictionary<string, string>();

                                var contentService = ServiceLocator.Current.GetInstance<IContentService>();

                                foreach (var key in itemsMetadata.Keys)
                                {
                                    value = string.Empty;

                                    var field = itemsMetadata[key] as FieldValue;
                                    if (!filterFeaturedFields || (filterFeaturedFields && ((Field)key).Featured))
                                    {
                                        string propertyName = string.Format("_{0}", ((Field)key).Code);
                                        if (metadataLabels.ContainsKey(propertyName)) continue;
                                        if (field != null && (field.Field.GetType() == typeof(ImageField) || field.Field.GetType() == typeof(VideoField) || field.Field.GetType() == typeof(FileField)))
                                        {
                                            var guid = ((IPropertyValue)itemsMetadata[key]).Value;

                                            if (guid.IsGuid())
                                            {
                                                var fileGuid = new Guid(guid);

                                                var file = contentService.GetFile(fileGuid);
                                                value = file != null ? file.Name : guid;
                                            }
                                        }
                                        else
                                        {
                                            var typeMetadata = key.GetType();
                                            switch (typeMetadata.Name)
                                            {
                                                case "StringField":
                                                    value = ((IPropertyValue)itemsMetadata[key]).Value;
                                                    value = ParseIfBoolean(value);
                                                    metadataLabels.Add(propertyName, value);
                                                    break;
                                                case "RoleLinkField":
                                                    var resul = RolelinkValue(((IPropertyValue)itemsMetadata[key]).Value);
                                                    if (resul.EndsWith(",")) { resul = resul.TrimEnd(','); }
                                                    metadataLabels.Add(propertyName, resul);
                                                    break;
                                                case "OrganizationField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid id);
                                                    var org = UserService.GetOrganization(id);
                                                    if (org != null)
                                                    {
                                                        metadataLabels.Add(propertyName, org.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "CaseFolderField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idc);
                                                    var caseFolder = contentService.GetContent(idc);
                                                    if (caseFolder != null)
                                                    {
                                                        metadataLabels.Add(propertyName, caseFolder.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "FolderField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idf);
                                                    var folder = contentService.GetContent(idf);
                                                    if (folder != null)
                                                    {
                                                        metadataLabels.Add(propertyName, folder.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "DocumentField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid iddoc);
                                                    var document = contentService.GetContent(iddoc);
                                                    if (document != null)
                                                    {
                                                        metadataLabels.Add(propertyName, document.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "UserField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idu);
                                                    var user = UserService.GetUser(idu);
                                                    if (user != null)
                                                    {
                                                        metadataLabels.Add(propertyName, user.UserName);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }

                                                    break;
                                                default:
                                                    value = ((IPropertyValue)itemsMetadata[key]).Value;
                                                    value = ParseIfBoolean(value);
                                                    metadataLabels.Add(propertyName, value);
                                                    break;
                                            }
                                        }

                                    }
                                }

                                if (metadataLabels.Any())
                                {
                                    foreach (var metadataLabel in metadataLabels.OrderBy(x => x.Key))
                                    {
                                        WriteXmlElement(writer, metadataLabel.Key, metadataLabel.Value);
                                    }
                                }

                                writer.WriteEndElement();
                            }

                            break;

                        case "INode":
                            break;
                        case "Object":

                            value = GetValueCustomProperty(item, property);
                            WriteXmlElement(writer, propertyXmlName, value);

                            break;
                        default:

                            var objValue = property.GetValue(item, null);

                            if (propertyXmlName == "TrdVersionId")
                            {
                                value = ConvertTrdVersion(objValue.ToString());
                            }
                            else if (propertyXmlName == "TrdEntityType")
                            {
                                value = ConvertIdTrdEntityType(Guid.Parse(objValue.ToString()));
                            }
                            else
                            {
                                value = ParseValue(objValue, item, property);
                            }
                            WriteXmlElement(writer, propertyXmlName, value);

                            break;
                    }
                }
            }

            if (position == 1)
            {
                writer.WriteStartElement("Contents");
            }
            else
            {
                writer.WriteEndElement(); // entity tag
            }
        }

        //ExportXml
        internal void BuildLabelCasefolderExportXml(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, int position, DateTime? fromDate, DateTime? toDate)
        {
            var localName = "";
            if (string.IsNullOrEmpty(entityName))
            {
                if (item is BaseContent bca)
                {
                    localName = bca.GetTypeUnproxied().Name.ToLower();
                }
                else
                {
                    localName = item.GetType().Name.ToLower();
                    if (localName.ToLower().EndsWith("field"))
                    {
                        localName = "field";
                    }
                }
            }
            else
            {
                localName = entityName;
            }

            writer.WriteStartElement(localName);

            foreach (var property in properties.OrderBy(x => x.Name))
            {
                if (property.Name == "Contents" && position == 1)
                {
                    continue;
                }

                if (excludedProperties != null && !excludedProperties.Contains(property.Name))
                {
                    var value = string.Empty;

                    var propertyXmlName = XmlLabelName(property);

                    switch (property.PropertyType.Name)
                    {
                        case "IList`1":

                            var objValues = (IList)property.GetValue(item, null);

                            var valueList = new List<string>();

                            var isListElements = false;

                            if (localName == "field")
                            {
                                var metadata = item as Field;
                                if (metadata != null && metadata.Type == FieldType.List && property.Name == "ListElements")
                                {
                                    isListElements = true;
                                }
                            }

                            if (isListElements)
                            {
                                //Los elementos del metadato tipo lista, se exportan con el formato que se usa en el importador nombre _código_ 
                                foreach (var element in objValues)
                                {
                                    var listElement = element as ListElement;
                                    if (listElement != null)
                                    {
                                        var propertyName = listElement.Value.SingleString;
                                        var propertyCode = listElement.Code;
                                        valueList.Add(string.Format("{0} _{1}_", propertyName, propertyCode));
                                    }
                                }
                            }
                            else
                            {
                                foreach (var element in objValues)
                                {
                                    valueList.Add(ParseValue(element, item, property));
                                }
                            }

                            foreach (var element in valueList.OrderBy(x => x))
                            {
                                value += string.Format("{0}{1}", element, string.IsNullOrEmpty(element) ? null : ",");
                            }

                            if (value.LastIndexOf(',') != -1 && value.LastIndexOf(',') == value.Length - 1)
                            {
                                value = value.Substring(0, value.Length - 1);
                            }

                            WriteXmlElement(writer, propertyXmlName, value);

                            break;

                        case "IDictionary`2":

                            var itemsMetadata = (IDictionary)property.GetValue(item, null);

                            if (itemsMetadata.Count > 0)
                            {
                                writer.WriteStartElement("Metadata");

                                var metadataLabels = new Dictionary<string, string>();

                                var contentService = ServiceLocator.Current.GetInstance<IContentService>();

                                foreach (var key in itemsMetadata.Keys)
                                {
                                    value = string.Empty;

                                    var field = itemsMetadata[key] as FieldValue;
                                    if (!filterFeaturedFields || (filterFeaturedFields && ((Field)key).Featured))
                                    {
                                        string propertyName = string.Format("_{0}", ((Field)key).Code);
                                        if (metadataLabels.ContainsKey(propertyName)) continue;
                                        if (field != null && (field.Field.GetType() == typeof(ImageField) || field.Field.GetType() == typeof(VideoField) || field.Field.GetType() == typeof(FileField)))
                                        {
                                            var guid = ((IPropertyValue)itemsMetadata[key]).Value;

                                            if (guid.IsGuid())
                                            {
                                                var fileGuid = new Guid(guid);

                                                var file = contentService.GetFile(fileGuid);
                                                value = file != null ? file.Name : guid;
                                            }
                                        }
                                        else
                                        {
                                            var typeMetadata = key.GetType();
                                            switch (typeMetadata.Name)
                                            {
                                                case "StringField":
                                                    value = ((IPropertyValue)itemsMetadata[key]).Value;
                                                    value = ParseIfBoolean(value);
                                                    metadataLabels.Add(propertyName, value);
                                                    break;
                                                case "RoleLinkField":
                                                    var resul = RolelinkValue(((IPropertyValue)itemsMetadata[key]).Value);
                                                    if (resul.EndsWith(",")) { resul = resul.TrimEnd(','); }
                                                    metadataLabels.Add(propertyName, resul);
                                                    break;
                                                case "OrganizationField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid id);
                                                    var org = UserService.GetOrganization(id);
                                                    if (org != null)
                                                    {
                                                        metadataLabels.Add(propertyName, org.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "CaseFolderField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idc);
                                                    var caseFolder = contentService.GetContent(idc);
                                                    if (caseFolder != null)
                                                    {
                                                        metadataLabels.Add(propertyName, caseFolder.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "FolderField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idf);
                                                    var folder = contentService.GetContent(idf);
                                                    if (folder != null)
                                                    {
                                                        metadataLabels.Add(propertyName, folder.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "DocumentField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid iddoc);
                                                    var document = contentService.GetContent(iddoc);
                                                    if (document != null)
                                                    {
                                                        metadataLabels.Add(propertyName, document.Code);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }
                                                    break;
                                                case "UserField":
                                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idu);
                                                    var user = UserService.GetUser(idu);
                                                    if (user != null)
                                                    {
                                                        metadataLabels.Add(propertyName, user.UserName);
                                                    }
                                                    else
                                                    {
                                                        metadataLabels.Add(propertyName, value);
                                                    }

                                                    break;
                                                default:
                                                    value = ((IPropertyValue)itemsMetadata[key]).Value;
                                                    value = ParseIfBoolean(value);
                                                    metadataLabels.Add(propertyName, value);
                                                    break;
                                            }
                                        }

                                    }
                                }

                                if (metadataLabels.Any())
                                {
                                    foreach (var metadataLabel in metadataLabels.OrderBy(x => x.Key))
                                    {
                                        WriteXmlElement(writer, metadataLabel.Key, metadataLabel.Value);
                                    }
                                }

                                writer.WriteEndElement();
                            }

                            break;

                        case "INode":
                            break;
                        case "Object":

                            value = GetValueCustomProperty(item, property);
                            WriteXmlElement(writer, propertyXmlName, value);

                            break;
                        default:

                            var objValue = property.GetValue(item, null);

                            value = ParseValue(objValue, item, property);

                            WriteXmlElement(writer, propertyXmlName, value);

                            break;
                    }
                }
            }
            
            if (position == 1)
            {
                writer.WriteStartElement("Date", "MinDate="+fromDate.ToString() +" - " + "MaxDate="+toDate.ToString());
                writer.WriteStartElement("Contents");
            }
            else
            {
                writer.WriteEndElement(); // entity tag
                
            }
        }

        private int totalPageMain = 0;
        internal void BuildLabelFoliationXml(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, int position, Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn)
        {
            var dateClassification = GetDateClassification(properties, item, casefolderId, func);
            var annexesInServer = GetAnnexesInServer(properties, item, casefolderId, funcAnn);

            var totalPage = 1;
            string numFolios = "1";
            string source = "0";

            string entityTypeName = string.Empty;
            string entityTypeCode = string.Empty;
            var objEntityType = GetPropertyValue(properties, item, "EntityType");
            if(objEntityType != null && objEntityType is EntityTypeBase)
            {
                entityTypeName = ((EntityTypeBase)objEntityType).Name.SingleString;
                entityTypeCode = ((EntityTypeBase)objEntityType).Code;
            }

            var mark = "0";
            var extension = "N/A";
            var fileSize = "N/A";

            object obj = null;
            string value = string.Empty;
            obj = GetPropertyValue(properties, item, "MainFile");
            if (obj != null)
            {
                var file = ((File)obj);
                var propertyfieldValues = properties.FirstOrDefault(x => x.Name == "FieldValues");
                var objFiledValues = (IList)propertyfieldValues.GetValue(item, null);
                

                mark = file.Hash;
                extension = System.IO.Path.GetExtension(file.Path).TrimStart('.').ToUpper();
                fileSize = file.Size.ParseFileSize();
                source = GetFormat(objFiledValues);
                totalPage = file.NumberOfPages ?? 1;
                numFolios = GetFormat(objFiledValues, true);
                if (int.Parse(!string.IsNullOrEmpty(numFolios) ? numFolios : "0") <= 0 || numFolios == null)
                {
                    numFolios = totalPage.ToString();
                }
            }
            else
            {
                var propertyfieldValues = properties.FirstOrDefault(x => x.Name == "FieldValues");
                var objFiledValues = (IList)propertyfieldValues.GetValue(item, null);
                source = GetFormat(objFiledValues);
            }

            var documentId = GetPropertyValueString(properties, item, "Id");
            var recordDateCreated = GetPropertyValueString(properties, item, "RecordDateCreated");
            var versionLabel = GetPropertyValueString(properties, item, "VersionLabel");

            writer.WriteStartElement("content");

            WriteXmlElement(writer, "ContentId", documentId);
            WriteXmlElement(writer, "Code", GetPropertyValueString(properties, item, "Code"));
            WriteXmlElement(writer, "Name", GetPropertyValueString(properties, item, "Name")); //C
            WriteXmlElement(writer, "EntityType", entityTypeCode);
            WriteXmlElement(writer, "EntityTypeName", entityTypeName);
            WriteXmlElement(writer, "RecordDateCreated", recordDateCreated);
            WriteXmlElement(writer, "DateClassification", dateClassification);
            WriteXmlElement(writer, "Mark", mark); //MF
            WriteXmlElement(writer, "Function", "SHA1");
            WriteXmlElement(writer, "Order", position.ToString());

            WriteXmlElement(writer, "StartPage", (totalPageMain + 1).ToString());
            totalPageMain += totalPage <= 0 ? 1 : totalPage;
            WriteXmlElement(writer, "EndPage", totalPageMain.ToString());
            WriteXmlElement(writer, "Format", extension);
            WriteXmlElement(writer, "FileSize", fileSize);
            WriteXmlElement(writer, "Source", source);


            WriteXmlElement(writer, "CasefolderId", casefolderId.ToString());
            WriteXmlElement(writer, "CasefolderCode", casefolderCode);
            WriteXmlElement(writer, "DateCreated", GetPropertyValueString(properties, item, "DateCreated"));
            WriteXmlElement(writer, "OfficialDate", GetPropertyValueString(properties, item, "OfficialDate"));
            var page = totalPage <= 0 ? "1" : totalPage.ToString();
            WriteXmlElement(writer, "PagesAuto", page);
            WriteXmlElement(writer, "NumFolios", int.Parse(numFolios) <= 0 ? "1" : page.ToString());
            WriteXmlElement(writer, "VersionLabel", versionLabel);

            writer.WriteEndElement(); // entity tag

            int positionFile = 1;

            obj = GetPropertyValue(properties, item, "FileAnnexes");
            if (obj != null)
            {
                var fileAnnexes = (IList)obj;

                foreach (File annexe in fileAnnexes)
                {
                    numFolios = "";
                    var totalPageA = annexe.NumberOfPages ?? 1;
                    extension = System.IO.Path.GetExtension(annexe.Path);

                    writer.WriteStartElement("content");

                    WriteXmlElement(writer, "ContentId", annexe.Id.ToString());
                    WriteXmlElement(writer, "Code", annexe.Code.ToString());//C
                    WriteXmlElement(writer, "Name", annexe.Name); //C
                    WriteXmlElement(writer, "EntityType", entityTypeCode);
                    WriteXmlElement(writer, "EntityTypeName", entityTypeName);
                    WriteXmlElement(writer, "RecordDateCreated", recordDateCreated);
                    WriteXmlElement(writer, "DateClassification", dateClassification);
                    WriteXmlElement(writer, "Mark", annexe.Hash); //MF
                    WriteXmlElement(writer, "Function", "SHA1");
                    WriteXmlElement(writer, "Order", string.Format("{0}.{1}", position, positionFile));

                    WriteXmlElement(writer, "StartPage", (totalPageMain + 1).ToString());
                    totalPageMain += totalPageA <= 0 ? 1 : totalPageA;
                    WriteXmlElement(writer, "EndPage", totalPageMain.ToString());
                    WriteXmlElement(writer, "Format", extension.TrimStart('.').ToUpper());
                    WriteXmlElement(writer, "FileSize", annexe.Size.ParseFileSize());
                    WriteXmlElement(writer, "Source", source);


                    WriteXmlElement(writer, "CasefolderId", casefolderId.ToString());
                    WriteXmlElement(writer, "CasefolderCode", casefolderCode);
                    WriteXmlElement(writer, "DateCreated", annexe.DateCreated.ToLocalTime().ToString());
                    WriteXmlElement(writer, "OfficialDate", annexe.DateCreated.ToString());
                    var pageAnnex = totalPageA <= 0 ? "1" : totalPageA.ToString();
                    WriteXmlElement(writer, "PagesAuto", pageAnnex);
                    if (int.Parse(!string.IsNullOrEmpty(numFolios) ? numFolios : "0") <= 0 || numFolios == null)
                    {
                        numFolios = pageAnnex.ToString();
                    }
                    WriteXmlElement(writer, "NumFolios", numFolios);
                    WriteXmlElement(writer, "VersionLabel", versionLabel);

                    positionFile++;
                    writer.WriteEndElement(); // entity tag
                }
            }

            foreach (var annexe in annexesInServer)
            {
                numFolios = "";
                int numDocs = string.IsNullOrEmpty(annexe.NDocs) ? 1 : int.Parse(annexe.NDocs);
                int totalPageA = numDocs;
                writer.WriteStartElement("content");

                WriteXmlElement(writer, "ContentId", documentId != string.Empty ? documentId.ToString() : annexe.Format);
                WriteXmlElement(writer, "Code", annexe.Code);
                WriteXmlElement(writer, "Name", annexe.Name);
                WriteXmlElement(writer, "EntityType", entityTypeCode);
                WriteXmlElement(writer, "EntityTypeName", entityTypeName);
                WriteXmlElement(writer, "RecordDateCreated", annexe.DateRecord);
                WriteXmlElement(writer, "DateClassification", dateClassification);
                WriteXmlElement(writer, "Mark", annexe.Mark);
                WriteXmlElement(writer, "Function", "SHA1");
                WriteXmlElement(writer, "Order", string.Format("{0}.{1}", position, positionFile));
                WriteXmlElement(writer, "StartPage", (totalPageMain + 1).ToString());
                totalPageMain += totalPage <= 0 ? 1 : totalPage;
                WriteXmlElement(writer, "EndPage", totalPageMain.ToString());
                WriteXmlElement(writer, "Format", annexe.Format);
                WriteXmlElement(writer, "FileSize", annexe.Size);

                WriteXmlElement(writer, "Source", source);

                WriteXmlElement(writer, "CasefolderId", casefolderId.ToString());
                WriteXmlElement(writer, "CasefolderCode", casefolderCode);

                WriteXmlElement(writer, "DateCreated", !string.IsNullOrEmpty(annexe.DateCreation) ? DateTime.Parse(annexe.DateCreation).ToLocalTime().ToString() : "");
                WriteXmlElement(writer, "OfficialDate", annexe.DateCreation);
                var pageAnnexServer = totalPageA <= 0 ? "1" : totalPageA.ToString();
                WriteXmlElement(writer, "PagesAuto", pageAnnexServer);
                if (int.Parse(!string.IsNullOrEmpty(numFolios) ? numFolios : "0") <= 0 || numFolios == null)
                {
                    numFolios = pageAnnexServer.ToString();
                }
                WriteXmlElement(writer, "NumFolios", numFolios);
                
                WriteXmlElement(writer, "VersionLabel", versionLabel);

                positionFile++;
                writer.WriteEndElement(); // entity tag
                
            }
        }

        internal void BuildLabelFoliationXmlNew(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, int position, Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn)
        {
            var dateClassification = GetDateClassification(properties, item, casefolderId, func);
            var annexesInServer = GetAnnexesInServer(properties, item, casefolderId, funcAnn);

            var totalPage = 1;
            string numFolios = "1";
            string source = "0";

            string entityTypeName = string.Empty;
            string entityTypeCode = string.Empty;
            var objEntityType = GetPropertyValue(properties, item, "EntityType");
            if (objEntityType != null && objEntityType is EntityTypeBase)
            {
                entityTypeName = ((EntityTypeBase)objEntityType).Name.SingleString;
                entityTypeCode = ((EntityTypeBase)objEntityType).Code;
            }

            var mark = "0";
            var extension = "N/A";
            var fileSize = "N/A";

            object obj = null;
            string value = string.Empty;
            obj = GetPropertyValue(properties, item, "MainFile");
            if (obj != null)
            {
                var file = ((File)obj);
                var propertyfieldValues = properties.FirstOrDefault(x => x.Name == "FieldValues");
                var objFiledValues = (IList)propertyfieldValues.GetValue(item, null);


                mark = file.Hash;
                extension = System.IO.Path.GetExtension(file.Path).TrimStart('.').ToUpper();
                fileSize = file.Size.ParseFileSize();
                source = GetFormat(objFiledValues);
                totalPage = file.NumberOfPages ?? 1;
                numFolios = GetFormat(objFiledValues, true);
                if (int.Parse(!string.IsNullOrEmpty(numFolios) ? numFolios : "0") <= 0 || numFolios == null)
                {
                    numFolios = totalPage.ToString();
                }
            }
            else
            {
                var propertyfieldValues = properties.FirstOrDefault(x => x.Name == "FieldValues");
                var objFiledValues = (IList)propertyfieldValues.GetValue(item, null);
                source = GetFormat(objFiledValues);
            }

            var documentId = GetPropertyValueString(properties, item, "Id");
            var recordDateCreated = GetPropertyValueString(properties, item, "RecordDateCreated");
            var versionLabel = GetPropertyValueString(properties, item, "VersionLabel");
            var mainfile = GetPropertyValueString(properties, item, "Children");
            var parent = GetPropertyValue(properties, item, "Parent");
            var parentId = GetPropertyValueString(properties, parent, "Id");
            var ParentCode = GetPropertyValueString(properties, parent, "Code");
            writer.WriteStartElement("Contenido");

            WriteXmlElement(writer, "Fichero", mainfile ?? string.Empty);
            WriteXmlElement(writer, "Titulo", GetPropertyValueString(properties, item, "Name"));
            WriteXmlElement(writer, "Id", documentId);
            WriteXmlElement(writer, "CodigoAbox", GetPropertyValueString(properties, item, "Code"));
            //C
            WriteXmlElement(writer, "TipoDocumental", entityTypeName);
            WriteXmlElement(writer, "CodigoTipoDocumental", entityTypeCode);
            WriteXmlElement(writer, "Creacion", GetPropertyValueString(properties, item, "DateCreated"));
            WriteXmlElement(writer, "FechaOficial", GetPropertyValueString(properties, item, "OfficialDate"));

            WriteXmlElement(writer, "Clasificacion", dateClassification);
            WriteXmlElement(writer, "FechaRecord", recordDateCreated);

            WriteXmlElement(writer, "Hash", mark); //MF
            WriteXmlElement(writer, "Funcion", "SHA1");
            WriteXmlElement(writer, "Orden", position.ToString());

            WriteXmlElement(writer, "PagInicio", (totalPageMain + 1).ToString());
            totalPageMain += totalPage <= 0 ? 1 : totalPage;
            WriteXmlElement(writer, "PagFin", totalPageMain.ToString());
            var page = totalPage <= 0 ? "1" : totalPage.ToString();
            WriteXmlElement(writer, "PaginasContadas", page);
            WriteXmlElement(writer, "NumeroFolios", int.Parse(numFolios) <= 0 ? "1" : page.ToString());
            WriteXmlElement(writer, "Formato", extension);
            WriteXmlElement(writer, "Tamaño", fileSize);
            WriteXmlElement(writer, "Origen", source);
            WriteXmlElement(writer, "Version", versionLabel);

            WriteXmlElement(writer, "Referencia", casefolderCode == ParentCode ? "No" : "Si");

            WriteXmlElement(writer, "Padre", casefolderCode == ParentCode ? casefolderId.ToString() : parentId);
            WriteXmlElement(writer, "CódigoEntidadPadre", casefolderCode == ParentCode ? casefolderCode : ParentCode);
            WriteXmlElement(writer, "TrdVersion", GetPropertyValueString(properties, item, "TrdVersionId"));
            writer.WriteEndElement(); // entity tag

            int positionFile = 1;

            obj = GetPropertyValue(properties, item, "FileAnnexes");
            if (obj != null)
            {
                var fileAnnexes = (IList)obj;

                foreach (File annexe in fileAnnexes)
                {
                    numFolios = "";
                    var totalPageA = annexe.NumberOfPages ?? 1;
                    extension = System.IO.Path.GetExtension(annexe.Path);

                    writer.WriteStartElement("Contenido");
                    WriteXmlElement(writer, "Fichero", annexe.Children.ToString());
                    WriteXmlElement(writer, "Titulo", annexe.Name); //C
                    WriteXmlElement(writer, "Id", annexe.Id.ToString());
                    WriteXmlElement(writer, "CodigoAbox", annexe.Code.ToString());//C
                    WriteXmlElement(writer, "TipoDocumental", entityTypeName);
                    WriteXmlElement(writer, "CodigoTipoDocumental", entityTypeCode);

                    WriteXmlElement(writer, "Creacion", annexe.DateCreated.ToLocalTime().ToString());
                    WriteXmlElement(writer, "Fechaoficial", annexe.DateCreated.ToString());

                    WriteXmlElement(writer, "Clasificacion", dateClassification);
                    WriteXmlElement(writer, "FechaRecord", recordDateCreated);

                    WriteXmlElement(writer, "Hash", annexe.Hash); //MF
                    WriteXmlElement(writer, "Funcion", "SHA1");
                    WriteXmlElement(writer, "Orden", string.Format("{0}.{1}", position, positionFile));

                    WriteXmlElement(writer, "PagInicio", (totalPageMain + 1).ToString());
                    totalPageMain += totalPageA <= 0 ? 1 : totalPageA;
                    WriteXmlElement(writer, "PagFin", totalPageMain.ToString());
                    var pageAnnex = totalPageA <= 0 ? "1" : totalPageA.ToString();

                    if (int.Parse(!string.IsNullOrEmpty(numFolios) ? numFolios : "0") <= 0 || numFolios == null)
                    {
                        numFolios = pageAnnex.ToString();
                    }
                    WriteXmlElement(writer, "PaginasContadas", pageAnnex);
                    WriteXmlElement(writer, "NumeroFolios", numFolios);
                    WriteXmlElement(writer, "Formato", extension.TrimStart('.').ToUpper());
                    WriteXmlElement(writer, "Tamaño", annexe.Size.ParseFileSize());
                    WriteXmlElement(writer, "Origen", source);
                    WriteXmlElement(writer, "Version", versionLabel);
                    WriteXmlElement(writer, "AnexoSecundario", "Si");
                    WriteXmlElement(writer, "Padre", documentId);
                    WriteXmlElement(writer, "Códigoentidadpadre", GetPropertyValueString(properties, item, "Code"));
                    WriteXmlElement(writer, "TrdVersion", GetPropertyValueString(properties, item, "TrdVersionId"));

                    positionFile++;
                    writer.WriteEndElement(); // entity tag
                }
            }


        }



        internal void BuildLabelFoliationXmlControlSheet(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, int position, Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn, bool iscustom = false)
        {
            if (iscustom)
            {
                var dateClassification = GetDateClassification(properties, item, casefolderId, func);
                var annexesInServer = GetAnnexesInServer(properties, item, casefolderId, funcAnn);

                var totalPage = 1;
                int pagesAnnex = 0;

                object obj = null;
                string value = string.Empty;
                obj = GetPropertyValue(properties, item, "MainFile");
                if (obj != null)
                {
                    var file = ((File)obj);

                    totalPage = file.NumberOfPages ?? 1;
                }

                writer.WriteStartElement("content");

                WriteXmlElement(writer, "StartPage", (totalPageMain + 1).ToString());

                obj = GetPropertyValue(properties, item, "FileAnnexes");
                if (obj != null)
                {
                    var fileAnnexes = (IList)obj;

                    foreach (File annexe in fileAnnexes)
                    {
                        int totalPageA = annexe.NumberOfPages ?? 1;
                        pagesAnnex += totalPageA;
                        totalPageMain += totalPageA;
                    }
                }
                totalPageMain = totalPage + totalPageMain;
                WriteXmlElement(writer, "EndPage", totalPageMain.ToString());

                WriteXmlElement(writer, "DateCreated", GetPropertyValueString(properties, item, "DateCreated"));
                writer.WriteEndElement(); // entity tag
            }
            else
            {
                var dateClassification = GetDateClassification(properties, item, casefolderId, func);
                var annexesInServer = GetAnnexesInServer(properties, item, casefolderId, funcAnn);

                var totalPage = 1;
                string numFolios = "1";
                string source = "0";
                int pagesAnnex = 0;

                string entityTypeName = string.Empty;
                string entityTypeCode = string.Empty;
                var objEntityType = GetPropertyValue(properties, item, "EntityType");
                if (objEntityType != null && objEntityType is EntityTypeBase)
                {
                    entityTypeName = ((EntityTypeBase)objEntityType).Name.SingleString;
                    entityTypeCode = ((EntityTypeBase)objEntityType).Code;
                }

                var mark = "0";
                var extension = "N/A";
                var fileSize = "N/A";

                object obj = null;
                string value = string.Empty;
                obj = GetPropertyValue(properties, item, "MainFile");
                if (obj != null)
                {
                    var file = ((File)obj);
                    var propertyfieldValues = properties.FirstOrDefault(x => x.Name == "FieldValues");
                    var objFiledValues = (IList)propertyfieldValues.GetValue(item, null);


                    mark = file.Hash;
                    extension = System.IO.Path.GetExtension(file.Path).TrimStart('.').ToUpper();
                    fileSize = file.Size.ParseFileSize();
                    source = GetFormat(objFiledValues);
                    totalPage = file.NumberOfPages ?? 1;
                    numFolios = GetFormat(objFiledValues, true);
                    if (int.Parse(!string.IsNullOrEmpty(numFolios) ? numFolios : "0") <= 0 || numFolios == null)
                    {
                        numFolios = totalPage.ToString();
                    }
                }
                else
                {
                    var propertyfieldValues = properties.FirstOrDefault(x => x.Name == "FieldValues");
                    var objFiledValues = (IList)propertyfieldValues.GetValue(item, null);
                    source = GetFormat(objFiledValues);
                }

                var documentId = GetPropertyValueString(properties, item, "Id");
                var recordDateCreated = GetPropertyValueString(properties, item, "RecordDateCreated");
                var versionLabel = GetPropertyValueString(properties, item, "VersionLabel");

                writer.WriteStartElement("content");

                WriteXmlElement(writer, "ContentId", documentId);
                WriteXmlElement(writer, "Code", GetPropertyValueString(properties, item, "Code"));
                WriteXmlElement(writer, "Name", GetPropertyValueString(properties, item, "Name")); //C
                WriteXmlElement(writer, "EntityType", entityTypeCode);
                WriteXmlElement(writer, "EntityTypeName", entityTypeName);
                WriteXmlElement(writer, "RecordDateCreated", recordDateCreated);
                WriteXmlElement(writer, "DateClassification", dateClassification);
                WriteXmlElement(writer, "Mark", mark); //MF
                WriteXmlElement(writer, "Function", "SHA1");
                WriteXmlElement(writer, "Order", position.ToString());

                WriteXmlElement(writer, "StartPage", (totalPageMain + 1).ToString());

                obj = GetPropertyValue(properties, item, "FileAnnexes");
                if (obj != null)
                {
                    var fileAnnexes = (IList)obj;

                    foreach (File annexe in fileAnnexes)
                    {
                        numFolios = "";
                        int totalPageA = annexe.NumberOfPages ?? 1;
                        pagesAnnex += totalPageA;
                        totalPageMain += totalPageA;
                    }
                }
                totalPageMain = totalPage + totalPageMain;
                WriteXmlElement(writer, "EndPage", totalPageMain.ToString());

                WriteXmlElement(writer, "DateCreated", GetPropertyValueString(properties, item, "DateCreated"));
                WriteXmlElement(writer, "OfficialDate", GetPropertyValueString(properties, item, "OfficialDate"));
                var page = totalPage <= 0 ? "1" : totalPage.ToString();
                var cantidadFolios = totalPage + pagesAnnex;
                WriteXmlElement(writer, "PagesAuto", cantidadFolios.ToString());

                writer.WriteEndElement(); // entity tag
            }

        }

        internal void BuildLabelFoliationXmlControlSheetNew(object item, XmlWriter writer, PropertyInfo[] properties, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, int position, Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn, bool iscustom = false)
        {
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            if (iscustom)
            {
                var dateClassification = GetDateClassification(properties, item, casefolderId, func);
                var annexesInServer = GetAnnexesInServer(properties, item, casefolderId, funcAnn);

                var totalPage = 1;
                int pagesAnnex = 0;

                object obj = null;
                string value = string.Empty;
                obj = GetPropertyValue(properties, item, "MainFile");
                if (obj != null)
                {
                    var file = ((File)obj);

                    totalPage = file.NumberOfPages ?? 1;
                }

                writer.WriteStartElement("content");

                WriteXmlElement(writer, "StartPage", (totalPageMain + 1).ToString());

                obj = GetPropertyValue(properties, item, "FileAnnexes");
                if (obj != null)
                {
                    var fileAnnexes = (IList)obj;

                    foreach (File annexe in fileAnnexes)
                    {
                        int totalPageA = annexe.NumberOfPages ?? 1;
                        pagesAnnex += totalPageA;
                        totalPageMain += totalPageA;
                    }
                }
                totalPageMain = totalPage + totalPageMain;
                WriteXmlElement(writer, "EndPage", totalPageMain.ToString());

                WriteXmlElement(writer, "DateCreated", GetPropertyValueString(properties, item, "DateCreated"));
                writer.WriteEndElement(); // entity tag
            }
            else
            {
                var dateClassification = GetDateClassification(properties, item, casefolderId, func);
                var annexesInServer = GetAnnexesInServer(properties, item, casefolderId, funcAnn);

                var totalPage = 1;
                string numFolios = "1";
                string source = "0";
                int pagesAnnex = 0;

                string entityTypeName = string.Empty;
                string entityTypeCode = string.Empty;
                var objEntityType = GetPropertyValue(properties, item, "EntityType");
                if (objEntityType != null && objEntityType is EntityTypeBase)
                {
                    entityTypeName = ((EntityTypeBase)objEntityType).Name.SingleString;
                    entityTypeCode = ((EntityTypeBase)objEntityType).Code;
                }

                var mark = "0";
                var extension = "N/A";
                var fileSize = "N/A";

                object obj = null;
                string value = string.Empty;
                obj = GetPropertyValue(properties, item, "MainFile");
                if (obj != null)
                {
                    var file = ((File)obj);
                    var propertyfieldValues = properties.FirstOrDefault(x => x.Name == "FieldValues");
                    var objFiledValues = (IList)propertyfieldValues.GetValue(item, null);


                    mark = file.Hash;
                    extension = System.IO.Path.GetExtension(file.Path).TrimStart('.').ToUpper();
                    fileSize = file.Size.ParseFileSize();
                    source = GetFormat(objFiledValues);
                    totalPage = file.NumberOfPages ?? 1;
                    numFolios = GetFormat(objFiledValues, true);
                    if (int.Parse(!string.IsNullOrEmpty(numFolios) ? numFolios : "0") <= 0 || numFolios == null)
                    {
                        numFolios = totalPage.ToString();
                    }
                }
                else
                {
                    var propertyfieldValues = properties.FirstOrDefault(x => x.Name == "FieldValues");
                    var objFiledValues = (IList)propertyfieldValues.GetValue(item, null);
                    source = GetFormat(objFiledValues);
                }

                var documentId = GetPropertyValueString(properties, item, "Id");
                var recordDateCreated = GetPropertyValueString(properties, item, "RecordDateCreated");
                var versionLabel = GetPropertyValueString(properties, item, "VersionLabel");
                var mainfile = GetPropertyValueString(properties, item, "Children");
                var parent = GetPropertyValue(properties, item, "Parent");
                var parentId = GetPropertyValueString(properties, parent, "Id");
                var ParentCode = GetPropertyValueString(properties, parent, "Code");
                writer.WriteStartElement(helper.Resource("Core, Content").Replace(" ", ""));
                WriteXmlElement(writer, helper.Resource("Document, FileDoc").Replace(" ", ""), mainfile ?? string.Empty);
                WriteXmlElement(writer, helper.Resource("Document, TitleDoc").Replace(" ", ""), GetPropertyValueString(properties, item, "Name")); //C
                WriteXmlElement(writer, "Id", documentId);
                WriteXmlElement(writer, helper.Resource("Document, CodeAbox").Replace(" ", ""), GetPropertyValueString(properties, item, "Code"));
                WriteXmlElement(writer, helper.Resource("Document, DocumentType ").Replace(" ", ""), entityTypeName);
                WriteXmlElement(writer, helper.Resource("Document, DocumentTypeCode").Replace(" ", ""), entityTypeCode);

                WriteXmlElement(writer, helper.Resource("Document, Create").Replace(" ", ""), GetPropertyValueString(properties, item, "DateCreated"));
                WriteXmlElement(writer, helper.Resource("Core, OfficialDate").Replace(" ", ""), GetPropertyValueString(properties, item, "OfficialDate"));

                WriteXmlElement(writer, helper.Resource("Document, DateClassification").Replace(" ", ""), dateClassification);
                WriteXmlElement(writer, helper.Resource("Document, RecordDate").Replace(" ", ""), recordDateCreated);

                WriteXmlElement(writer, helper.Resource("Document, MainAnnexHashFoli").Replace(" ", ""), mark); //MF
                WriteXmlElement(writer, helper.Resource("Document, Function").Replace(" ", ""), "SHA1");
                WriteXmlElement(writer, helper.Resource("Core, Order").Replace(" ", ""), position.ToString());

                WriteXmlElement(writer, helper.Resource("Document, StartPage").Replace(" ", ""), (totalPageMain + 1).ToString());

                obj = GetPropertyValue(properties, item, "FileAnnexes");
                if (obj != null)
                {
                    var fileAnnexes = (IList)obj;

                    foreach (File annexe in fileAnnexes)
                    {
                        numFolios = "";
                        int totalPageA = annexe.NumberOfPages ?? 1;
                        pagesAnnex += totalPageA;
                        totalPageMain += totalPageA;
                    }
                }
                totalPageMain = totalPage + totalPageMain;
                WriteXmlElement(writer, helper.Resource("Document, EndPage").Replace(" ", ""), totalPageMain.ToString());
             
               
                var page = totalPage <= 0 ? "1" : totalPage.ToString();
                var cantidadFolios = totalPage + pagesAnnex;
                WriteXmlElement(writer, helper.Resource("Document, PagesAuto").Replace(" ", ""), cantidadFolios.ToString());
                WriteXmlElement(writer, helper.Resource("Document, NumFolios").Replace(" ", ""), int.TryParse(numFolios, out int nFoliosValue) && nFoliosValue <= 0 ? "1" : page.ToString());
                WriteXmlElement(writer, helper.Resource("Core, Format").Replace(" ", ""), extension);
                WriteXmlElement(writer, helper.Resource("Core, Size").Replace(" ", ""), fileSize);
                WriteXmlElement(writer, helper.Resource("Core, Source").Replace(" ", ""), source);
                WriteXmlElement(writer, helper.Resource("Document, VersionLabel").Replace(" ", ""), versionLabel);
                WriteXmlElement(writer, helper.Resource("Document, Reference").Replace(" ", ""), casefolderCode == ParentCode ? "No" : "Si");
                WriteXmlElement(writer, helper.Resource("Core, Parent").Replace(" ", ""), casefolderCode == ParentCode ? casefolderId.ToString() : parentId);
                WriteXmlElement(writer, helper.Resource("Core, ParentCode").Replace(" ", ""), casefolderCode == ParentCode ? casefolderCode : ParentCode);
                WriteXmlElement(writer, helper.Resource("Core, TrdVersion").Replace(" ", ""), GetPropertyValueString(properties, item, "TrdVersionId"));

                writer.WriteEndElement(); // entity tag
            }
            
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            System.IO.TextWriter writer = new System.IO.StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }
        private string GetDateClassification(PropertyInfo[] properties, object item, Guid casefolderId, GetDateClassification func)
        {
            var propertyId = properties.FirstOrDefault(x => x.Name == "Id");

            if (propertyId != null)
            {
                var objId = (Guid)propertyId.GetValue(item, null);

                var result = func(objId, casefolderId);

                return result != null ? result.ToString() : string.Empty;
            }

            return string.Empty;
        }

        private object GetPropertyValue(PropertyInfo[] properties, object item, string propertyName)
        {
            var property = properties.FirstOrDefault(x => x.Name == propertyName);

            if (property != null)
            {
                return property.GetValue(item, null);
            }

            return null;
        }

        private string GetPropertyValueString(PropertyInfo[] properties, object item, string propertyName)
        {
            var objValue = GetPropertyValue(properties, item, propertyName);
            if(objValue != null)
            {
                if (objValue is string) return objValue.ToString();
                if (objValue is Guid) return ((Guid)objValue).ToString();

                var property = properties.FirstOrDefault(x => x.Name == propertyName);
                return ParseValue(objValue, item, property);
                
            }
            return string.Empty;
        }

        private List<FoliationAnnexInServe> GetAnnexesInServer(PropertyInfo[] properties, object item, Guid casefolderId, GetFileAnnxeInServer func)
        {
            var propertyId = properties.FirstOrDefault(x => x.Name == "Id");

            if (propertyId != null)
            {
                var objId = (Guid)propertyId.GetValue(item, null);

                var result = func(objId);

                return result;
            }

            return new List<FoliationAnnexInServe>();
        }

        private string GetReference(PropertyInfo[] properties, object item, Guid casefolderId, GetIsReference func)
        {
            var propertyId = properties.FirstOrDefault(x => x.Name == "Id");

            if (propertyId != null)
            {
                var objId = (Guid)propertyId.GetValue(item, null);

                var result = func(objId, casefolderId);

                return result != null ? result : string.Empty;
            }

            return string.Empty;
        }

        private string GetFormat(IList fieldValues, bool seachNumFolio = false)
        {
            foreach(FieldValue fieldValue in fieldValues)
            {
                switch(fieldValue.Field.Code)
                {
                    case "Sop.Defecto.P":
                        if (GetValueOfField(fieldValue) == "true" && !seachNumFolio)
                        {
                            return "P";
                        }
                        break;
                    case "Sop.Defecto.El":
                        if (GetValueOfField(fieldValue) == "true" && !seachNumFolio)
                        {
                            return "EL";
                        }
                        break;
                    case "Sop.Defecto.O":
                        if (GetValueOfField(fieldValue) == "true" && !seachNumFolio)
                        {
                            return "O";
                        }
                        break;
                    case "Sop.Defecto.NumFolios":
                        if (seachNumFolio)
                            return GetValueOfField(fieldValue);
                        break;
                }
            }

            return !seachNumFolio ? "N/A" : string.Empty;
        }

        private string GetValueOfField(FieldValue fieldValue)
        {
            if (fieldValue != null)
            {
                return fieldValue.Value;
            }

            return string.Empty;
        }


        private string RolelinkValue(string valueId)
        {
            string[] roleLink = valueId?.Split(',');
            string resul = string.Empty;
            if (roleLink != null)
            {
                foreach (var role in roleLink)
                {
                    if(!string.IsNullOrEmpty(role)){
                    var startsWith = role.Substring(0, 2);
                    switch (startsWith)
                    {
                        case "r_":
                            valueId = role.Replace("r_", "");
                            Guid.TryParse(valueId, out Guid idr);
                            var r = UserService.GetRole(idr);
                            if (r != null)
                            {
                                resul += r.Code + ",";
                            }
                            else { goto default; }
                            break;
                        case "u_":
                            valueId = role.Replace("u_", "");
                            Guid.TryParse(valueId, out Guid idu);
                            var us = UserService.GetUser(idu);
                            if (us != null)
                            {
                                resul += us.UserName + ",";
                            }
                            else { goto default; }
                            break;
                        case "o_":
                            valueId = role.Replace("o_", "");
                            Guid.TryParse(valueId, out Guid ido);
                            var org = UserService.GetOrganization(ido);
                            if (org != null)
                            {
                                resul += org.Code + ",";
                            }
                            else { goto default; }
                            break;
                        default:

                            break;
                    }
                }
                }
            }          
            return resul;
        }
        public string BuildXmlItem(StaticContent item, IList<string> excludedProperties)
        {
            var sb = new StringBuilder();

            var settings = new XmlWriterSettings
            {
                Indent = true,
                ConformanceLevel = ConformanceLevel.Fragment
            };

            var writer = XmlWriter.Create(sb, settings);

            writer.WriteStartElement("xml");

            writer.WriteStartElement("entities");

            var properties = GetProperties(item);

            properties = AddCustomProperties(properties);

            BuildLabelXml(item, writer, properties, excludedProperties);
            
            writer.WriteEndElement(); // entities tag

            writer.WriteEndElement(); // xml tag

            writer.Flush();
            writer.Close();

            return sb.ToString();
        }


        public string BuildXml(IEnumerable items, IList<string> excludedProperties)
        {
            return BuildXml(items, excludedProperties, string.Empty);
        }

        public string BuildXml(IEnumerable items, IList<string> excludedProperties, string entityName)
        {
            return BuildXml(items, excludedProperties, entityName, false);
        }

        public string BuildXml(IEnumerable items, IList<string> excludedProperties, string entityName, bool filterFeaturedFields)
        {
            var sb = new StringBuilder();

            var settings = new XmlWriterSettings
            {
                Indent = true,
                ConformanceLevel = ConformanceLevel.Fragment
            };

            XmlWriter writer = XmlWriter.Create(sb, settings);

            writer.WriteStartElement("xml");

            writer.WriteStartElement("entities");

            var properties = GetProperties(items);

            properties = AddCustomProperties(properties);

            foreach (var item in items)
            {

                BuildLabelXml(item,writer,properties,excludedProperties, entityName, filterFeaturedFields, false, string.Empty);
            }

            writer.WriteEndElement(); // entities tag

            writer.WriteEndElement(); // xml tag

            writer.Flush();
            writer.Close();

            return sb.ToString();
        }

        public string BuildCasefolderXml(IEnumerable items, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, bool isIndexXml = false, bool includeFoliation = false, string xmlFoliation = "", bool isCheck = false)
        {
            var sb = new StringBuilder();

            var settings = new XmlWriterSettings
            {
                Indent = true,
                ConformanceLevel = ConformanceLevel.Fragment
            };

            XmlWriter writer = XmlWriter.Create(sb, settings);

            writer.WriteStartElement("xml");

            writer.WriteStartElement("entities");

            var itemsCount = 0;
            foreach (var item in items)
            {
                itemsCount++;
                var properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                properties = AddCustomProperties(properties);

                if (isIndexXml)
                {
                    BuildLabelXml(item, writer, properties, excludedProperties, "", filterFeaturedFields, includeFoliation, xmlFoliation, isCheck);
                }
                else
                {
                    BuildLabelCasefolderXml(item, writer, properties, excludedProperties, entityName, filterFeaturedFields, itemsCount);
                }
            }

            writer.WriteEndElement(); // entities tag

            writer.WriteEndElement(); // xml tag

            writer.Flush();
            writer.Close();

            return sb.ToString();
        }

        //ExportXml
        public string BuildCasefolderExportXml(IEnumerable items, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, DateTime? fromDate, DateTime? toDate)
        {
            var sb = new StringBuilder();

            var settings = new XmlWriterSettings
            {
                Indent = true,
                ConformanceLevel = ConformanceLevel.Fragment
            };

            XmlWriter writer = XmlWriter.Create(sb, settings);

            writer.WriteStartElement("xml");

            writer.WriteStartElement("entities");

            var itemsCount = 0;
            foreach (var item in items)
            {
                itemsCount++;
                var properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                properties = AddCustomProperties(properties);

                BuildLabelCasefolderExportXml(item, writer, properties, excludedProperties, entityName, filterFeaturedFields, itemsCount, fromDate, toDate);
       
            }

            writer.WriteEndElement(); // entities tag
            writer.WriteEndElement(); // xml tag

    

            writer.Flush();
            writer.Close();

            return sb.ToString();
        }

        public string BuildFoliationXml(IEnumerable items, IList<string> excludedProperties, string entityName, bool filterFeaturedFields, Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn, bool isIndexXml = false, bool iscustom=false, bool IsFoliationXml = false)
        {
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            var sb = new StringBuilder();

            var settings = new XmlWriterSettings
            {
                Indent = true,
                ConformanceLevel = ConformanceLevel.Fragment
            };

            XmlWriter writer = XmlWriter.Create(sb, settings);
            if (IsFoliationXml)
            {
                writer.WriteStartElement(helper.Resource("Document, Foliation").Replace(" ", ""));
            }
            else 
            {
                writer.WriteStartElement("foliation");
            }

            var itemsCount = 0;
            foreach (var item in items)
            {
                itemsCount++;
                var properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                properties = AddCustomProperties(properties);

                if (isIndexXml)
                {
                    BuildLabelXml(item, writer, properties, excludedProperties, "", filterFeaturedFields, false, string.Empty);
                }
                else
                {
                    if (IsFoliationXml)
                    {
                        if (GlobalSettings.Current.ShowGenerateStikertCaseFolders)
                        {
                            BuildLabelFoliationXmlControlSheetNew(item, writer, properties, excludedProperties, entityName, filterFeaturedFields, itemsCount, casefolderId, casefolderCode, func, funcIsRef, funcAnn, iscustom);
                        }
                        else
                        {
                            BuildLabelFoliationXmlNew(item, writer, properties, excludedProperties, entityName, filterFeaturedFields, itemsCount, casefolderId, casefolderCode, func, funcIsRef, funcAnn);
                        }   
                    }
                    else
                    {
                        if (GlobalSettings.Current.ShowGenerateStikertCaseFolders)
                        {
                            BuildLabelFoliationXmlControlSheet(item, writer, properties, excludedProperties, entityName, filterFeaturedFields, itemsCount, casefolderId, casefolderCode, func, funcIsRef, funcAnn, iscustom);
                        }
                        else 
                        {
                            BuildLabelFoliationXml(item, writer, properties, excludedProperties, entityName, filterFeaturedFields, itemsCount, casefolderId, casefolderCode, func, funcIsRef, funcAnn);
                        } 
                    }
                }
                   
            }

            writer.WriteEndElement(); // entities tag

            writer.Flush();
            writer.Close();

            return sb.ToString();
        }


        public static PropertyInfo[] AddCustomProperties(PropertyInfo[] propertyInfos)
        {
            var pMainFile = propertyInfos.FirstOrDefault(x => x.Name == "MainFile");
            if (pMainFile != null)
            {
                dynamic pathMainFile = new { Name = "PathMainFileProperty" };
                return propertyInfos.Union(new { PathMainFile = pathMainFile }.GetType().GetProperties()).ToArray();
            }
            return propertyInfos;
        }

        public static string GetValueCustomProperty(object item, PropertyInfo property)
        {
            switch (property.Name)
            {
                case "PathMainFile":
                    var mainFile = item.GetType().GetProperty("MainFile").GetValue(item, null);
                    if(mainFile != null)
                    {
                        var path = mainFile.GetType().GetProperty("Path")?.GetValue(mainFile, null);
                        var repositoryName = mainFile.GetType().GetProperty("RepositoryName")?.GetValue(mainFile, null);
                        
                        if (path != null && repositoryName != null)
                        {
                            var root = FileRepositoryRegistry.GetRepositoryPath(repositoryName.ToString());
                            return root + "\\" + path.ToString();
                        }
                    }
                    break;
                default:
                    break;

            }
            return string.Empty;
        }

        public virtual string XmlLabelName(PropertyInfo propertyInfo)
        {
            return propertyInfo.Name;
        }
        public virtual string ParseValue(object objValue, object item, PropertyInfo property)
        {
            var value = string.Empty;

            if (objValue != null)
            {
                // Si tiene la propiedad Path, se trata de un fichero, exportamos el name
                var propertyPath = objValue.GetType().GetProperty("Path");

                if (propertyPath != null)
                {
                    var propertyName = objValue.GetType().GetProperty("Name");
                    if (propertyName.GetValue(objValue, null) != null)
                    {
                        value = propertyName.GetValue(objValue, null).ToString();
                    }
                }
                else
                {
                    // Si tiene la propiedad código, exportamos el código
                    var propertyCode = objValue.GetType().GetProperty("Code");

                    if (propertyCode != null && propertyCode.GetValue(objValue, null) != null)
                    {
                        value = propertyCode.GetValue(objValue, null).ToString();
                    }
                    else if(property.Name == "CaseFolderHolders")
                    {
                        var propertyHolders = objValue.GetType().GetProperty("Id");
                        value = propertyHolders.GetValue(objValue, null).ToString();
                    }
                    else if(property.Name == "Comments")
                    {
                        var propertyComment = objValue.GetType().GetProperty("Text");
                        value = propertyComment.GetValue(objValue, null).ToString();
                    }
                    else
                    {
                        // Si no exportamos el nombre (traducido si es traducible)
                        var cultureStringValue = objValue as CultureString;

                        if (cultureStringValue != null)
                        {
                            value = cultureStringValue.SingleString;
                        }
                        else
                        {
                            value = objValue.ToString();

                            DateTime dt;
                            if (!property.Name.Equals("Code") && !value.Contains(".") && DateTime.TryParse(value, out dt))
                            {
                                value = dt.ToLocalTime().ToString();
                            }
                        }

                    }
                }

                value = ParseIfBoolean(value);
            }

            return value;
        }

        private static string ParseIfBoolean(string value)
        {
            if (value == "True" || value == "true")
            {
                value = "1";
            }

            if (value == "False" || value == "false")
            {
                value = "0";
            }

            return value;
        }

        private static void WriteXmlElement(XmlWriter writer, string tagName, string value, Dictionary<string, string> attributes)
        {
            writer.WriteStartElement(tagName);

            foreach (var attr in attributes)
            {
                writer.WriteAttributeString(attr.Key, attr.Value);
            }

            if (!string.IsNullOrEmpty(value))
            {
                writer.WriteValue(value);
            }

            writer.WriteEndElement();
        }

        private static void WriteXmlElement(XmlWriter writer, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                writer.WriteRaw(value);
            }
        }

        private static void WriteXmlElement(XmlWriter writer, string tagName, string value)
        {
            WriteXmlElement(writer, tagName, value, new Dictionary<string, string>());
        }
		private Dictionary <string, string> GetValueMetadata(FieldValue FieldValue)
        {
            if (FieldValue == null) return null;
            if (string.IsNullOrEmpty(FieldValue.Value)) return null;
            Dictionary<string, string> result = new Dictionary<string, string>();
            switch (FieldValue.Field.Type)
            {
                case "OrganizationDataBaseLink":

                    var organizationValue = Guid.TryParse(FieldValue.Value, out Guid gui) ? UserService.GetOrganization(gui) : null;
                    if(organizationValue != null)
                    {
                        result.Add(organizationValue.Code, organizationValue.Name);
                        return result;
                    }
                    break;

                case "ContactDataBaseLink":

                    foreach (var contactTypeDefined in FieldValue.Field.MinValue.Split(','))
                    {
                        var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                        var contactType = contentService.GetBaseContactType(contactTypeDefined);
                        var catalog = new AssemblyCatalog(contactType.Assembly);
                        var container = new CompositionContainer(catalog);

                        var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                        if (baseContactService != null)
                        {
                            var baseContact = (Guid.TryParse(FieldValue.Value, out Guid guid)) ? baseContactService.GetBaseContact(guid) : baseContactService.GetBaseContact(FieldValue.Value);

                            if (baseContact != null)
                            {
                                result.Add(baseContact.Code, baseContact.Name);
                                return result;
                            }
                        }
                    }

                    break;
                case "CustomOrganizationDataBaseLink":

                    var customorganizationValue = Guid.TryParse(FieldValue.Value, out Guid id) ? UserService.GetOrganization(id) : null;
                    if (customorganizationValue != null)
                    {
                        result.Add(customorganizationValue.Code, customorganizationValue.Name);
                        return result;
                    }
                    break;

                default:
                    result.Add("Id_"+FieldValue.Value, FieldValue.Value);
                    return result;
            }
            return null;
        }
        private string ConvertTrdVersion(string id)
        {       

            if (string.IsNullOrEmpty(id)) return "";

            
            var versionLabelTrd = sendq($"SELECT top(1) VersionLabel FROM TrdVersions WHERE Id='{id}'").List<string>();
            if (versionLabelTrd.Any())
            {
                return $"{versionLabelTrd.FirstOrDefault()}";
            }

            return "";
        }
        public string ConvertIdTrdEntityType(Guid id)
        {
            if (id == Guid.Empty) return "";

            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var entityType = customFieldService.GetEntityType(id);
            if (entityType == null) return "";
            return entityType.Code;
        }


        private static IQuery sendq(string querystring)
        {
            var bf = CreateSession();
            var session = (bf.GetSession());
            IQuery query = session.CreateSQLQuery(querystring);
            return query;
        }
        private static BurrowFramework CreateSession()
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }

            return burrowFramework;
        }
    }


    public class SerializeXmlUtil<T> : SerializeXmlUtil
    {
        public override string ParseValue(object objValue, object item, PropertyInfo property)
        {
            var value = string.Empty;

            var serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            value = serializer.ParseValue(objValue, item, property);

            if (value == "#NO#")
            {
                return string.Empty;
            }

            if (string.IsNullOrEmpty(value))
            {
                value = base.ParseValue(objValue, item, property);
            }
            
            return value;
        }

        public override string XmlLabelName(PropertyInfo property)
        {
            var value = string.Empty;

            var serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            value = serializer.XmlLabelName(property);
            
            if (string.IsNullOrEmpty(value))
            {
                value = base.XmlLabelName(property);
            }

            return value;
        }
       
    }
}
