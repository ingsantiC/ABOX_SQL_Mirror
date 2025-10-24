using Adapting.Common.Util;

namespace Adapting.Core.Web.Providers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ActionFilters;
    using Adapting.Common.Attributes;
    using Membership;

    public class ControllerInfo
    {
        private readonly IList<ActionInfo> actions = new List<ActionInfo>();
        
        private string entityName;

        public ControllerInfo(ControllerDescriptor descriptor)
        {
            this.Descriptor = descriptor;
        }

        public IList<ActionInfo> Actions
        {
            get { return this.actions; }
        }

        public ControllerDescriptor Descriptor { get; private set; }

        /// <summary>
        /// Obtiene o establece el controlador del que depende (ejem: el controlador 
        /// HistoricDocument depende del controlador Document a la hora de asignar permisos)
        /// </summary>
        public ControllerInfo ControllerDependent { get; set; }

        private IList<PermissionValue> permissions;
        public IList<PermissionValue> Permissions
        {
            get { return this.permissions; }
        }

        public string Module { get; set; }

        /// <summary>
        /// Determina si el controlador es protegido (el usuario no podrá asignar permisos sobre el controlador, no estará disponible para generar entradas de menú, etc.)
        /// </summary>
        public bool IsProtected { get; set; }

        public string EntityName
        {
            get
            {
                if (this.Descriptor.ControllerType.GetCustomAttributes(typeof(ManagesEntityAttribute), true).Count() > 0)
                {
                    var attr = this.Descriptor.ControllerType.GetCustomAttributes(typeof(ManagesEntityAttribute), true)[0] as ManagesEntityAttribute;
                    this.entityName = attr.EntityName;
                }
                // TODO :: Usar Inflector para calcular automáticamente la entidad
                else
                {
                    var entity = Inflector.Singularize(this.Descriptor.ControllerName);

                    if (entity == null)
                    {
                        entity = this.Descriptor.ControllerName;
                    }

                    this.entityName = entity;
                }

                return this.entityName ?? string.Empty;
            }
        }

        public string Name
        {
            get { return this.Descriptor.ControllerName; }
        }

        public ActionInfo GetAction(string actionName)
        {
            var action = (from a in this.actions where a.Name.Equals(actionName) select a).SingleOrDefault();

            return action;
        }        

        public IEnumerable<ActionInfo> GetVisibleActions()
        {
            var actionList = from a in this.actions
                             where a.IsVisible
                             orderby a.Name
                             select a;

            return actionList;
        }

        public IEnumerable<PermissionValue> GetPermissions()
        {
            if (this.permissions == null)
            {
                this.permissions = new List<PermissionValue>();

                var attrs = this.Descriptor.GetCustomAttributes(typeof(RequiresPermissionAttribute), true);

                foreach (var attr in attrs)
                {
                    this.ProcessAttribute(attr as RequiresPermissionAttribute, this.permissions);
                }

                foreach (var actionInfo in this.actions)
                {
                    attrs = actionInfo.Descriptor.GetCustomAttributes(typeof(RequiresPermissionAttribute), true);

                    foreach (var attr in attrs)
                    {
                        this.ProcessAttribute(attr as RequiresPermissionAttribute, this.permissions);
                    }
                }
            }

            return this.permissions;
        }

        private void ProcessAttribute(RequiresPermissionAttribute attr, IList<PermissionValue> permissionList)
        {
            if (attr != null)
            {
                foreach (var permission in attr.PermissionArray)
                {
                    var permissionValue = new PermissionValue(this.EntityName, permission);

                    if (!permissionList.Contains(permissionValue))
                    {
                        permissionList.Add(permissionValue);
                    }
                }
            }
        }
    }
}