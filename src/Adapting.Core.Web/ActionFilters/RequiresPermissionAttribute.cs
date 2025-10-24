namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Web.Mvc;
    using Common.Util;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class RequiresPermissionAttribute : FilterAttribute, IAuthorizationFilter
    {
        private string[] permissionsSplit;
        private string permissions;

        public RequiresPermissionAttribute(string permissions)
        {
            this.Permissions = permissions;
        }

        public string Permissions
        {
            get
            {
                return this.permissions ?? string.Empty;
            }

            set
            {
                this.permissions = value;
                this.permissionsSplit = value.SafeSplit(',');
            }
        }

        public string[] PermissionArray
        {
            get
            {
                return this.permissionsSplit;
            }
        }

        public void OnAuthorization(AuthorizationContext filterContext)
        {
        }
    }
}