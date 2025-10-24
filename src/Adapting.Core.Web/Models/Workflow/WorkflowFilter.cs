namespace Adapting.Core.Web.Models.Workflow
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Workflow;

    public class WorkflowFilter: IViewFilter<Workflow>
    {
        public string FilterString { get; set; }
        public string EntityName { get; set; }
        /// <summary>
        /// Entidades que tienen workflows y su traducción al idioma de la aplicación
        /// </summary>
        public IDictionary<string, string> Entities { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<Workflow> Apply(IEnumerable<Workflow> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.SingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(EntityName))
            {
                collection = collection.Where(x => x.EntityName.ToLowerInvariant()==this.EntityName.ToLowerInvariant());
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString) && string.IsNullOrEmpty(EntityName)); }
        }
    }
}
