using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Core.Membership;
using Adapting.Core.Web.Util;
using Adapting.Document.Domain;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Serializers
{
    [Serializer(typeof(DocumentType))]
    public class DocumentTypeExportSerializer : IExportSerializer
    {
        // Por lo pronto he habilitado: "FormTemplates", "NoInheritTemplate", "Image"
        private readonly IList<string> ExcludedProperties = new List<string> { "Id", "Entity", "Template", "MailingSummaryTemplate", "ListSummaryTemplate", "NoInheritMailingSummaryTemplate", "NoInheritListSummaryTemplate",  "AssociatedWorkflow", "AssociatedWorkflowId", "AssociatedTemplate", "AssociatedMailingSummaryTemplate", "AssociatedListSummaryTemplate", "Reason" };
        
        /// <summary>
        /// Devuelve un string con el XML serializado de la entidad indicada
        /// </summary>
        /// <param name="target">Entidad de serializar</param>
        /// <returns>XML con la entidad serializada</returns>
        public string Serialize(object target)
        {
            return string.Empty;
        }

        ///<summary>
        /// Devuelve un string con el XML serializado de un listado de entidades especificado
        ///</summary>
        ///<param name="targets">Listado de entidades</param>
        ///<returns></returns>
        public string SerializeList(object targets)
        {
            return SerializeList(targets, ExcludedProperties);
        }

        ///<summary>
        /// Devuelve un string con el XML serializado, salvo las propiedades indicadas, de un listado de entidades especificado
        ///</summary>
        ///<param name="targets">Listado de entidades</param>
        ///<param name="excludedProperties">Propiedades de la entidad que no van a ser serializadas</param>
        ///<returns></returns>
        public string SerializeList(object targets, IList<string> excludedProperties)
        {
            var serializeXmlUtil = new SerializeXmlUtil<DocumentType>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        ///<summary>
        /// Devuelve una lista de objetos con los items que se quieren exportar
        ///</summary>
        ///<returns></returns>
        public IEnumerable<object> FindItems()
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var documentTypes = documentService.FindAllDocumentTypes();

            return documentTypes;
        }

        ///<summary>
        /// Devuelve el valor parseado para una exportación
        ///</summary>
        ///<param name="objValue"></param>
        ///<param name="item"></param>
        ///<param name="property"></param>
        ///<returns></returns>
        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            return string.Empty;
        }

        ///<summary>
        /// Cambia el nombre de la propiedad
        ///</summary>
        ///<param name="property">Propiedad a la que se quiere cambiar el nombre</param>
        ///<returns></returns>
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
            throw new NotImplementedException();
        }
    }
}
