using System;
using System.Web.Mvc;
using Adapting.Common.Interfaces;
using Adapting.Core.Template;
using Adapting.Document.Domain;
using NHibernate;

namespace Adapting.Document.Services
{
    public interface IRequestFormService : IService
    {
        /// <summary>
        /// Comprueba si existe algun formulario con ese código.
        /// </summary>        
        bool ExistsRequestForm(string code);

        /// <summary>
        /// Retorna todos los Formularios de peticiones.
        /// </summary>
        IQueryOver<RequestForm, RequestForm> FindAllRequestForm();

        /// <summary>
        /// Retorna el Formulario de peticiones correspondiente.
        /// </summary>
        RequestForm GetRequestForm(Guid id);

        /// <summary>
        /// Retorna el Formulario de peticiones correspondiente.
        /// </summary>
        RequestForm GetRequestForm(string code);

        /// <summary>
        /// Guarda el Formulario de peticiones correspondiente.
        /// </summary>
        RequestForm SaveRequestForm(RequestForm requestForm);

        /// <summary>
        /// Elimina el Formulario de peticiones correspondiente.
        /// </summary>
        void DeleteRequestForm(RequestForm requestForm);

        /// <summary>
        /// Guarda un Campo de Formulario de peticiones.
        /// </summary>
        RequestFormField SaveRequestFormField(RequestFormField requestFormField);

        /// <summary>
        /// Retorna el Campo de un Formulario de peticiones.
        /// </summary>
        RequestFormField GetRequestFormField(int id);

        /// <summary>
        /// Dibujar el html de un requestForm
        /// </summary>
        /// <param name="requestForm"></param>
        /// <param name="baseUrl"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        MvcHtmlString RenderRequestForm(RequestForm requestForm, string baseUrl, Controller controller);

        /// <summary>
        /// dibujar el html del buscador de reuqest form
        /// </summary>
        /// <param name="template"></param>
        /// <param name="baseUrl"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        MvcHtmlString RenderSearchRequestForm(Template template, string baseUrl, Controller controller);
    }
}
