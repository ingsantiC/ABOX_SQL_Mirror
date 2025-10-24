namespace Adapting.Document.Serializers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Services;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Web.Util;
    using Domain;
    using Microsoft.Practices.ServiceLocation;

    [Serializer(typeof(Document))]
    public class DocumentExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Id","Reference", "Reason", "Children", "FieldValues", "Schemas", "Contents", "ActionNames", "IsDraft", "Name", "NoInheritPermissions", "HasCachedAcl", "WorkflowId", "IsActive", "IsLabeled", "VersionSerieId", "AclEntries", "_AclEntries", "AclCacheHierarchies", "RecordDateHashChecked", "HolderCodes" };

        public string Serialize(object target)
        {
            var serializeXmlUtil = new SerializeXmlUtil<Document>();

            return serializeXmlUtil.BuildXmlItem(target as Document, ExcludedProperties);
        }

        public string SerializeList(object targets)
        {
            return SerializeList(targets, ExcludedProperties);
        }

        public string SerializeList(object targets, IList<string> excludedProperties)
        {
            var serializeXmlUtil = new SerializeXmlUtil<Document>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            return null;
        }
        public  IEnumerable<object> FindReferences(string caseFolderCode)
        {
            List<Document> docs = new List<Document>();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var resutl = documentService.FindAllCaseFoldeHolders().Where(x => x.IsReference && x.CaseFolder.Code.Contains(caseFolderCode));
            foreach (var item in resutl)
            {
                item.Document.Name = item.Document.Name+",true";
                docs.Add(item.Document);
            }
            var a = docs.AsEnumerable<object>();
            return a;
        }



        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            var document = item as Document;
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var value = string.Empty;

            if (document != null && objValue != null)
            {
                if (property.Name == "HasRelations")
                {
                    var relatedDocuments = documentService.GetRelatedDocuments(document);

                    foreach (var relatedDocument in relatedDocuments)
                    {
                        value += relatedDocument.Code + ",";
                    }

                    if (value.LastIndexOf(',') != -1 && value.LastIndexOf(',') == value.Length - 1)
                    {
                        value = value.Substring(0, value.Length - 1);
                    }
                }

                if (property.Name == "Parent")
                {
                    var caseFolderHolders = documentService.FindAllCaseFolderHolderByDocument(document);

                    if (caseFolderHolders.Count() > 0)
                    {
                        foreach (var caseFolderHolder in caseFolderHolders)
                        {
                            value += caseFolderHolder.CaseFolder.Code + " - " + caseFolderHolder.CaseFolderElement.Code + ",";
                        }

                        if (value.LastIndexOf(',') != -1 && value.LastIndexOf(',') == value.Length - 1)
                        {
                            value = value.Substring(0, value.Length - 1);
                        }
                    }
                    else
                    {
                        value = "#NO#";
                    }
                }
            }

            return value;
        }

        public string XmlLabelName(PropertyInfo property)
        {
            if (property.Name == "HasRelations")
            {
                return "Relations";
            }

            if (property.Name == "Parent")
            {
                return "HolderCodes";
            }

            return null;
        }

        ///<summary>
        /// Añade Filtros una vez realizadas las busquedas
        ///</summary>
        ///<param name="items"></param>
        public IEnumerable<object> Filter(IEnumerable<object> items)
        {
            return items;
        }

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new System.NotImplementedException();
        }
    }
}
