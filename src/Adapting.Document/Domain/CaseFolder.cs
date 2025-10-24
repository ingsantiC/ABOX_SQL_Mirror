using Adapting.Core.Search.Lucene;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Lucene;
    using System.Linq;
    using Core.Interfaces;
    using NHibernate.Search.Attributes;

    [Indexed(Index = "CaseFolder")]
    [RegistryEntityAttribute(SearchableCondition = "CaseFolders", IsSearchable = true, HasWorkflowCondition = "CaseFolders", LabeledCondition = "CaseFolders", IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "CaseFolder", Namespace = "Adapting.Document.Domain")]
    public class CaseFolder : Folder, IWorkflableContent, ILabeled
    {
        public static string EntityName = "casefolder";

        /// <summary>
        /// Listado de los documentos ya agregados al expedientes
        /// </summary>
        public virtual IList<CaseFolderHolder> CaseFolderHolders { get; set; }

        /// <summary>
        /// Indica si todos los documentos esperados obligatorios han sido ya adjuntados
        /// </summary>
        public virtual bool IsCompleted
        {
            get
            {                
                if (EntityType == null) return false;

                var type = EntityType as CaseFolderType;
                if (type == null) return false;

                if (type.IsStorageType) return false;

                var total = type.CaseFolderElements.Where(x => x.Mandatory).Sum(x => x.Cardinality);

                if (total == 0) return true;

                if (CaseFolderHolders == null) return false;

                if (CaseFolderHolders.Count(x => x.CaseFolderElement.Mandatory) == total) return true;

                return false;
            }
            set
            {
                //Código para setear un valor necesario para el correcto funcionamiento de la clase.
            }
        }

        /// <summary>
        /// Indica si todos los documentos esperados obligatorios han sido ya adjuntados, Se uso este metodo porque NHCaseFolderRepository no esta proyectando los huecos en los listados. Esto se ve con un usuario diferente a partner y super, en los listados. Si se modifica el otro se dañan los test.
        /// </summary>
        public virtual bool IsCompletedWithService(bool service)
        {
            return IsCompleted;
        }

        /// <summary>
        /// Obtiene o establece el estado del documento
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string WorkflowState { get; set; }

        public virtual DateTime WorkflowStateDate { get; set; }

        public virtual bool HasRelations { get; set; }

        /// <summary>
        /// Indica si ya se ha generado la etiqueta con el código del expediente
        /// </summary>
        public virtual bool IsLabeled { get; set; }

        /// <summary>
        /// Indica la fecha en la que se ha creado la etiqueta
        /// </summary>
        public virtual DateTime? LabeledDate { get; set; }

        /// <summary>
        /// Indica el id del entityType perteneciente en la version actual de la TRD
        /// </summary>
        public virtual Guid TrdEntityType { get; set; }

        [DataMember]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StaticContentBridge))]
        public virtual Folder Folder
        {
            get
            {
                return Parent;
            }
            set
            {
                Parent = value;
            }
        }

        /// <summary>
        /// Crea un expediente que es una copia del expediente actual
        /// </summary>
        /// <returns></returns>
        public new virtual object Clone()
        {
            var cloned = new CaseFolder
                             {
                                 Id = Guid.Empty,
                                 Code = Code,
                                 Description = Description,
                                 Language = Language,
                                 Name = Name,
                                 IsProtected = IsProtected,
                                 EntityType = EntityType,
                                 Title = Title,
                                 Author = Author,
                                 WorkflowState = WorkflowState,
                                 WorkflowStateDate = WorkflowStateDate,
                                 IsClosed = false
                             };

            return cloned;
        }

        /// <summary>
        /// Obtiene todos los documentos que pertenecen al expediente
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<Document> GetLinkedDocuments()
        {
            if (this.CaseFolderHolders == null)
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                var casefolder = documentService.GetCaseFolder(this.Code);
                if (casefolder != null)
                {
                    this.CaseFolderHolders = casefolder.CaseFolderHolders;
                }
            }

            return from caseFolderHolder in this.CaseFolderHolders
                   where caseFolderHolder.IsFilled
                   orderby caseFolderHolder.CaseFolderElement.Position
                   select caseFolderHolder.Document;
        }

        public override bool Equals(object caseFolder)
        {
            if (caseFolder is CaseFolder)
            {
                return this.Code == ((CaseFolder)caseFolder).Code;
            }
            return false;
        }

        /// <summary>
        /// Obtiene el id del workflow asociado a este expediente (puede venir heredado)
        /// </summary>
        public virtual Guid WorkflowId
        {
            get
            {
                var workflow = this.EntityType.AssociatedWorkflow;

                return workflow != null ? workflow.Id : Guid.Empty;
            }
        }

        /// <summary>
        /// Obtiene el nombre del workflow asociado a este expediente (puede venir heredado)
        /// </summary>
        public virtual string WorkflowName
        {
            get
            {
                var workflow = this.EntityType.AssociatedWorkflow;

                return workflow != null ? workflow.Name.SingleString : string.Empty;
            }
        }

        /// <summary>
        /// Indica si el casefolderlement del expediente tiene como prerequisito algún documento que todavía no se ha adjuntado
        /// </summary>
        public virtual bool HasPendingPrerequisites(CaseFolderElement caseFolderElement)
        {
            if (caseFolderElement != null && caseFolderElement.Prerequisite != null)
            {
                var holders = CaseFolderHolders.Where(x => x.CaseFolderElement == caseFolderElement.Prerequisite).ToList();

                if (caseFolderElement.Prerequisite.Mandatory)
                {
                    return caseFolderElement.Prerequisite.Cardinality > holders.Count(x => x.IsFilled || x.IsReference);
                }

                return !holders.Any(x => x.IsFilled || x.IsReference);
            }

            return false;
        }
    }
}