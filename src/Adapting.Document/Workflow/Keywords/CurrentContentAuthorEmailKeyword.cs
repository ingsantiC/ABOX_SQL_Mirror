namespace Adapting.Document.Workflow.Keywords
{
    using System.ComponentModel.Composition;
    using Core.Interfaces;
    using Core.Membership;
    using Core.Metadata;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;

    /// <summary>
    /// Representa el email del autor del contenido actual que está ejecutando el workflow. De momento válido para documentos, carpetas y expedientes
    /// </summary>
    [Export(typeof(IWorkflowKeyword))]
    public class CurrentContentAuthorEmailKeyword : IWorkflowKeyword
    {
        public WorkflowKeyword GetValue(WorkflowContextBase context)
        {
            var result = new WorkflowKeyword(GetFieldType(), GetDisplayName(), GetDescription())
            {
                Value = string.Empty
            };

            if (context != null && context.Content != null)
            {               
                string username = string.Empty;

                if (context.Content as Document != null)
                {
                    username = ((Document) context.Content).Author;
                }
                else
                {
                    if (context.Content as CaseFolder != null)
                    {
                        username = ((CaseFolder) context.Content).Author;
                    }
                    else
                    {
                        if (context.Content as Folder != null)
                        {
                            username = ((Folder)context.Content).Author;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(username))
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();

                    var user = userService.GetUser(username);

                    if (user != null)
                    {
                        result.Value = user.Email;
                    }                       
                }                            
            }

            return result;
        }

        public string GetDescription()
        {
            return "Obtiene el correo electrónico del usuario actual";
        }

        public string GetDisplayName()
        {
            return "Email del usuario actual";
        }

        public string GetFieldType()
        {
            return FieldType.String;
        }
    }
}
