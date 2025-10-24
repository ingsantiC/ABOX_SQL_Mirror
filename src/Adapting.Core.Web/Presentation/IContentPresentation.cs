using System;

namespace Adapting.Core.Web.Presentation
{
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Common.Culture;
    using Core.Contents;
    using Interfaces;
    using Models;
    using Portal;
    using Template;

    /// <summary>
    /// Interfaz que tiene que implementar las cases que definan la forma que se va a mostrar un contenido.
    /// </summary>
    public interface IContentPresentation
    {
        /// <summary>
        /// Obtiene el Html a mostrar en un listado.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        MvcHtmlString GetListPresentation(Controller controller, object model);

        /// <summary>
        /// Obtiene el Html a mostrar como resumen del contenido.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="content"></param>
        /// <param name="appUrl">Url donde esta la aplicación</param>
        /// <param name="template"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template, IPrincipal user);

        /// <summary>
        /// Obtiene el Html a mostrar como resumen del contenido.
        /// </summary>
        /// <param name="controller"></param>
        /// <param name="content"></param>
        /// <param name="appUrl">Url donde esta la aplicación</param>
        /// <param name="template"></param>
        /// <returns></returns>
        MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template);


        MvcHtmlString GetPresentation(Controller controller, string id, string appUrl, Template template);

        /// <summary>
        /// Obtiene la presentación del filtro
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        MvcHtmlString FilterPresentation<T,TListModel>(HtmlHelper helper, TListModel model) where T:StaticContent where TListModel:RenderListViewModel<T>;

        /// <summary>
        /// Obtiene la presentación del listado en sí (Diferencia con GetListPresentation---> éste tiene en cuenta los demás parámetros del render de un listado, como el filtro, el paginador, etc...)
        /// </summary>
        /// <param name="items"></param>
        /// <param name="controller"></param>
        /// <param name="baseUrl"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        MvcHtmlString ListPresentation(ICollection<object> items, Controller controller, string baseUrl,IPrincipal user);


        /// <summary>
        /// Evalua si es la clase adecuada para presentar el contenido.
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        bool IsMatch(StaticContent content);

        bool IsMatch(string nameEntity);

        IList<FriendlyRoute> CreateFriendlyRoute<T>(T entity, IDictionary<string, string> routes, bool list, string routevalues) where T : StaticContent;

        CultureString GetFriendyRoutesAsCultureString<T>(T entity) where T : StaticContent, IHasFriendlyUrl;

    }

    public enum ContentPresentationKeyword
    {
        Schema,
        Field,
        Field_Name,
        Field_Value,
        Metadata,
        BasicData,
        Annexes,
        Relations,
        Comments
    }

    public enum ListPresentationKeyword
    {
        Filter,
        EndFilter,
        FilterButtons,
        FilterLinks,
        List,
        Pagination
    }

    public enum PresentationKeyword
    {
        Twitter,
        Banner,
        Form
    }
}
