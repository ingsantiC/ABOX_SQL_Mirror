namespace Adapting.Network.Models.Contents
{
    using System;
    using Common;
    using Core.Web.Models;
    using Web.Models.Contents;

    public abstract class PermissionsFormViewModelBase<T> : FormViewModel<T, Guid> where T : PersistentObjectWithTypedId<Guid>
    {
        /// <summary>
        /// Indica si el usuario actual puede asignar permisos
        /// </summary>
        public bool CanAssignPermissions { get; set; }

        public override bool IsNew()
        {
            return false;
        }

        public override void UpdateItem(T item)
        {

        }

        public StaticPermissionsViewModel PermissionsViewModel { get; set; }
    }
}
