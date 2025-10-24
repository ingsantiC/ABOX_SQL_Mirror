namespace Adapting.Network.Web.Models.Portal
{
    using System;
    using Core.Portal;
    using System.Web.Mvc;
    using Core.Web.Models;
    using System.Collections.Generic;
    using Core.Membership;
    using System.Linq;

    public class MenuEntryViewModel : ViewModel<MenuEntry, Guid>
    {
        public MenuEntry CurrentParent { get; set; }
        public Menu CurrentMenu { get; set; }

        public SelectList ControllersNames { get; set; }

        public string ActionSelected { get; set; }

        public IList<Role> Roles { get; set; }

        public string ViewRolesString
        {
            get
            {
                if (this.Item.ViewRoles != null)
                    return string.Join(",", this.Item.ViewRoles.Select(x => x.Id));
                else
                    return string.Empty;
            }
        }

        /// <summary>
        /// Obtiene o establece el nombre del módulo al que pertenece la entrada de menú (= el area)
        /// </summary>
        public string ModuleName { get; set; }

    }
}
