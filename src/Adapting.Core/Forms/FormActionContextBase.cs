namespace Adapting.Core.Forms
{
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web;
    using Workflow;

    /// <summary>
    /// Representa el contexto que se le pasa a las acciones de los formularios
    /// </summary>
    public class FormActionContextBase
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowContextBase" />.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="httpContext"></param>
        public FormActionContextBase(IPrincipal user, HttpContextBase httpContext)
        {
            this.User = user;
            this.HttpContext = httpContext;
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowContextBase" />.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="httpContext"></param>
        /// <param name="form"> </param>
        /// <param name="formFieldValues"> </param>
        public FormActionContextBase(IPrincipal user, HttpContextBase httpContext, Form form, IDictionary<FormField,string> formFieldValues)
        {
            this.User = user;
            this.HttpContext = httpContext;
            this.Form = form;
            this.FormFieldValues = formFieldValues;
        }
        
        /// <summary>
        /// Obtiene o establece el usuario que esta ejecutando la acción del formulario
        /// </summary>
        public IPrincipal User { get; set; }

        /// <summary>
        /// Representa el formulario que está ejecutando la acción
        /// </summary>
        public Form Form { get; set; }

        
        /// <summary>
        /// Obtiene los valores que el usuario ha rellenado por cada Field del formulario.
        /// </summary>
        public IDictionary<FormField, string> FormFieldValues { get; set; }

        /// <summary>
        /// Representa el contexto http, para poder saber, por ejemplo, el idioma del sitio web
        /// </summary>
        public HttpContextBase HttpContext { get; set; }
    }
}
