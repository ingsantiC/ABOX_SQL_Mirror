namespace Adapting.Document.Filters
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Interfaces;
    using Core.Metadata;
    using Core.Web.Attributes;
    using Core.Web.Binding;
    using Core.Web.Extensions;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    [MultipleTransitionFilter(typeof(Document))]
    public class DocumentMultipleTransitionFilter : IMultipleTransitionFilter
    {
        public DocumentRegistryMode Mode { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public MultipleTransitionFilterType MultipleTransitionFilterType { get; set; }

        public string Transition { get; set; }

        public Folder Parent { get; set; }

        /// <summary>
        /// Indica si se incluirán carpetas hijas al filtrar por carpeta
        /// </summary>
        public bool IncludeSubfolders { get; set; }

        public void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            
            this.EntityType = helper.BindEntityByGuidOrString("hDocumentTypeId", documentService.GetDocumentType, documentService.GetDocumentType);

            this.Transition = helper.BindText("transition");

            this.Parent = helper.BindEntityByGuid("hFolderId", documentService.GetFolder);

            this.IncludeSubfolders = helper.BindBool("includeSubfolders");

            try
            {
                this.Mode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), helper.BindText("mode"));
            }
            catch (Exception)
            {
                this.Mode = DocumentRegistryMode.Undefined;
            }
        }

        public IEnumerable<object> Apply(IEnumerable<object> collection)
        {
            var filterCollection = collection as IEnumerable<Document>;

            if (filterCollection != null)
            {
                if(this.Mode != DocumentRegistryMode.Undefined)
                    filterCollection = filterCollection.Where(x => x.Mode == this.Mode);

                if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Type && this.EntityType != null)
                {
                    filterCollection = filterCollection.Where(x => x.EntityType == this.EntityType);
                }

                if (this.Parent != null)
                {
                    filterCollection = this.IncludeSubfolders
                        ? filterCollection.Where(x => this.GetAllChildrenFolders(this.Parent).Contains(x.Parent.Id))
                        : filterCollection.Where(x => x.Parent == this.Parent);
                }

                return filterCollection;
            }

            return collection;
        }

        public void Validate(Controller controller)
        {
            if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Type && this.EntityType == null)
            {
                controller.ModelState.AddModelError("hDocumentTypeId", controller.Resource("Core, SelectType"));
            }            
        }

        /// <summary>
        /// Obtiene todas los ids de todas las carpetas hijas
        /// </summary>        
        private IEnumerable<Guid> GetAllChildrenFolders(Folder folder)
        {
            var childrenFolders = new List<Guid>() { folder.Id };

            foreach (var child in folder.Children)
            {
                childrenFolders.Add(child.Id);

                if (folder.Children != null)
                {
                    childrenFolders.AddRange(this.GetAllChildrenFolders(child));
                }
            }

            return childrenFolders.AsEnumerable();
        }
    }
}
