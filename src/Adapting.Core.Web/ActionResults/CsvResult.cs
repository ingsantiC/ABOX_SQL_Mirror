using System;

namespace Adapting.Core.Web.ActionResults
{
    using System.Collections;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Extensions;
    using Common.Culture;
    using Contents;
    using Core.Contents;
    using Models;
    using Microsoft.Practices.ServiceLocation;
    using Core.Membership;
    using Adapting.Core.Tasks;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Providers;
    using System.ComponentModel.Composition.Hosting;
    using System.Linq;
    using Adapting.Common.Interfaces;
    using System.ComponentModel.Composition;
    using Adapting.Core.Interfaces;
    using NHibernate;
    using NHibernate.Burrow;
    using Adapting.Core.Application;


    /// <summary>
    /// Representa el resultado de una acción formateado a CSV
    /// </summary>
    public class CsvResult : BaseResult
    {
        public virtual IUserService UserService
        {
            get { return ServiceLocator.Current.GetInstance<IUserService>(); }
        }
        public virtual IContentService contentService
        {
            get { return ServiceLocator.Current.GetInstance<IContentService>(); }
        }

        public virtual ICustomFieldService customFieldService
        {
            get { return ServiceLocator.Current.GetInstance<ICustomFieldService>(); }
        }

        private string csvName;
        private Dictionary<string, string> ExcludedPropertyOrderAndNames;

        public CsvResult(IEnumerable items)
        {
            this.Items = items;
            this.ExcludedProperties = new List<string>();
        }

        public CsvResult(IEnumerable items, List<string> excludedProperties)
        {
            this.Items = items;
            this.ExcludedProperties = excludedProperties;
        }
        public CsvResult(string name,IEnumerable items, List<string> excludedProperties)
        {
            this.csvName = name;
            this.Items = items;
            this.ExcludedProperties = excludedProperties;
        }
        public CsvResult(string name, IEnumerable items, List<string> excludedProperties, Dictionary<string, string> excludedPropertyOrderAndNames)
        {
            this.csvName = name;
            this.Items = items;
            this.ExcludedProperties = excludedProperties;
            this.ExcludedPropertyOrderAndNames = excludedPropertyOrderAndNames;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            if (string.IsNullOrEmpty(csvName))
            {
                csvName = context.RouteData.Values["controller"] + ".csv";
            }

            if (csvName.ToLower().Equals("roles.csv"))
            {
                var excludedCsvProperties = new List<string> { "Id", "Reason", "Tasks"};
                this.ExcludedProperties = excludedCsvProperties;
            }

            string csv = this.BuildCsv();            

            HttpResponseBase response = context.HttpContext.Response;
            response.ContentType = ListFormat.Csv;
            response.AppendHeader("Content-Disposition", "attachment; filename=" + csvName);
            response.ContentEncoding = Encoding.Unicode;
            response.Charset = Encoding.Unicode.WebName;

            response.Write(csv);
        }

        internal string BuildCsv()
        {
            var sb = new StringBuilder();

            var properties = ExtractProperties();

            properties = Util.SerializeXmlUtil.AddCustomProperties(properties);

            var header = "";
            var headCompleted = false;

            IList<string> headerMetadata = new List<string>();
            
            foreach (var item in this.Items)
            {
                var dicProperties = new Dictionary<string, IList<string>>();

                var valueMetadata = "";
                foreach (var property in properties)
                {
                    var listValue = new List<string>();

                    if (ExcludedProperties != null && !ExcludedProperties.Contains(property.Name))
                    {
                        var _valueMetadata = string.Empty;
                        var _header = string.Empty;

                        _header = GetHeaderName(header, property);

                        GetValue(property, item, sb, headerMetadata, out _valueMetadata, listValue);
                        valueMetadata += _valueMetadata;

                        if (!dicProperties.ContainsKey(property.Name + ";") && property.Name != "Metadata")
                        {
                            if (!string.IsNullOrEmpty(_header))
                            {
                                if (item is MessageLog  && property.Name.ToLower() == "subcode")
                                {
                                    var messageLog = item as MessageLog;
                                    if (messageLog != null)
                                    {
                                        var content = contentService.GetContent(messageLog.IdContent);
                                        if (content != null)
                                        {
                                            List<string> listCode = new List<string>();
                                            listCode.Add($"{content.Code};");
                                            dicProperties.Add(_header, listCode);
                                        }
                                        else
                                        {
                                            if (_header == "Codigo del documento;")
                                            {
                                                List<string> listCode = new List<string>();
                                                listCode.Add($"NA;");
                                                dicProperties.Add(_header, listCode);
                                            }
                                            else
                                            {
                                                dicProperties.Add(_header, listValue);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        dicProperties.Add(_header, listValue);
                                    }
                         
                                }
                                else
                                {
                                    dicProperties.Add(_header, listValue);
                                }
                                
                            }
                            else
                            {
                                dicProperties.Add(property.Name + ";", listValue);
                            }
                        }
                    }
                    
                }

                if (ExcludedPropertyOrderAndNames != null && ExcludedPropertyOrderAndNames.Count > 0)
                {
                    foreach (var propertyName in ExcludedPropertyOrderAndNames)
                    {
                        if (!dicProperties.ContainsKey(propertyName.Key + ";")) continue;
                        if(propertyName.Key == "Priority")
                        {
                            #region Asignar contact a tarea
                            if (item is Task)
                            {
                                var medatada = ExcludedPropertyOrderAndNames["Medatada"];
                                var itemTask = item as Task;
                                var content = contentService.GetContent(itemTask.SourceId);
                                if (!string.IsNullOrEmpty(medatada))
                                {
                                    foreach (var codeMetadata in medatada.Split(','))
                                    {
                                        var metadataTitle = customFieldService.GetField(codeMetadata);
                                        if (!headCompleted) header += "CODE_" + metadataTitle.Name.SingleString + ";";
                                        if (!headCompleted) header += "NAME_" + metadataTitle.Name.SingleString + ";";
                                        if (content != null)
                                        {
                                            var FieldValue = content.GetFieldValue(codeMetadata);
                                            if (FieldValue != null)
                                            {
                                                var datosContact = customFieldService.GetValueMetadataContactDataBaseLink(FieldValue, false);
                                                if (datosContact != null)
                                                {
                                                    sb.Append(string.Join("", datosContact.Code + ";"));
                                                    sb.Append(string.Join("", datosContact.Name + ";"));
                                                }
                                                else
                                                {
                                                    sb.Append(string.Join("", "" + ";"));
                                                    sb.Append(string.Join("", "" + ";"));
                                                }
                                            }
                                            else
                                            {
                                                sb.Append(string.Join("", "" + ";"));
                                                sb.Append(string.Join("", "" + ";"));
                                            }
                                        }
                                        else
                                        {
                                            sb.Append(string.Join("", "" + ";"));
                                            sb.Append(string.Join("", "" + ";"));
                                        }                                        
                                    }
                                }
                            }
                            #endregion
                        }
                        if (propertyName.Key == "SourceId")
                        {
                            if (item is Task)
                            {
                                var itemTask = item as Task;
                                var content = contentService.GetContent(itemTask.SourceId);
                                if (!headCompleted) header += "Tipo de entidad de origen;";
                                if (content != null)
                                {
                                    var itemContent = content as IWorkflableContent;
                                    sb.Append(string.Join("", itemContent.EntityType.Name.SingleString + "(" + itemContent.EntityType.Code + ")" + ";"));
                                }
                                else
                                {
                                    sb.Append(string.Join("", "" + ";"));
                                }
                            }
                        }
                        var result = dicProperties[propertyName.Key + ";"];
                        if (!headCompleted) header += propertyName.Value + ";";
                        sb.Append(string.Join("", result));
                    }
                    
                }
                else
                {
                    if (dicProperties.ContainsKey(CsvResultArgs.Code + ";"))
                    {
                        var code = dicProperties[CsvResultArgs.Code + ";"];
                        if (!headCompleted) header += CsvResultArgs.Code + ";";
                        sb.Append(string.Join("", code));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.Title + ";"))
                    {
                        var title = dicProperties[CsvResultArgs.Title + ";"];
                        if (!headCompleted) header += CsvResultArgs.Title + ";";
                        sb.Append(string.Join("", title));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.Author + ";"))
                    {
                        var Author = dicProperties[CsvResultArgs.Author + ";"];
                        if (!headCompleted) header += CsvResultArgs.Author + ";";
                        sb.Append(string.Join("", Author));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.Description + ";"))
                    {
                        var Description = dicProperties[CsvResultArgs.Description + ";"];
                        if (!headCompleted) header += CsvResultArgs.Description + ";";
                        sb.Append(string.Join("", Description));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.EntityType + ";"))
                    {
                        var EntityType = dicProperties[CsvResultArgs.EntityType + ";"];
                        if (!headCompleted) header += CsvResultArgs.EntityType + ";";
                        sb.Append(string.Join("", EntityType));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.Folder + ";"))
                    {
                        var Folder = dicProperties[CsvResultArgs.Folder + ";"];
                        if (!headCompleted) header += CsvResultArgs.Folder + ";";
                        sb.Append(string.Join("", Folder));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.WorkflowState + ";"))
                    {
                        var WorkflowState = dicProperties[CsvResultArgs.WorkflowState + ";"];
                        if (!headCompleted) header += CsvResultArgs.WorkflowState + ";";
                        sb.Append(string.Join("", WorkflowState));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.WorkflowStateDate + ";"))
                    {
                        var WorkflowStateDate = dicProperties[CsvResultArgs.WorkflowStateDate + ";"];
                        if (!headCompleted) header += CsvResultArgs.WorkflowStateDate + ";";
                        sb.Append(string.Join("", WorkflowStateDate));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.MainFile + ";"))
                    {
                        var MainFile = dicProperties[CsvResultArgs.MainFile + ";"];
                        if (!headCompleted) header += CsvResultArgs.MainFile + ";";
                        sb.Append(string.Join("", MainFile));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.Files + ";"))
                    {
                        var Files = dicProperties[CsvResultArgs.Files + ";"];
                        if (!headCompleted) header += CsvResultArgs.Files + ";";
                        sb.Append(string.Join("", Files));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.FileAnnexes + ";"))
                    {
                        var FileAnnexes = dicProperties[CsvResultArgs.FileAnnexes + ";"];
                        if (!headCompleted) header += CsvResultArgs.FileAnnexes + ";";
                        sb.Append(string.Join("", FileAnnexes));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.AnnexesFileNames + ";"))
                    {
                        var AnnexesFileNames = dicProperties[CsvResultArgs.AnnexesFileNames + ";"];
                        if (!headCompleted) header += CsvResultArgs.AnnexesFileNames + ";";
                        sb.Append(string.Join("", AnnexesFileNames));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.Keywords + ";"))
                    {
                        var Keywords = dicProperties[CsvResultArgs.Keywords + ";"];
                        if (!headCompleted) header += CsvResultArgs.Keywords + ";";
                        sb.Append(string.Join("", Keywords));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.Mode + ";"))
                    {
                        var Mode = dicProperties[CsvResultArgs.Mode + ";"];
                        if (!headCompleted) header += CsvResultArgs.Mode + ";";
                        sb.Append(string.Join("", Mode));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.VersionSerieId + ";"))
                    {
                        var VersionSerieId = dicProperties[CsvResultArgs.VersionSerieId + ";"];
                        if (!headCompleted) header += CsvResultArgs.VersionSerieId + ";";
                        sb.Append(string.Join("", VersionSerieId));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.VersionLabel + ";"))
                    {
                        var VersionLabel = dicProperties[CsvResultArgs.VersionLabel + ";"];
                        if (!headCompleted) header += CsvResultArgs.VersionLabel + ";";
                        sb.Append(string.Join("", VersionLabel));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.TrdVersionId + ";"))
                    {
                        var TrdVersionId = dicProperties[CsvResultArgs.TrdVersionId + ";"];
                        if (!headCompleted) header += CsvResultArgs.TrdVersionId + ";";
                        sb.Append(string.Join("", ConvertTrdVersion(TrdVersionId.FirstOrDefault())));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.VersionDetail + ";"))
                    {
                        var VersionDetail = dicProperties[CsvResultArgs.VersionDetail + ";"];
                        if (!headCompleted) header += CsvResultArgs.VersionDetail + ";";
                        sb.Append(string.Join("", VersionDetail));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.IsActiveVersion + ";"))
                    {
                        var IsActiveVersion = dicProperties[CsvResultArgs.IsActiveVersion + ";"];
                        if (!headCompleted) header += CsvResultArgs.IsActiveVersion + ";";
                        sb.Append(string.Join("", IsActiveVersion));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.HasRelations + ";"))
                    {
                        var HasRelations = dicProperties[CsvResultArgs.HasRelations + ";"];
                        if (!headCompleted) header += CsvResultArgs.HasRelations + ";";
                        sb.Append(string.Join("", HasRelations));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.IsArchived + ";"))
                    {
                        var IsArchived = dicProperties[CsvResultArgs.IsArchived + ";"];
                        if (!headCompleted) header += CsvResultArgs.IsArchived + ";";
                        sb.Append(string.Join("", IsArchived));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.IsLocked + ";"))
                    {
                        var IsLocked = dicProperties[CsvResultArgs.IsLocked + ";"];
                        if (!headCompleted) header += CsvResultArgs.IsLocked + ";";
                        sb.Append(string.Join("", IsLocked));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.LockedBy + ";"))
                    {
                        var LockedBy = dicProperties[CsvResultArgs.LockedBy + ";"];
                        if (!headCompleted) header += CsvResultArgs.LockedBy + ";";
                        sb.Append(string.Join("", LockedBy));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.IsRecord + ";"))
                    {
                        var IsRecord = dicProperties[CsvResultArgs.IsRecord + ";"];
                        if (!headCompleted) header += CsvResultArgs.IsRecord + ";";
                        sb.Append(string.Join("", IsRecord));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.RecordDateCreated + ";"))
                    {
                        var RecordDateCreated = dicProperties[CsvResultArgs.RecordDateCreated + ";"];
                        if (!headCompleted) header += CsvResultArgs.RecordDateCreated + ";";
                        sb.Append(string.Join("", RecordDateCreated));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.RecordAuthor + ";"))
                    {
                        var RecordAuthor = dicProperties[CsvResultArgs.RecordAuthor + ";"];
                        if (!headCompleted) header += CsvResultArgs.RecordAuthor + ";";
                        sb.Append(string.Join("", RecordAuthor));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.RecordDateHashChecked + ";"))
                    {
                        var RecordDateHashChecked = dicProperties[CsvResultArgs.RecordDateHashChecked + ";"];
                        if (!headCompleted) header += CsvResultArgs.RecordDateHashChecked + ";";
                        sb.Append(string.Join("", RecordDateHashChecked));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.RecordFile + ";"))
                    {
                        var RecordFile = dicProperties[CsvResultArgs.RecordFile + ";"];
                        if (!headCompleted) header += CsvResultArgs.RecordFile + ";";
                        sb.Append(string.Join("", RecordFile));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.IsActive + ";"))
                    {
                        var IsActive = dicProperties[CsvResultArgs.IsActive + ";"];
                        if (!headCompleted) header += CsvResultArgs.IsActive + ";";
                        sb.Append(string.Join("", IsActive));
                    }

                    if (dicProperties.ContainsKey(CsvResultArgs.IsRegistered + ";"))
                    {
                        var IsRegistered = dicProperties[CsvResultArgs.IsRegistered + ";"];
                        if (!headCompleted) header += CsvResultArgs.IsRegistered + ";";
                        sb.Append(string.Join("", IsRegistered));
                    }

                    foreach (var dicProperty in dicProperties)
                    {
                        if (dicProperty.Key.StartsWith(CsvResultArgs.Code) || dicProperty.Key.StartsWith(CsvResultArgs.Title) || dicProperty.Key.StartsWith(CsvResultArgs.Author)
                            || dicProperty.Key.StartsWith(CsvResultArgs.Description) || dicProperty.Key.StartsWith(CsvResultArgs.EntityType) || dicProperty.Key.StartsWith(CsvResultArgs.Folder) || dicProperty.Key.StartsWith(CsvResultArgs.WorkflowState)
                            || dicProperty.Key.StartsWith(CsvResultArgs.WorkflowStateDate) || dicProperty.Key.StartsWith(CsvResultArgs.MainFile) || dicProperty.Key.StartsWith(CsvResultArgs.Files) || dicProperty.Key.StartsWith(CsvResultArgs.FileAnnexes)
                            || dicProperty.Key.StartsWith(CsvResultArgs.AnnexesFileNames) || dicProperty.Key.StartsWith(CsvResultArgs.Keywords) || dicProperty.Key.StartsWith(CsvResultArgs.Mode) || dicProperty.Key.StartsWith(CsvResultArgs.VersionSerieId)
                            || dicProperty.Key.StartsWith(CsvResultArgs.VersionLabel) || dicProperty.Key.StartsWith(CsvResultArgs.VersionDetail) || dicProperty.Key.StartsWith(CsvResultArgs.IsActiveVersion) || dicProperty.Key.StartsWith(CsvResultArgs.HasRelations)
                            || dicProperty.Key.StartsWith(CsvResultArgs.IsArchived) || dicProperty.Key.StartsWith(CsvResultArgs.IsLocked) || dicProperty.Key.StartsWith(CsvResultArgs.LockedBy) || dicProperty.Key.StartsWith(CsvResultArgs.IsRecord)
                            || dicProperty.Key.StartsWith(CsvResultArgs.RecordDateCreated) || dicProperty.Key.StartsWith(CsvResultArgs.RecordAuthor) || dicProperty.Key.StartsWith(CsvResultArgs.RecordDateHashChecked)
                            || dicProperty.Key.StartsWith(CsvResultArgs.RecordFile) || dicProperty.Key.StartsWith(CsvResultArgs.IsActive) || dicProperty.Key.StartsWith(CsvResultArgs.IsRegistered) || dicProperty.Key.StartsWith(CsvResultArgs.TrdVersionId))
                        {
                            continue;
                        }

                        var result = dicProperties[dicProperty.Key];
                        if (!headCompleted) header += dicProperty.Key;
                        sb.Append(string.Join("", result));
                    }
                }                

                sb.Append(valueMetadata);

                sb.Append("\n");

                headCompleted = true;
            }

            foreach (var h in headerMetadata)
            {
                header += h + ";";
            }
            header += "\n";

            sb.Insert(0, header);

            return sb.ToString();
        }

        private string GetHeaderName(string header, System.Reflection.PropertyInfo property)
        {
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            var result = string.Empty;

            if (!header.StartsWith(property.Name + ";") && !header.Contains(";" + property.Name + ";") && property.Name != "Metadata")
            {

                switch (property.Name)
                {
                    case ("Subject"):
                        result = helper.Resource("Core, Subject") + ";";
                        break;
                    case ("Sender"):
                        result = helper.Resource("Core, Sender") + ";";
                        break;
                    case ("Recipient"):
                        result = helper.Resource("Core, Recipient") + ";";
                        break;
                    case ("Transport"):
                        result = helper.Resource("Core, Transport") + ";";
                        break;
                    case ("Status"):
                        result = helper.Resource("Core, Status") + ";";
                        break;
                    case ("IdContent"):
                        result = helper.Resource("Core, IdContent") + ";";
                        break;
                    case ("Body"):
                        result = helper.Resource("Core, Body") + ";";
                        break;
                    case ("Error"):
                        result = helper.Resource("Core, Error") + ";";
                        break;
                    case ("SentDate"):
                        result = helper.Resource("Core, Date") + ";";
                        break;
                    case ("SubCode"):
                        result = helper.Resource("Core, SubCode") + ";";
                        break;

                    default:
                        result = property.Name + ";";
                        break;
                }
            }

            return result;
        }

        private void GetValue(System.Reflection.PropertyInfo property, object item, StringBuilder sb, IList<string> headerMetadata, out string valueMetadata, List<string> values)
        {
            var value = string.Empty;
            valueMetadata = string.Empty;

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            switch (property.PropertyType.Name)
            {
                case "IList`1":
                    var objValues = (IList)property.GetValue(item, null);

                    CultureString cultureValue;
                    if (objValues != null)
                    {
                        foreach (var element in objValues)
                        {
                            cultureValue = element as CultureString;
                            value += cultureValue != null ? cultureValue.SingleString + "," : element + ",";
                        }
                    }

                    values.Add(value + ";");

                    break;

                case "IDictionary`2":

                    IList<string> csvItemMetadata = new List<string>();

                    var itemsMetadata = (IDictionary)property.GetValue(item, null);

                    int globalIndex = 0;

                    foreach (var key in itemsMetadata.Keys)
                    {
                        var existsHeaderMetadata = false;
                        if (headerMetadata.Contains(((IProperty)key).Label))
                        {
                            globalIndex = headerMetadata.IndexOf(((IProperty)key).Label);
                            existsHeaderMetadata = true;
                        }
                        else
                        {
                            headerMetadata.Add(((IProperty)key).Label);
                        }

                        if (!existsHeaderMetadata)
                        {
                            // añado elementos vacíos hasta llegar al índice donde tengo que insertar
                            while (csvItemMetadata.Count < headerMetadata.Count)
                            {
                                csvItemMetadata.Add("");
                                globalIndex++;
                            }
                            var typeMetadata = key.GetType();
                            switch (typeMetadata.Name)
                            {
                                case "StringField":
                                    csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    break;
                                case "RoleLinkField":
                                    var resul = RolelinkValue(((IPropertyValue)itemsMetadata[key]).Value);
                                    if (resul.EndsWith(",")) { resul = resul.TrimEnd(','); }
                                    csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters(resul);
                                    break;
                                case "OrganizationField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid id);
                                    var org = UserService.GetOrganization(id);
                                    if (org != null)
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters(org.Code);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }                                    
                                    break;
                                case "CaseFolderField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idc);
                                    var caseFolder = contentService.GetContent(idc);
                                    if (caseFolder != null)
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters(caseFolder.Code);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }                                   
                                    break;
                                case "FolderField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idf);
                                    var folder = contentService.GetContent(idf);
                                    if (folder != null)
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters(folder.Code);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }
                                    break;
                                case "DocumentField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid iddoc);
                                    var document = contentService.GetContent(iddoc);
                                    if (document != null)
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters(document.Code);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }    
                                    break;
                                case "UserField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idu);
                                    var user = UserService.GetUser(idu);
                                    if (user != null) 
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters(user.UserName);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }                               

                                    break;
                                default:
                                    csvItemMetadata[globalIndex - 1] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    break;
                            }




                        }
                        else
                        {
                            // añado elementos vacíos hasta llegar al índice donde tengo que insertar
                            while (csvItemMetadata.Count <= globalIndex)
                            {
                                csvItemMetadata.Add("");
                            }
                            var typeMetadata = key.GetType();
                            switch (typeMetadata.Name)
                            {
                                case "StringField":
                                    csvItemMetadata[globalIndex] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    break;
                                case "RoleLinkField":
                                    var resul = RolelinkValue(((IPropertyValue)itemsMetadata[key]).Value);
                                    if (resul.EndsWith(",")) { resul = resul.TrimEnd(','); }
                                    csvItemMetadata[globalIndex] = EscapeSpecialCaracters(resul);
                                    break;
                                case "OrganizationField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid id);
                                    var org = UserService.GetOrganization(id);
                                    if (org != null)
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters(org.Code);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }
                                    break;
                                case "CaseFolderField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idc);
                                    var caseFolder = contentService.GetContent(idc);
                                    if (caseFolder != null)
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters(caseFolder.Code);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }
                                    break;
                                case "FolderField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idf);
                                    var folder = contentService.GetContent(idf);
                                    if (folder != null)
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters(folder.Code);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }
                                    break;
                                case "DocumentField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid iddoc);
                                    var document = contentService.GetContent(iddoc);
                                    if (document != null)
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters(document.Code);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }
                                    break;
                                case "UserField":
                                    Guid.TryParse(((IPropertyValue)itemsMetadata[key]).Value, out Guid idu);
                                    var user = UserService.GetUser(idu);
                                    if (user != null)
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters(user.UserName);
                                    }
                                    else
                                    {
                                        csvItemMetadata[globalIndex] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    }

                                    break;
                                default:
                                    csvItemMetadata[globalIndex] = EscapeSpecialCaracters((((IPropertyValue)itemsMetadata[key]).Value));
                                    break;
                            }
                         
                        }
                    }

                    foreach (var v in csvItemMetadata)
                    {
                        valueMetadata += v + ";";
                    }

                    break;
                case "Object":

                    value = Util.SerializeXmlUtil.GetValueCustomProperty(item, property);
                    values.Add(value + ";");

                    break;
                default:
                    var objValue = property.GetValue(item, null);

                    var isTypeFile = string.Equals(property.PropertyType.Name, "File") ? true : false;

                    //Caso especial para tareas #4986
                    if (objValue != null && csvName.Contains("Task"))
                    {
                        if (property.Name == "Category")
                        {
                            var name = objValue.GetType().GetProperty("Name").GetValue(objValue, null);
                            value = ParseValue(name, isTypeFile);
                        }
                        if (property.Name == "Priority")
                        {
                            value = helper.Resource("Core," + objValue.ToString() + "Priority");
                        }
                        if (property.Name == "SourceState" || property.Name == "State" || property.Name == "SelfArchivedState")
                        {
                            value = helper.Resource("Workflow," + objValue.ToString().Replace("[","").Replace("]", ""));
                        }
                    }

                    value = string.IsNullOrEmpty(value) ? ParseValue(objValue, isTypeFile) : value;

                    values.Add(value + ";");

                    break;
            }

        }
        private string RolelinkValue(string valueId)
        {           
            string[] roleLink = valueId?.Split(',');
            string resul = string.Empty;
            if (roleLink != null)
            {
                foreach (var role in roleLink)
                {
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
            return resul;
        }
        private string ParseValue(object objValue, bool file = false)
        {
            var value = string.Empty;
            if(objValue!=null)
            {
                var cultureStringValue = objValue as CultureString;
                if (cultureStringValue != null)
                {
                    var decodeValue = HttpUtility.HtmlDecode(cultureStringValue.SingleString);
                    value = EscapeSpecialCaracters(decodeValue);
                }else
                {
                    // Si tiene la propiedad código, exportamos el código
                    var propertyCode = objValue.GetType().GetProperty("Code");
                    if (propertyCode != null && propertyCode.GetValue(objValue, null) != null && !file)
                    {
                        value = propertyCode.GetValue(objValue, null).ToString();
                    }
                    else
                    {
                        value = EscapeSpecialCaracters(objValue.ToString());

                        DateTime dt;
                        if (DateTime.TryParse(value, out dt) && !value.Contains("."))
                        {
                            value = dt.ToLocalTime().ToString();
                        }
                    }
                }
            }
            return value;
        }

        private string EscapeSpecialCaracters(string value)
        {

            if (!string.IsNullOrEmpty(value) )
            {
                if (value.Contains("\n"))
                {
                    value = value.Replace("\n", "");
                }

                if (value.Contains("\r"))
                {
                    value = value.Replace("\r", "");
                }

                if (value.Contains("\""))
                {
                    value = value.Replace("\"", "");
                }

                if ((value.Contains(";") || value.Contains(",")))
                {
                    value = string.Format("\"{0}\"", value);
                }
            }


            return value;
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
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
                    if (organizationValue != null)
                    {
                        result.Add(organizationValue.Code, organizationValue.Name);
                        return result;
                    }
                    break;

                case "ContactDataBaseLink":

                    foreach (var contactTypeDefined in FieldValue.Field.MinValue.Split(','))
                    {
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
            if (string.IsNullOrEmpty(id)) return ";";

            id = id.Substring(0, id.Length - 1);
            var versionLabelTrd = sendq($"SELECT top(1) VersionLabel FROM TrdVersions WHERE Id='{id}'").List<string>();
            if (versionLabelTrd.Any())
            {
                return $"{versionLabelTrd.FirstOrDefault()};";
            }

            return ";";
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

    internal class CsvResultArgs
    {
        public const string Code = "Code";
        public const string Title = "Title";
        public const string Author = "Author";
        public const string Description = "Description";
        public const string EntityType = "EntityType";
        public const string Folder = "Folder";
        public const string WorkflowState = "WorkflowState";
        public const string WorkflowStateDate = "WorkflowStateDate";
        public const string MainFile = "MainFile";
        public const string Files = "Files";
        public const string FileAnnexes = "FileAnnexes";
        public const string AnnexesFileNames = "AnnexesFileNames";
        public const string Keywords = "Keywords";
        public const string Mode = "Mode";
        public const string VersionSerieId = "VersionSerieId";
        public const string VersionLabel = "VersionLabel";
        public const string TrdVersionId = "TrdVersionId";
        public const string VersionDetail = "VersionDetail";
        public const string IsActiveVersion = "IsActiveVersion";
        public const string HasRelations = "HasRelations";
        public const string IsArchived = "IsArchived";
        public const string IsLocked = "IsLocked";
        public const string LockedBy = "LockedBy";
        public const string IsRecord = "IsRecord";
        public const string RecordDateCreated = "RecordDateCreated";
        public const string RecordAuthor = "RecordAuthor";
        public const string RecordDateHashChecked = "RecordDateHashChecked";
        public const string RecordFile = "RecordFile";
        public const string IsActive = "IsActive";
        public const string IsRegistered = "IsRegistered";
    }
}