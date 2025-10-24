namespace Adapting.Network.Web.Models.Membership
{
    using System;
    using System.Collections.Generic;
    using Adapting.Core.Membership;
    using System.Web.Mvc;
    using Adapting.Core.Web.Models;
    using Network.Models.Membership;

    public class OrganizationViewModel : ViewModel<Organization, Guid>
    {
        public IList<OrganizationGroup> OrganizationGroups { get; set; }
        public IList<OrganizationType> OrganizationTypes { get; set; }
        public IList<Organization> RootParents { get; set; }
        public OrganizationsFilter Filter { get; set; }

        public bool HasOrganizationTypes { get; set; }
        public bool HasOrganizationGroups { get; set; }

        /// <summary>
        /// Obtiene o establece el filtro de búsqueda para el listado de organizaciones
        /// </summary>
        public string SearchString { get; set; }
        public OrganizationType OrganizationType { get; set; }

        /// <summary>
        /// Indica si se ha utilizado el formulario de filtro para el listado
        /// </summary>
        public bool Filtered { get; set; }
        /// <summary>
        /// Indica si se ha mostrado el filtro avanzado
        /// </summary>
        public bool ShowedAdvancedFilter { get; set; }

        public SelectList ParentsOrganizations { get; set; }

        public string UsersIds { get; set; }
    }
}
