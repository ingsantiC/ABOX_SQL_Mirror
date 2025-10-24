namespace Adapting.Network.Models.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Core.Portal;
    using Core.Web.Models;

    public class MenuEntryFormViewModel : FormViewModel<MenuEntry,Guid>
    {
        public MenuEntry CurrentParent { get; set; }
        public Menu CurrentMenu { get; set; }
        public SelectList ControllersNames { get; set; }
        public string ActionSelected { get; set; }
        public IList<Role> Roles { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del módulo al que pertenece la entrada de menú (= el area)
        /// </summary>
        public string ModuleName { get; set; }


        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(MenuEntry item)
        {
            // To do UpdateItem
        }

        public override void Validate(Controller controller)
        {
           
        }
    }
}
