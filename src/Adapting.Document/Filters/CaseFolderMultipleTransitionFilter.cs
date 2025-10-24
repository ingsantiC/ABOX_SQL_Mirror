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

    using NHibernate.Criterion;

    using Services;

    [MultipleTransitionFilter(typeof(CaseFolder))]
    public class CaseFolderMultipleTransitionFilter : IMultipleTransitionFilter
    {
        public EntityTypeBase EntityType { get; set; }

        public MultipleTransitionFilterType MultipleTransitionFilterType { get; set; }        

        public string Transition { get; set; }

        public IEnumerable<Workflow> AllWorkflows { get; set; }

        public Folder Parent { get; set; }

        /// <summary>
        /// Indica si se incluirán carpetas hijas al filtrar por carpeta
        /// </summary>
        public bool IncludeSubfolders { get; set; }

        public void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            this.EntityType = helper.BindEntityByGuidOrString("hCaseFolderTypeId", documentService.GetCaseFolderType, documentService.GetCaseFolderType);
           
            this.Transition = helper.BindText("transition");

            this.Parent = helper.BindEntityByGuid("hFolderId", documentService.GetFolder);

            this.IncludeSubfolders = helper.BindBool("includeSubfolders");
        }

        public IEnumerable<object> Apply(IEnumerable<object> collection)
        {
            var filterCollection = collection as IEnumerable<CaseFolder>;

            if (filterCollection != null)
            {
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
                controller.ModelState.AddModelError("hCaseFolderTypeId", controller.Resource("Core, SelectType"));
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
