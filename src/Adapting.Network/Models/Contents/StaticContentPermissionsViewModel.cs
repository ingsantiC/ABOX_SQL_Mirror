namespace Adapting.Network.Models.Contents
{
    using Core.Contents;
    using Core.Web.Models;
    using Web.Models.Contents;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public class StaticContentPermissionsFormViewModel : FormViewModel<StaticContentPermission,string>
    {
        /// <summary>
        /// Indica si el usuario actual puede asignar permisos
        /// </summary>
        public bool CanAssignPermissions { get; set; }

        /// <summary>
        /// Indica la Url desde donde se ha llamado a la acción
        /// </summary>
        public string UrlReferer { get; set; }

        public StaticPermissionsViewModel PermissionsViewModel { get; set; }
        public LevelRiskPermissionViewModel LevelRiskPermissionViewModel { get; set; }
        public string ClickButtomPermission { get; set; }
        

        /// <summary>
        /// Indica si NO se va a asignar permisos a los hijos del contenido actual
        /// </summary>
        public bool NotAssignPermissionChildren { get; set; }
        public override bool IsNew()
        {
            return string.IsNullOrEmpty(this.Id);
        }

        public override void UpdateItem(StaticContentPermission item)
        {
            
        }
    }
}
