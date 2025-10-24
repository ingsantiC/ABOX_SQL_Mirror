namespace Adapting.Document.Serializers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Web.Util;
    using Domain;


    [Serializer(typeof(CaseFolder))]
    public class CaseFolderExportSerializer : IExportSerializer
    {
        /// <summary>
        /// Propiedades que no se incluirán en la exportación
        /// </summary>
        private readonly IList<string> ExcludedProperties = new List<string> { "Id", "Title", "Reference", "Reason", "AclCacheHierarchies", "CodeAndName", "Documents", "NotArchivedDocuments", "NotArchivedFolders", "NotArchivedCaseFolders", "Folders", "CaseFolders", "IsProtected", "IsArchived", "Keywords", "Children", "AllChildren", "ActionNames", "NoInheritPermissions", "Contents", "Children", "FieldValues", "Comments", "Schemas", "HasCachedAcl", "AclEntries", "_AclEntries", "CaseFolderHolders", "EntityDiscriminator", "WorkflowId", "Parent" };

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
            return null;
        }

        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            return null;
        }

        public string XmlLabelName(PropertyInfo property)
        {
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

        public IEnumerable<object> FindReferences(string caseFolderCode)
        {
            return null;
        }

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new System.NotImplementedException();
        }
    }
}
