namespace Adapting.Core.Workflow.Keywords
{
    using System.ComponentModel.Composition;
    using System.Linq;    
    using Interfaces;    
    using Membership;
    using Metadata;
    using Microsoft.Practices.ServiceLocation;

    /// <summary>
    /// Obtiene los códigos de los roles del usuario actual separados por comas
    /// </summary>
    [Export(typeof(IWorkflowKeyword))]
    public class CurrentUserRolesKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {                
                Value = string.Empty
            };

            if (context == null || context.User == null)
            {
                return result;
            }

            var keywordValue = string.Empty;

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var user = userService.GetUser(context.User.Identity.Name);

            if (user != null)
            {
                keywordValue = user.Roles.Aggregate(keywordValue, (current, role) => current + (role.Code + ","));
                keywordValue += Role.All;
                keywordValue += Role.Registered;
            }

            result.Value = keywordValue;

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene todos los roles del usuario actual";
        }

        public string GetDisplayName()
        {
            return "Roles del usuario actual";
        }

        public string GetFieldType()
        {
            return FieldType.String;
        }
    }
}