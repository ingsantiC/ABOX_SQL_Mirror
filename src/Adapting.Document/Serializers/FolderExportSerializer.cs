using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Serializers
{
    using System.Collections.Generic;
    using System.Reflection;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Web.Util;
    using Domain;
    using System.Linq;
    using System;

    [Serializer(typeof(Folder))]
    public class FolderExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Id", "Title", "Reference", "Reason", "AclCacheHierarchies", "CodeAndName", "Documents", "NotArchivedDocuments", "NotArchivedFolders", "NotArchivedCaseFolders", "Folders", "CaseFolders", "IsProtected", "IsClosed", "Keywords", "Children", "AllChildren", "ActionNames", "Contents", "Children", "FieldValues", "Comments", "Schemas", "HasCachedAcl", "AclEntries", "_AclEntries", "language", "EntityDiscriminator" };

        public string Serialize(object target)
        {
            return string.Empty;
        }

        public string SerializeList(object targets)
        {
            return SerializeList(targets, ExcludedProperties);
        }

        public string SerializeList(object targets, IList<string> excludedProperties)
        {
            var serializeXmlUtil = new SerializeXmlUtil<Folder>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var folders = documentService.FindAllFolders().Where(x=> !(x is CaseFolder));
            
            return folders;
        }

        ///<summary>
        /// Añade Filtros una vez realizadas las busquedas
        ///</summary>
        ///<param name="items"></param>
        public IEnumerable<object> Filter(IEnumerable<object> items)
        {
            return items;
        }

        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            return null;
        }

        public string XmlLabelName(PropertyInfo property)
        {
            return null;
        }

        public IEnumerable<object> FindReferences(string caseFolderCode)
        {
            return null;
        }

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var db = documentService.FindAllFolders();

            var InitDateString = filters.FirstOrDefault(x => x.Key == "InitDate");
            var EndDateString = filters.FirstOrDefault(x => x.Key == "EndDate");
            var ParentCode = filters.FirstOrDefault(x => x.Key == "ParentCode");
            var NameOrCode = filters.FirstOrDefault(x => x.Key == "NameOrCode");
            var CodeEntitytype = filters.FirstOrDefault(x => x.Key == "CodeEntitytype");

            if (!string.IsNullOrEmpty(NameOrCode.Value))
            {
                db = db.Where(x => x.Code.ToLower().Contains(NameOrCode.Value.ToLower()) || x.Name.ToLower().Contains(NameOrCode.Value.ToLower()));
            }

            if (DateTime.TryParse(InitDateString.Value, out DateTime InitDate))
            {
                db = db.Where(x => x.DateCreated >= InitDate);
            }

            if (DateTime.TryParse(EndDateString.Value, out DateTime EndDate))
            {
                db = db.Where(x => x.DateCreated <= EndDate);
            }

            if (!string.IsNullOrEmpty(CodeEntitytype.Value))
            {
                db = db.Where(x => x.EntityType.Code.ToLower().Contains(CodeEntitytype.Value.ToLower()));
            }

            if (!string.IsNullOrEmpty(ParentCode.Value))
            {
                db = db.Where(x => x.Parent.Code.Contains(ParentCode.Value));
            }

            db = db.Where(x => !(x is CaseFolder));

            return db;
        }
    }
}
