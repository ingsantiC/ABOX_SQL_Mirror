using System.Security.Principal;
using System.Web;
using Adapting.Core.Membership;

namespace Adapting.Network.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common;
    using Common.Culture;
    using Common.Data;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Data;
    using Core.Interfaces;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Validator.Engine;
    using Web.Models;

    public class MultipleTransitionModel : BaseViewModel, IViewModel
    {
        public List<MultipleTransitionResult> TransitionResults { get; set; }

        public string ids { get; set; }

        public string results { get; set; }

        public string ReportCode { get; set; }

        /// <summary>
        /// Colección de entidades que implementan un workflow
        /// </summary>
        public SelectList WorkflableEntities { get; set; }

        public Type WorkfableEntity { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public Workflow Workflow { get; set; }

        /// <summary>
        /// Obtiene o establece el estado de la entidad
        /// </summary>
        public string WorkflowState { get; set; }

        public IEnumerable<Workflow> AllWorkflows { get; set; }

        public IMultipleTransitionFilter FilterMultipleTransition { get; set; }

        /// <summary>
        /// Indica qué tipo de filtrado vamos a obtener con las transiciones masivas (Por ahora: tipo y workflow)
        /// </summary>
        public MultipleTransitionFilterType MultipleTransitionFilterType { get; set; }

        /// <summary>
        /// Indica si se han seleccionado unos items concretos o todos
        /// </summary>
        public bool IsSelection { get; set; }

        /// <summary>
        /// Indica si solo se van a comprobar las guardas
        /// </summary>
        public bool OnlyCheckGuards { get; set; }

        /// <summary>
        /// Indica el resultado de la evaluación de guardas
        /// </summary>
        public Dictionary<Guid, string> EntityTransitionFailInfoResult { get; set; }

        /// <summary>
        /// Ids de los elementos seleccionados
        /// </summary>
        public string SelectedIdStrings { get; set; }

        /// <summary>
        /// Indica si se ejecutaran las transiciones para los elementos seleccionados
        /// </summary>
        public bool ExecuteTransitions { get; set; }

        public DateTime? InitDate { get; set; }

        public DateTime? EndDate { get; set; }

        public ListInfo ListInfo { get; set; }

        public string FormAction { get; set; }

        public string[] Cultures { get; set; }

        /// <summary>
        /// Comentario que se asocia a todas las transiciones
        /// </summary>
        public CultureString Comments { get; set; }

        public InvalidValue[] Validate()
        {
            return new InvalidValue[0];
        }

        public void Validate(Controller controller)
        {
            if (WorkfableEntity == null)
            {
                controller.ModelState.AddModelError("workfableEntity", controller.Resource("Core, SelectEntity"));
            }

            if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Workflow && Workflow == null)
            {
                controller.ModelState.AddModelError("hWorkflowId", controller.Resource("Core, SelectWorkflow"));
            }
        
            this.FilterMultipleTransition.Validate(controller);
         
            if (IsSelection && string.IsNullOrEmpty(SelectedIdStrings))
            {
                controller.ModelState.AddModelError("noItemSelected", controller.Resource("Core, NoItemSelected"));
            }
        }

        public virtual void Filter() { }
    }

    public class MultipleTransitionModel<T, TId> : MultipleTransitionModel where T : PersistentObjectWithTypedId<TId>, IWorkflableContent
    {
        public T Item { get; set; }
        public IEnumerable<T> Items { get; set; }

        private IAuthorizationService authorizationService;

        private IAuthorizationService AuthorizationService
        {
            get { return this.authorizationService ?? (this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>()); }
        }

        public IList<TId> SelectedIds
        {
            get
            {
                var result = new List<TId>();

                if (string.IsNullOrEmpty(this.SelectedIdStrings))
                {
                    return result;
                }
                
                foreach (var s in this.SelectedIdStrings.Split(','))
                {
                    Type tidType = typeof(TId);

                    var parseMethod = tidType.GetMethod("Parse");

                    if (parseMethod != null)
                    {
                        var result1 = parseMethod.Invoke(tidType, new[] { s });

                        result.Add((TId)result1);
                    }
                }

                return result;
            }

        }

        public IRepository<T> Repository
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IRepository<T>>();
            }
        }

        public IContentRepository<StaticContent> ContentRepository
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IContentRepository<StaticContent>>();
            }
        }

        public override void Filter()
        {            
            this.Items = Repository.FindAll().ToList();

            // Obtenemos los documentos que el usuario tiene permisos de ver
            this.Items =
                this.Items.Where(x => AuthorizationService.CheckStaticAccess("View", HttpContext.Current.User, (INode)x));

            var filteredItems = FilterMultipleTransition.Apply(this.Items);

            this.Items = filteredItems as IEnumerable<T>;

            // Quitamos las entidades ocultas
            if (typeof(IHidden).IsAssignableFrom(typeof(T)))
            {
                this.Items = this.Items.Where(x => !((IHidden)x).Hidden);
            }

            // Filtramos por fecha de inicio
            if (this.InitDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    this.Items = this.Items.Where(x => x.DateCreated >= this.InitDate.Value);
                }
            }

            // Filtramos por fecha de fin
            if (this.EndDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    this.Items = this.Items.Where(x => x.DateCreated <= this.EndDate.Value);
                }
            }

            // Filtramos por workflow
            if (this.MultipleTransitionFilterType == MultipleTransitionFilterType.Workflow && this.Workflow != null)
            {
                this.Items = this.Items.Where(x => x.EntityType.AssociatedWorkflow == Workflow);
            }

            // Filtramos por estado
            if (!string.IsNullOrEmpty(this.WorkflowState) && this.WorkflowState != "_SomeState_")
            {
                this.Items = this.Items.Where(x => x.WorkflowState == this.WorkflowState);
            }

            // Si hay entidades seleccionadas, obtenemos solo esas
            if (SelectedIds.Count > 0)
            {
                this.Items = from item in this.Items
                             let allow = this.SelectedIds.Contains(item.Id)
                             where allow
                             select item;
            }

            this.Items = this.Items.OrderBy(this.ListInfo.SortColumn, this.ListInfo.SortAscending);
        }
    }

    public class EntityTypeModel
    {
        public virtual void SetItems() { }
    }

    public class EntityTypeModel<T> : EntityTypeModel where T : IEntityTypeBase
    {
        public IEnumerable<T> Items { get; set; }

        public override void SetItems()
        {
            this.Items = Repository.FindAll();
        }

        public IRepository<T> Repository
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IRepository<T>>();
            }
        }
    }
}
