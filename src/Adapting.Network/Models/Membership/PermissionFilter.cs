namespace Adapting.Network.Web.Models.Membership
{
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Membership;

    public class PermissionFilter
    {
        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) &&                         
                         !this.ShowFullFilter);
            }
        }

        public bool ShowFullFilter
        {
            get
            {
                return !(this.Module == string.Empty &&
                         this.Entity == string.Empty);
            }
        }

        /// <summary>
        /// Obtiene o establece el filtro para el listado de noticias
        /// </summary>
        public string FilterString { get; set; }

        public string Module { get; set; }

        public string Entity { get; set; }

        public IEnumerable<Permission> Apply(IEnumerable<Permission> collection)
        {
            if (!string.IsNullOrEmpty(Module))
            {
                collection = collection.Where(x => x.Module == Module);                             
            }

            if (!string.IsNullOrEmpty(Entity))
            {
                collection = collection.Where(x => x.Entity == Entity);
            }

            return collection;
        }
    }
}
