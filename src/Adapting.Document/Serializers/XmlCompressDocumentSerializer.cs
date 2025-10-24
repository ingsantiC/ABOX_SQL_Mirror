using System.IO;
using System.Web.Mvc;
using Adapting.Core.Application;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;

namespace Adapting.Document.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Xml.Serialization;
    using Microsoft.Practices.ServiceLocation;
    using Core.Contents;
    using Services;
    using Domain;
    using Adapting.Network.Services;


    [Serializable]
    [XmlRoot("dsDocument")]
    public static class XmlCompressDocumentSerializer
    {

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableDocument
        {
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("code")]
            public string Code { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("dateCreated")]
            public string DateCreated { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("dateModified")]
            public string DateModified { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("officialDate")]
            public string OfficialDate { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("language")]
            public string Language { get; set; }

            ///<summary>
            /// 
            /// </summary>
            [XmlElement("mode")]
            public string Mode { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("title")]
            public string Title { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("author")]
            public string Author { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("description")]
            public string Description { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("workflowState")]
            public string WorkflowState { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("workflowStateDate")]
            public string WorkflowStateDate { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("versionSerieId")]
            public string VersionSerieId { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("versionLabel")]
            public string VersionLabel { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("versionDetail")]
            public string VersionDetail { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("hasRelations")]
            public string HasRelations { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("isArchived")]
            public string IsArchived { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("isDraft")]
            public string IsDraft { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("isRecord")]
            public string IsRecord { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("isLocked")]
            public string IsLocked { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("lockedBy")]
            public string LockedBy { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("folder")]
            public SerializableFolder Folder { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("documentType")]
            public SerializableDocumentType DocumentType { get; set; }

            [XmlArray("schemas")]
            [XmlArrayItem("schema")]
            public List<SerializableSchema> Schemas { get; set; }

            ///<summary>
            /// 
            /// </summary>
            [XmlElement("mainAnnex", IsNullable = true)]
            public SerializableDocumentMainAnnex MainAnnex { get; set; }

            ///<summary>
            /// 
            /// </summary>
            [XmlArray("annexes")]
            [XmlArrayItem("annex")]
            public List<SerializableDocumentAnnex> Annexes { get; set; }

            ///<summary>
            /// 
            /// </summary>
            [XmlArray("versions")]
            [XmlArrayItem("version")]
            public List<SerializableDocumentVersion> Versions { get; set; }

            ///<summary>
            /// 
            /// </summary>
            [XmlArray("relations")]
            [XmlArrayItem("documentId")]
            public List<Guid> Relations { get; set; }

            ///<summary>
            /// 
            /// </summary>
            [XmlElement("logs")]
            public SerializableDocumentLog Logs { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="document"></param>
            /// <returns></returns>
            public static SerializableDocument BuildFromDocument(Document document)
            {
                if (document == null)
                {
                    return null;
                }
           
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
                var versions = document.VersionSerieId != Guid.Empty ? documentService.GetVersionDocuments(document.VersionSerieId) : new List<Domain.Document>();
                         

                var documentSerializable =  new SerializableDocument
                {
                    Id = document.Id.ToString(),
                    Code = document.Code,
                    DateCreated = document.DateCreated.ToLocalTime().ToString(),
                    DateModified = document.DateModified.ToLocalTime().ToString(),
                    OfficialDate = document.OfficialDate.HasValue ? document.OfficialDate.Value.ToLocalTime().ToString() : "",
                    Language = document.Language,
                    Title = document.Title.SingleString,
                    Author = document.Author,
                    Description = document.Description.SingleString,
                    WorkflowState = document.WorkflowState,
                    WorkflowStateDate = document.WorkflowStateDate.ToLocalTime().ToString(),
                    VersionSerieId = document.VersionSerieId.ToString(),
                    VersionLabel = document.VersionLabel,
                    VersionDetail = document.VersionDetail,
                    HasRelations = document.HasRelations ? "true" : "false",
                    IsArchived = document.IsArchived ? "true" : "false",
                    IsDraft = document.IsDraft ? "true" : "false",
                    IsRecord = document.IsRecord ? "true" : "false",
                    LockedBy = document.LockedBy,
                    Folder = SerializableFolder.BuildFromDocument(document),
                    DocumentType = SerializableDocumentType.BuildFromDocument(document),
                    Schemas = document.Schemas.Select(SerializableSchema.BuildFromSchema).ToList(),
                    //Fields = document.FieldValues.Select(fieldValue => SerializableField.BuildFromDocument(fieldValue, document, helper)).ToList(),
                    MainAnnex = SerializableDocumentMainAnnex.BuildFromDocument(document),
                    Annexes = document.Files.Select(SerializableDocumentAnnex.BuildFromAnnex).ToList(),
                    Versions = versions.Where(docVersion => docVersion.Id != document.Id).Select(SerializableDocumentVersion.BuildFromDocumentVersion).ToList(),
                    Relations = documentService.GetRelatedDocuments(document).Select(doc => doc.Id).ToList(),
                    Logs = new SerializableDocumentLog()

                };

                if (document.FieldValues.Any())
                {
                    HtmlHelper helper;
                    try
                    {
                        var controllerContext = new ControllerContext();
                        helper = GetNewHtmlHelper(controllerContext);
                    }
                    catch (Exception)
                    {
                        helper = null;
                    }

                    foreach (var fv in document.FieldValues)
                    {
                        var fvSerializable = SerializableField.BuildFromDocument(fv, document, helper);
                        if(documentSerializable.Schemas == null) documentSerializable.Schemas = new List<SerializableSchema>();
                        var schemaSerializer = documentSerializable.Schemas.FirstOrDefault(x => x.Code == fv.Field.Schema.Code) ?? documentSerializable.Schemas.FirstOrDefault(x => x.Id == SerializableSchema.defaultSchemaId);
                        if (schemaSerializer == null)
                        {
                            schemaSerializer = new SerializableSchema()
                            {
                                Id = SerializableSchema.defaultSchemaId,
                                Code = SerializableSchema.defaultSchemaCode,
                                Name = "Default Schema",
                                Description = "Default schema auto-created by Abox."
                            };
                            documentSerializable.Schemas.Add(schemaSerializer);
                        }
                        if(schemaSerializer.Fields == null) schemaSerializer.Fields = new List<SerializableField>();
                        schemaSerializer.Fields.Add(fvSerializable);
                    }
                }

                //Agregar logs de eventos del contenido
                var eventLogs = auditService.FindAllEventLogEntries().Where(x => x.TargetId == document.Id).ToList();
                if (eventLogs.Any())
                {
                    documentSerializable.Logs.EventLogs = new List<SerializableEventLog>();
                    foreach (var eventLog in eventLogs)
                    {
                        var eventLogSerializable = SerializableEventLog.BuildFromEventLog(eventLog);
                        documentSerializable.Logs.EventLogs.Add(eventLogSerializable);
                    }
                }

                //Agregar logs de workflow del contenido
                var workflowLogs = workflowService.FindWorkflowLogs(document);
                if (workflowLogs.Any())
                {
                    documentSerializable.Logs.WorkflowLogs = new List<SerializableWorkflowLog>();
                    foreach (var workflowLog in workflowLogs)
                    {
                        var eventWorkflowSerializable = SerializableWorkflowLog.BuildFromWorkflowLog(workflowLog);
                        documentSerializable.Logs.WorkflowLogs.Add(eventWorkflowSerializable);
                    }
                }

                return documentSerializable;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableDocumentMainAnnex
        {
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("name")]
            public string Name { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("mimeType")]
            public string MimeType { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("dateCreated")]
            public string DateCreated { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("author")]
            public string Author { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("size")]
            public string Size { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("description")]
            public string Description { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="document"></param>
            /// <returns></returns>
            public static SerializableDocumentMainAnnex BuildFromDocument(Domain.Document document)
            {
                if (document?.MainFile == null) return null;

                return new SerializableDocumentMainAnnex
                {
                    Id = document.MainFile.Id.ToString(),
                    Name = document.MainFile.Name,
                    MimeType = document.MainFile.MimeType,
                    DateCreated = document.MainFile.DateCreated.ToString(),
                    Author = string.IsNullOrEmpty(document.MainFile.AuthorName) ? "" : document.MainFile.AuthorName,
                    Size = document.MainFile.Size.ToString(),
                    Description = string.IsNullOrEmpty(document.MainFile.Description) ? "" : document.MainFile.Description
                };
            }

        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableDocumentAnnex
        {
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("name")]
            public string Name { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("mimeType")]
            public string MimeType { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("dateCreated")]
            public string DateCreated { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("author")]
            public string Author { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("size")]
            public string Size { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("description")]
            public string Description { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="item"></param>
            /// <returns></returns>
            public static SerializableDocumentAnnex BuildFromAnnex(File item)
            {
                if (item == null) return null;

                return new SerializableDocumentAnnex
                {
                    Id = item.Id.ToString(),
                    Name = item.Name,
                    MimeType = item.MimeType,
                    DateCreated = item.DateCreated.ToString(),
                    Author = string.IsNullOrEmpty(item.AuthorName) ? "" : item.AuthorName,
                    Size = item.Size.ToString(),
                    Description = string.IsNullOrEmpty(item.Description) ? "" : item.Description
                };


            }

        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableDocumentVersion
        {
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("title")]
            public string Title { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("dateCreated")]
            public string DateCreated { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("dateModified")]
            public string DateModified { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("author")]
            public string Author { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("versionLabel")]
            public string VersionLabel { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("versionDetail")]
            public string VersionDetail { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("activeVersion")]
            public string ActiveVersion { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="item"></param>
            /// <returns></returns>
            public static SerializableDocumentVersion BuildFromDocumentVersion(Document item)
            {
                if (item == null)
                {
                    return null;
                }

                return new SerializableDocumentVersion
                {
                    Id = item.Id.ToString(),
                    Title = item.Title.ToString(),
                    DateCreated = item.DateCreated.ToString(),
                    DateModified = item.DateModified.ToString(),
                    Author = item.Author,
                    VersionLabel = item.VersionLabel,
                    VersionDetail = item.VersionDetail,
                    ActiveVersion = item.IsActiveVersion ? "true" : "false"
                };
            }

        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableDocumentType
        {
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("code")]
            public string Code { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("name")]
            public string Name { get; set; }
            
            /// <summary>
            /// 
            /// </summary>
            /// <param name="document"></param>
            /// <returns></returns>
            public static SerializableDocumentType BuildFromDocument(Document document)
            {
                if (document.EntityType == null) return null;

                return new SerializableDocumentType
                {
                    Id = document.EntityType.Id.ToString(),
                    Code = document.EntityType.Code,
                    Name = document.EntityType.Name.SingleString
                };
            }

        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableFolder
        {
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("code")]
            public string Code { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("name")]
            public string Name { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("entity")]
            public string Entity { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="document"></param>
            /// <returns></returns>
            public static SerializableFolder BuildFromDocument(Document document)
            {
                if (document.Folder == null) return null;

                return new SerializableFolder
                {
                    Id = document.Folder.Id.ToString(),
                    Code = document.Folder.Code,
                    Name = document.Folder.Title.SingleString,
                    Entity = document.Folder.EntityDiscriminator
                };
            }

        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableSchema
        {
            public static int defaultSchemaId = 99928;
            public static string defaultSchemaCode = "defaultSchema";

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public int Id { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("code")]
            public string Code { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("name")]
            public string Name { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("description")]
            public string Description { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlArray("fields")]
            [XmlArrayItem("field")]
            public List<SerializableField> Fields { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="schema"></param>
            /// <returns></returns>
            public static SerializableSchema BuildFromSchema(Schema schema)
            {
                return new SerializableSchema
                {
                    Id = schema.Id,
                    Code = schema.Code,
                    Name = schema.Name.SingleString,
                    Description = schema.Description
                };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableField
        {
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("code")]
            public string Code { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("name")]
            public string Name { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("type")]
            public string Type { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("value")]
            public string Value { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("stringValue")]
            public string StringValue { get; set; }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="document"></param>
            /// <returns></returns>
            public static SerializableField BuildFromDocument(FieldValue fieldValue, Document document, HtmlHelper helper)
            {
                if (fieldValue == null) return null;

                var isCalculated = false;

                var type = "";
                try
                {
                    var typeD = fieldValue.Field.GetFieldType(fieldValue.RawValue, document);
                    type = fieldValue.Field.Type;
                    if (typeD != type)
                    {
                        type += "∟" + typeD;
                        isCalculated = true;
                    }
                }catch (Exception)
                {
                    type = fieldValue.Field.Type;
                }

                var rawValue = "";
                try
                {
                    rawValue = fieldValue.RawValue;
                    if(isCalculated)
                        rawValue = fieldValue.Field.GetFieldRawValue(fieldValue.RawValue, document);
                }
                catch (Exception)
                {
                    rawValue = fieldValue.RawValue;
                }

                var stringValue = "";
                try
                {
                    stringValue = fieldValue.Field.StringValue(helper, string.IsNullOrEmpty(fieldValue.RawValue) ? string.Empty : fieldValue.RawValue, document);
                }
                catch (Exception)
                {
                    stringValue = rawValue;
                }

                return new SerializableField
                {
                    Id = fieldValue.Field.Id.ToString(),
                    Code = fieldValue.Field.Code,
                    Name = fieldValue.Field.Name.SingleString,
                    Type = type,
                    Value = rawValue,
                    StringValue = stringValue
                };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
         public class SerializableDocumentLog
         {
             [XmlArray("eventLogs")]
             [XmlArrayItem("eventLog")]
             public List<SerializableEventLog> EventLogs { get; set; }

             [XmlArray("workflowLogs")]
             [XmlArrayItem("workflowLog")]
             public List<SerializableWorkflowLog> WorkflowLogs { get; set; }

        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableEventLog
        {
            
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("action")]
            public string Action { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("user")]
            public string User { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("date")]
            public string Date { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("parameters")]
            public string Parameters { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("description")]
            public string Description { get; set; }


            /// <summary>
            /// 
            /// </summary>
            /// <param name="eventLog"></param>
            /// <returns></returns>
            public static SerializableEventLog BuildFromEventLog (EventLog eventLog)
            {

                return new SerializableEventLog
                {
                    Id = eventLog.Id.ToString(),
                    Action = eventLog.Action.ToString(),
                    User = eventLog.UserName,
                    Date = eventLog.Date.ToString(),
                    Parameters = eventLog.Parameters.ToString(),
                    Description = eventLog.Description
                };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [Serializable]
        public class SerializableWorkflowLog
        {

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("id")]
            public string Id { get; set; }
            /// <summary>
            /// 
            /// </summary>
            [XmlElement("previousState")]
            public string PreviousState { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("currentState")]
            public string CurrentState { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("dateState")]
            public string DateState { get; set; }

            /// <summary>
            /// 
            /// </summary>
            [XmlElement("comments")]
            public string Comments { get; set; }
          


            /// <summary>
            /// 
            /// </summary>
            /// <param name="workflowLog"></param>
            /// <returns></returns>
            public static SerializableWorkflowLog BuildFromWorkflowLog(WorkflowLog workflowLog)
            {

                return new SerializableWorkflowLog
                {
                    Id = workflowLog.Id.ToString(),
                    PreviousState = workflowLog.PreviousState,
                    CurrentState = workflowLog.CurrentState,
                    DateState = workflowLog.DateState.ToString(),
                    Comments = workflowLog.Comments.ToString()
                };
            }
        }
        private static HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                        new WebFormView(controllerContext, "View"),
                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }
    }

}

        

